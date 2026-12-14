import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { killTree, probeCodex, probeCursor, quotaRetryAt, quotaSignal, spawnCommand } from "./agents.ts";
import { acquireLock, releaseLock } from "./lock.ts";
import { automationRoot, hubHome, insideRoot, repoRoot } from "./paths.ts";
import { implementationPrompt, imageIngestionEvidence, loadInstructions, parseReview, reviewPrompt } from "./review.ts";
import { HubStore } from "./store.ts";
import type { AgentProbe, Task } from "./types.ts";

const OPEN = new Set(["QUEUED", "READY", "RUNNING", "BUILDING", "TESTING", "REVIEWING", "NEEDS_FIXES", "WAITING_FOR_OWNER", "WAITING_FOR_QUOTA"]);

export function promoteReady(store: HubStore): void {
  const tasks = store.listTasks();
  const completed = new Set(tasks.filter((task) => task.state === "COMPLETED").map((task) => task.id));
  for (const task of tasks) {
    if (task.state !== "QUEUED") continue;
    if (task.dependencies.every((id) => completed.has(id))) {
      task.state = "READY";
      store.saveTask(task);
    }
  }
}

export function selectNext(tasks: Task[], now = Date.now()): Task | null {
  const ready = tasks.filter((task) => task.state === "READY" && (!task.retryAfter || Date.parse(task.retryAfter) <= now));
  ready.sort((a, b) => b.priority - a.priority || a.sortOrder - b.sortOrder);
  return ready[0] ?? null;
}

function workingDirectory(task: Task): string | null {
  if (!task.authorizedScope) return null;
  const direct = path.resolve(task.authorizedScope);
  if (insideRoot(repoRoot, direct) || insideRoot(hubHome(), direct)) return direct;
  return null;
}

function gitText(cwd: string, args: string[]): string {
  const result = spawnSync("git", args, { cwd, encoding: "utf8", windowsHide: true });
  return `${result.stdout || ""}${result.stderr || ""}`.trim();
}

function minutes(value: string): number | null {
  const match = /^(\d{2}):(\d{2})$/.exec(value);
  if (!match) return null;
  return Number(match[1]) * 60 + Number(match[2]);
}

export function withinOvernightWindow(start: string, stop: string, when = new Date()): boolean {
  const current = when.getHours() * 60 + when.getMinutes();
  const from = minutes(start);
  const to = minutes(stop);
  if (from == null || to == null) return false;
  if (from === to) return true;
  if (from < to) return current >= from && current < to;
  return current >= from || current < to;
}

async function runCodexReview(store: HubStore, task: Task, evidence: string, images: string[]): Promise<void> {
  const probe = probeCodex();
  if (probe.state !== "AVAILABLE" || !probe.command) {
    task.state = "BLOCKED";
    task.blockedReason = probe.reason || "Codex is unavailable.";
    task.finishedAt = new Date().toISOString();
    store.saveTask(task);
    store.log("error", task.blockedReason, task.id);
    return;
  }
  const home = store.home;
  const schema = path.join(automationRoot, "review-schema.json");
  const lastMessage = path.join(home, "logs", task.id + "-review.txt");
  const prompt = reviewPrompt(task, loadInstructions(automationRoot), evidence);
  const args = [
    "exec", "--json", "--ephemeral", "--sandbox", "read-only", "--skip-git-repo-check", "--color", "never",
    "--output-schema", schema, "--output-last-message", lastMessage, "-C", workingDirectory(task) || repoRoot,
  ];
  for (const image of images) args.push("-i", image);
  args.push("-");
  task.state = "REVIEWING";
  store.saveTask(task);
  const runId = store.openRun(task.id, "codex", "review", null);
  store.log("info", "Codex review started for " + task.id, task.id);
  const result = await spawnCommand(probe.command, args, {
    cwd: workingDirectory(task) || repoRoot,
    timeoutMs: task.runtimeBudgetSeconds * 1000,
    stdin: prompt,
    onPid: (pid) => store.setRunPid(runId, pid),
  });
  const stdoutPath = path.join(home, "logs", runId + ".out.txt");
  const stderrPath = path.join(home, "logs", runId + ".err.txt");
  fs.writeFileSync(stdoutPath, result.stdout);
  fs.writeFileSync(stderrPath, result.stderr);
  if (result.timedOut || quotaSignal(result.stdout + result.stderr)) {
    store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: "", commitSha: "", publicationStatus: result.timedOut ? "timed out" : "quota" });
    const note = result.stdout + "\n" + result.stderr;
    holdForQuotaOrBlock(store, task, result.timedOut ? "The review timed out." : "Codex reported a usage limit. No extra billing was enabled.", note);
    return;
  }
  const last = fs.existsSync(lastMessage) ? fs.readFileSync(lastMessage, "utf8") : result.stdout;
  const parsed = parseReview(last) || parseReview(result.stdout);
  const ingestion = imageIngestionEvidence(result.stdout, images);
  if (!parsed) {
    store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: "unparsed", commitSha: "", publicationStatus: "not authorized" });
    blockOrRetry(store, task, "Codex did not return the required JSON review.");
    return;
  }
  if (images.length && !ingestion.ok) parsed.verdict = "needs_fixes";
  const reviewId = "review_" + crypto.randomUUID();
  store.saveReview({
    id: reviewId,
    taskId: task.id,
    at: new Date().toISOString(),
    verdict: parsed.verdict,
    summary: parsed.summary,
    defects: parsed.defects,
    imagesIngested: parsed.imagesIngested,
    ingestionOk: ingestion.ok,
    ingestionReason: ingestion.reason,
    recommendation: parsed.acceptanceRecommendation,
    ownerDecision: "",
    ownerNote: "",
  });
  store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: parsed.verdict, commitSha: "", publicationStatus: task.publicationPermission });
  store.audit({
    taskId: task.id,
    agent: "codex",
    changes: evidence.slice(0, 4000),
    tests: "No build command was configured for this task.",
    verdict: parsed.verdict + ": " + parsed.summary,
    commitSha: "",
    publicationStatus: task.publicationPermission === "origin-main" ? "pending" : "not authorized",
  });
  if (parsed.verdict === "needs_fixes") {
    const detail = parsed.defects.map((defect) => defect.category + ": " + defect.detail).join("\n") || parsed.summary || "Review reported defects.";
    assignCorrection(store, task, detail);
    return;
  }
  if (task.ownerApprovalRequired || parsed.acceptanceRecommendation !== "recommend") {
    task.state = "WAITING_FOR_OWNER";
    task.blockedReason = "Review recommended a stop for the owner. Artistic approval is not granted by the reviewer.";
    store.saveTask(task);
    store.log("info", task.blockedReason, task.id);
    return;
  }
  if (task.publicationPermission === "origin-main") {
    await publishIfAllowed(store, task);
    return;
  }
  task.state = "COMPLETED";
  task.resultSummary = parsed.summary;
  task.finishedAt = new Date().toISOString();
  task.blockedReason = "";
  store.saveTask(task);
  closeParent(store, task, "COMPLETED");
  store.log("info", "Completed " + task.id, task.id);
}

function assignCorrection(store: HubStore, task: Task, detail: string): void {
  if (task.attempt >= task.maxAttempts) {
    task.state = "BLOCKED";
    task.blockedReason = "Reached the attempt limit. " + detail;
    task.finishedAt = new Date().toISOString();
    store.saveTask(task);
    closeParent(store, task, "BLOCKED");
    store.log("warn", task.blockedReason, task.id);
    return;
  }
  const existing = store.listTasks().find((item) => item.parentTaskId === task.id && OPEN.has(item.state));
  if (existing) return;
  const cursor = probeCursor();
  const child = store.createTask({
    title: "Correction: " + task.title,
    description: detail,
    priority: task.priority,
    assignedAgent: "cursor",
    authorizedScope: task.authorizedScope,
    acceptanceCriteria: task.acceptanceCriteria,
    referenceImages: task.referenceImages,
    maxAttempts: task.maxAttempts,
    runtimeBudgetSeconds: task.runtimeBudgetSeconds,
    reviewRequirements: task.reviewRequirements,
    ownerApprovalRequired: task.ownerApprovalRequired,
    publicationPermission: task.publicationPermission,
  });
  child.attempt = task.attempt + 1;
  child.parentTaskId = task.id;
  child.corrective = detail;
  child.state = cursor.state === "AVAILABLE" ? "READY" : "WAITING_FOR_OWNER";
  child.blockedReason = cursor.state === "AVAILABLE" ? "" : cursor.reason;
  store.saveTask(child);
  task.state = "NEEDS_FIXES";
  task.corrective = detail;
  task.resultSummary = detail;
  store.saveTask(task);
  store.log("info", "Corrective task " + child.id + " assigned to Cursor. " + (child.blockedReason || "Cursor can run it."), task.id);
}

function blockOrRetry(store: HubStore, task: Task, reason: string): void {
  if (task.attempt >= task.maxAttempts) {
    task.state = "BLOCKED";
    task.blockedReason = reason;
    task.finishedAt = new Date().toISOString();
    store.saveTask(task);
    return;
  }
  task.attempt += 1;
  task.state = "READY";
  task.corrective = reason;
  store.saveTask(task);
  store.log("warn", reason, task.id);
}

function holdForQuotaOrBlock(store: HubStore, task: Task, reason: string, detail = ""): void {
  const prior = store.logs("", task.id).filter((line) => line.message.includes("usage limit") || line.message.includes("timed out")).length;
  if (prior >= 2) {
    task.state = "BLOCKED";
    task.blockedReason = reason + " Automatic waits stopped.";
    task.finishedAt = new Date().toISOString();
  } else {
    task.state = "WAITING_FOR_QUOTA";
    task.blockedReason = reason;
    task.retryAfter = quotaRetryAt(detail);
  }
  store.saveTask(task);
  store.log("warn", task.blockedReason, task.id);
}

function closeParent(store: HubStore, task: Task, state: "COMPLETED" | "BLOCKED"): void {
  if (!task.parentTaskId) return;
  const parent = store.getTask(task.parentTaskId);
  if (!parent || parent.state === "COMPLETED" || parent.state === "CANCELLED") return;
  parent.state = state;
  parent.finishedAt = new Date().toISOString();
  parent.resultSummary = task.resultSummary;
  parent.blockedReason = state === "BLOCKED" ? task.blockedReason : "";
  store.saveTask(parent);
}

async function publishIfAllowed(store: HubStore, task: Task): Promise<void> {
  const branch = gitText(repoRoot, ["rev-parse", "--abbrev-ref", "HEAD"]);
  const status = gitText(repoRoot, ["status", "--short"]);
  const scope = workingDirectory(task) || "";
  const refusal = publicationRefusal(branch, status, scope);
  if (refusal) {
    task.state = "BLOCKED";
    task.blockedReason = refusal;
    store.saveTask(task);
    return;
  }
  store.log("info", "Publication started for " + task.id, task.id);
  const result = await spawnCommand("python", ["-X", "utf8", "scripts/publish_task.py", "--push"], { cwd: repoRoot, timeoutMs: 20 * 60 * 1000 });
  const sha = gitText(repoRoot, ["rev-parse", "HEAD"]);
  const remote = gitText(repoRoot, ["rev-parse", "origin/main"]);
  const published = result.exitCode === 0 && sha && sha === remote;
  task.state = published ? "COMPLETED" : "BLOCKED";
  task.resultSummary = published ? "Published " + sha : "Publication failed.";
  task.blockedReason = published ? "" : "publish_task.py did not confirm origin/main.";
  task.finishedAt = new Date().toISOString();
  store.saveTask(task);
  store.audit({ taskId: task.id, agent: "cursor", changes: status, tests: "scripts/publish_task.py --push", verdict: task.resultSummary, commitSha: published ? sha : "", publicationStatus: published ? "published" : "failed" });
  store.log(published ? "info" : "error", task.resultSummary, task.id);
}

export async function runOne(store: HubStore, task: Task): Promise<void> {
  const cwd = workingDirectory(task);
  if (!cwd || !fs.existsSync(cwd)) {
    task.state = "BLOCKED";
    task.blockedReason = "The authorized scope is missing or is outside the repository and the hub data directory.";
    store.saveTask(task);
    return;
  }
  const held = acquireLock({ pid: process.pid, taskId: task.id, agent: task.assignedAgent, cwd, at: new Date().toISOString() }, store.home);
  if (!held) {
    store.log("info", "Waiting for the project lock.", task.id);
    return;
  }
  try {
    if (task.assignedAgent === "codex") {
      const images = task.referenceImages.filter((file) => fs.existsSync(file));
      await runCodexReview(store, task, "Review-only task. Diff collection is the reviewer's job inside the read-only sandbox.", images);
      return;
    }
    const cursor = probeCursor();
    if (cursor.state !== "AVAILABLE" || !cursor.command) {
      task.state = "WAITING_FOR_OWNER";
      task.blockedReason = cursor.reason;
      store.saveTask(task);
      store.log("warn", cursor.reason, task.id);
      return;
    }
    task.state = "RUNNING";
    task.startedAt = task.startedAt || new Date().toISOString();
    store.saveTask(task);
    const instructionFile = path.join(store.home, "logs", task.id + "-instructions.md");
    fs.writeFileSync(instructionFile, implementationPrompt(task, loadInstructions(automationRoot)));
    const runId = store.openRun(task.id, "cursor", "implement", null);
    const result = await spawnCommand(cursor.command, ["-p", "--force", "--trust", "--output-format", "json", "Follow the task file at \"" + instructionFile + "\" exactly. Do not expand scope."], {
      cwd,
      timeoutMs: task.runtimeBudgetSeconds * 1000,
      onPid: (pid) => store.setRunPid(runId, pid),
    });
    const stdoutPath = path.join(store.home, "logs", runId + ".out.txt");
    const stderrPath = path.join(store.home, "logs", runId + ".err.txt");
    fs.writeFileSync(stdoutPath, result.stdout);
    fs.writeFileSync(stderrPath, result.stderr);
    const latest = store.getTask(task.id);
    if (latest && (latest.state === "CANCELLED" || latest.state === "BLOCKED")) {
      store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: latest.state, commitSha: "", publicationStatus: "not authorized" });
      return;
    }
    if (quotaSignal(result.stdout + result.stderr)) {
      store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: "", commitSha: "", publicationStatus: "quota" });
      holdForQuotaOrBlock(store, task, "Cursor reported a usage limit. No extra billing was enabled.", result.stdout + "\n" + result.stderr);
      return;
    }
    if (result.timedOut || result.exitCode !== 0) {
      store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: "failed", commitSha: "", publicationStatus: "not authorized" });
      blockOrRetry(store, task, result.timedOut ? "Cursor timed out." : "Cursor exited without success.");
      return;
    }
    const diff = gitText(cwd, ["diff", "--stat"]);
    const status = gitText(cwd, ["status", "--short"]);
    store.finishRun(runId, { exitCode: result.exitCode, stdoutPath, stderrPath, verdict: "implemented", commitSha: "", publicationStatus: "not authorized" });
    store.audit({ taskId: task.id, agent: "cursor", changes: (status + "\n" + diff).slice(0, 4000), tests: "No build command was configured for this task.", verdict: "implementation process exited 0", commitSha: "", publicationStatus: "not authorized" });
    task.state = "TESTING";
    store.saveTask(task);
    store.log("info", "No build command was configured. Sending the diff to Codex.", task.id);
    const images = task.referenceImages.filter((file) => fs.existsSync(file));
    await runCodexReview(store, task, "git status:\n" + status + "\ngit diff --stat:\n" + diff, images);
  } finally {
    releaseLock(task.id, store.home);
  }
}

export async function tick(store: HubStore): Promise<void> {
  const control = store.control();
  if (control.mode === "stopped") return;
  const active = store.activeRun();
  if (active?.pid && pidAlive(active.pid)) return;
  if (control.mode === "pause_after_current") {
    store.setMode("stopped");
    store.log("info", "Paused after the current task.");
    return;
  }
  if (control.mode === "overnight") {
    if (!control.overnight.enabled) {
      store.setMode("stopped");
      store.log("warn", "Overnight mode is not enabled by the owner.");
      return;
    }
    if (!withinOvernightWindow(control.overnight.startTime, control.overnight.stopTime)) return;
    if (control.overnight.sessionStartedAt) {
      const elapsed = Date.now() - Date.parse(control.overnight.sessionStartedAt);
      if (elapsed > control.overnight.maxDurationMinutes * 60 * 1000) {
        store.setMode("stopped");
        store.log("info", "Overnight duration budget elapsed. The queue stopped.");
        return;
      }
    }
  }
  promoteReady(store);
  const next = selectNext(store.listTasks());
  if (!next) return;
  await runOne(store, next);
}

function pidAlive(pid: number): boolean {
  try {
    process.kill(pid, 0);
    return true;
  } catch {
    return false;
  }
}

export function agentSnapshot(): { cursor: AgentProbe; codex: AgentProbe } {
  return { cursor: probeCursor(), codex: probeCodex() };
}

export function publicationRefusal(branch: string, status: string, scope: string): string | null {
  if (branch !== "main") return "Refusing to publish because the branch is " + branch + ".";
  if (scope !== repoRoot) return "Publication is only available when the authorized scope is the repository root.";
  if (/(^|\n)\S*\s(\.env|work\/|dist\/)/.test(status)) return "Refusing to publish because private or generated files are present.";
  return null;
}

export function cancelActive(store: HubStore): boolean {
  const active = store.activeRun();
  if (!active?.pid) return false;
  if (active.pid === process.pid) return false;
  return killTree(active.pid);
}

