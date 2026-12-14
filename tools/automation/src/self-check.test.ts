import assert from "node:assert/strict";
import fs from "node:fs";
import http from "node:http";
import os from "node:os";
import path from "node:path";
import test from "node:test";
import { quotaRetryAt } from "./agents.ts";
import { acquireLock, releaseLock } from "./lock.ts";
import { imageIngestionEvidence, parseReview } from "./review.ts";
import { publicationRefusal, selectNext, withinOvernightWindow } from "./orchestrator.ts";
import { repoRoot } from "./paths.ts";
import { redact } from "./redact.ts";
import { writeMorningReport } from "./report.ts";
import { startHub } from "./server.ts";
import { HubStore } from "./store.ts";
import type { Task } from "./types.ts";

const home = fs.mkdtempSync(path.join(os.tmpdir(), "myth-hub-"));
process.env.MYTH_AUTOMATION_HOME = home;
const scope = path.join(home, "sandbox");
fs.mkdirSync(scope, { recursive: true });

function task(partial: Partial<Task>): Task {
  return {
    id: partial.id || "task_test",
    title: partial.title || "Fixture",
    description: partial.description || "A disposable check.",
    priority: partial.priority ?? 10,
    assignedAgent: partial.assignedAgent || "cursor",
    dependencies: partial.dependencies || [],
    authorizedScope: partial.authorizedScope || scope,
    acceptanceCriteria: partial.acceptanceCriteria || "The file says 5.",
    referenceImages: partial.referenceImages || [],
    maxAttempts: partial.maxAttempts ?? 3,
    runtimeBudgetSeconds: partial.runtimeBudgetSeconds ?? 30,
    reviewRequirements: partial.reviewRequirements || "Review the file.",
    ownerApprovalRequired: partial.ownerApprovalRequired ?? false,
    publicationPermission: partial.publicationPermission || "none",
    state: partial.state || "READY",
    attempt: partial.attempt ?? 1,
    parentTaskId: partial.parentTaskId || null,
    corrective: partial.corrective || "",
    resultSummary: partial.resultSummary || "",
    blockedReason: partial.blockedReason || "",
    createdAt: partial.createdAt || "2026-12-14T00:00:00.000Z",
    updatedAt: partial.updatedAt || "2026-12-14T00:00:00.000Z",
    startedAt: partial.startedAt || null,
    finishedAt: partial.finishedAt || null,
    sortOrder: partial.sortOrder ?? 1,
    retryAfter: partial.retryAfter || null,
  };
}

test("a stated usage-limit clock is the retry time", () => {
  const at = quotaRetryAt("try again at 7:34 AM.", new Date(2026, 11, 14, 4, 0, 0));
  const when = new Date(at);
  assert.equal(when.getHours(), 7);
  assert.equal(when.getMinutes(), 34);
  assert.equal(when.getDate(), 14);
});

test("redaction hides assignment secrets", () => {
  assert.equal(redact("token=abc123"), "token=[redacted]");
});

test("review JSON and image evidence stay strict", () => {
  assert.equal(parseReview("not json"), null);
  const parsed = parseReview('{"verdict":"needs_fixes","summary":"wrong","defects":[{"category":"roads","detail":"4"}],"imagesIngested":["shot.png"],"acceptanceRecommendation":"withhold"}');
  assert.equal(parsed?.verdict, "needs_fixes");
  assert.equal(imageIngestionEvidence("user attached shot.png", ["C:/tmp/shot.png"]).ok, true);
  assert.equal(imageIngestionEvidence("no path", ["C:/tmp/shot.png"]).ok, false);
});

test("queue selection and overnight window", () => {
  const chosen = selectNext([task({ id: "a", priority: 1 }), task({ id: "b", priority: 9, state: "QUEUED" }), task({ id: "c", priority: 5 })]);
  assert.equal(chosen?.id, "c");
  assert.equal(withinOvernightWindow("23:00", "07:00", new Date(2026, 11, 14, 23, 30)), true);
  assert.equal(withinOvernightWindow("23:00", "07:00", new Date(2026, 11, 14, 12, 0)), false);
});

test("publication stays inside main and away from private paths", () => {
  assert.match(publicationRefusal("feature", "", "D:/GitHub/myth") || "", /branch/);
  assert.match(publicationRefusal("main", "?? work/secret.json\n", repoRoot) || "", /private/);
});

test("state survives a restart and an interrupted run does not resume itself", () => {
  const directory = path.join(home, "persist");
  const first = new HubStore(directory);
  const created = first.createTask({ title: "Persist", description: "Keep this row.", authorizedScope: scope });
  created.state = "RUNNING";
  first.saveTask(created);
  first.close();
  const second = new HubStore(directory);
  const recovered = second.recoverInterrupted();
  assert.deepEqual(recovered, [created.id]);
  assert.equal(second.getTask(created.id)?.state, "BLOCKED");
  const report = writeMorningReport(second, new Date(2026, 11, 14, 8, 0));
  assert.equal(fs.existsSync(path.join(report.directory, "report.md")), true);
  assert.match(fs.readFileSync(path.join(report.directory, "report.md"), "utf8"), /Persist/);
  second.close();
});

test("the project lock rejects a second writer", () => {
  const directory = path.join(home, "locks");
  fs.mkdirSync(directory, { recursive: true });
  assert.equal(acquireLock({ pid: process.pid, taskId: "one", agent: "cursor", cwd: scope, at: "now" }, directory), true);
  assert.equal(acquireLock({ pid: process.pid, taskId: "two", agent: "codex", cwd: scope, at: "now" }, directory), false);
  releaseLock("one", directory);
  assert.equal(acquireLock({ pid: process.pid, taskId: "two", agent: "codex", cwd: scope, at: "now" }, directory), true);
  releaseLock("two", directory);
});

function call(port: number, method: string, pathname: string, body?: string, dashboard = false): Promise<{ status: number; json: { tasks?: { id: string; state: string; blockedReason: string }[]; task?: { id: string }; control?: { mode: string }; agents?: { cursor: { state: string } }; error?: string } }> {
  return new Promise((resolve, reject) => {
    const req = http.request({
      host: "127.0.0.1",
      port,
      path: pathname,
      method,
      headers: {
        "Content-Type": "application/json",
        ...(dashboard ? { "X-Myth-Requested-With": "dashboard" } : {}),
      },
    }, (res) => {
      const chunks: Buffer[] = [];
      res.on("data", (chunk) => chunks.push(chunk));
      res.on("end", () => {
        const text = Buffer.concat(chunks).toString("utf8");
        let json = {};
        if (text) {
          try { json = JSON.parse(text); } catch { json = {}; }
        }
        resolve({ status: res.statusCode || 0, json });
      });
    });
    req.on("error", reject);
    req.end(body);
  });
}

test("dashboard requests, pause, cancel, and an unavailable Cursor agent", async () => {
  const hub = await startHub({ home: path.join(home, "http"), port: 0 });
  const denied = await call(hub.port, "POST", "/api/tasks", JSON.stringify({ title: "No", description: "No" }));
  assert.equal(denied.status, 403);
  const created = await call(hub.port, "POST", "/api/tasks", JSON.stringify({ title: "Disposable", description: "Do not touch the game.", authorizedScope: scope, publicationPermission: "none" }), true);
  assert.equal(created.status, 201);
  const taskId = created.json.task?.id || "";
  const overnight = await call(hub.port, "PUT", "/api/overnight", JSON.stringify({ enabled: true }), true);
  assert.equal(overnight.status, 400);
  await call(hub.port, "POST", "/api/control", JSON.stringify({ action: "start" }), true);
  let state = "";
  let reason = "";
  for (let i = 0; i < 20 && state !== "WAITING_FOR_OWNER"; i += 1) {
    await new Promise((resolve) => setTimeout(resolve, 250));
    const body = await call(hub.port, "GET", "/api/tasks");
    const found = body.json.tasks?.find((item) => item.id === taskId);
    state = found?.state || "";
    reason = found?.blockedReason || "";
  }
  assert.equal(state, "WAITING_FOR_OWNER");
  assert.match(reason, /Cursor Agent CLI/);
  await call(hub.port, "POST", "/api/tasks/" + taskId + "/cancel", "{}", true);
  const after = await call(hub.port, "GET", "/api/tasks");
  assert.equal(after.json.tasks?.find((item) => item.id === taskId)?.state, "CANCELLED");
  await call(hub.port, "POST", "/api/control", JSON.stringify({ action: "pause" }), true);
  await new Promise((resolve) => setTimeout(resolve, 2500));
  const overview = await call(hub.port, "GET", "/api/overview");
  assert.equal(overview.json.control?.mode, "stopped");
  assert.equal(overview.json.agents?.cursor.state, "UNAVAILABLE");
  const valley = await call(hub.port, "GET", "/media?root=repo&path=" + encodeURIComponent("docs/qa/evidence/timber-road-world/independent-visual-review/02-valley-reference/Valley-approved-reference.png"));
  assert.equal(valley.status, 200);
  const escaped = await call(hub.port, "GET", "/media?root=repo&path=" + encodeURIComponent("../hub.sqlite"));
  assert.equal(escaped.status, 404);
  await hub.stop();
});
