import fs from "node:fs";
import path from "node:path";
import { DatabaseSync } from "node:sqlite";
import { hubHome } from "./paths.ts";
import type { ControlState, OvernightConfig, StoredReview, Task, TaskDraft, TaskState } from "./types.ts";

const DEFAULT_OVERNIGHT: OvernightConfig = {
  enabled: false,
  startTime: "23:00",
  stopTime: "07:00",
  maxDurationMinutes: 240,
  maxRetries: 3,
  taskSelection: "authorized-ready",
  workingDirectories: [],
  publication: "none",
  enabledAt: null,
  sessionStartedAt: null,
};

function now(): string {
  return new Date().toISOString();
}

function id(prefix: string): string {
  return prefix + "_" + crypto.randomUUID();
}

export class HubStore {
  readonly db: DatabaseSync;
  readonly home: string;

  constructor(home = hubHome()) {
    this.home = home;
    fs.mkdirSync(home, { recursive: true });
    this.db = new DatabaseSync(path.join(home, "hub.sqlite"));
    this.db.exec("PRAGMA journal_mode = DELETE;");
    this.migrate();
  }

  private migrate(): void {
    this.db.exec(`
      CREATE TABLE IF NOT EXISTS tasks (
        id TEXT PRIMARY KEY,
        title TEXT NOT NULL,
        description TEXT NOT NULL,
        priority INTEGER NOT NULL,
        assigned_agent TEXT NOT NULL,
        dependencies TEXT NOT NULL,
        authorized_scope TEXT NOT NULL,
        acceptance_criteria TEXT NOT NULL,
        reference_images TEXT NOT NULL,
        max_attempts INTEGER NOT NULL,
        runtime_budget_seconds INTEGER NOT NULL,
        review_requirements TEXT NOT NULL,
        owner_approval_required INTEGER NOT NULL,
        publication_permission TEXT NOT NULL,
        state TEXT NOT NULL,
        attempt INTEGER NOT NULL,
        parent_task_id TEXT,
        corrective TEXT NOT NULL,
        result_summary TEXT NOT NULL,
        blocked_reason TEXT NOT NULL,
        created_at TEXT NOT NULL,
        updated_at TEXT NOT NULL,
        started_at TEXT,
        finished_at TEXT,
        sort_order INTEGER NOT NULL,
        retry_after TEXT
      );
      CREATE TABLE IF NOT EXISTS runs (
        id TEXT PRIMARY KEY,
        task_id TEXT NOT NULL,
        agent TEXT NOT NULL,
        role TEXT NOT NULL,
        pid INTEGER,
        started_at TEXT NOT NULL,
        finished_at TEXT,
        exit_code INTEGER,
        stdout_path TEXT,
        stderr_path TEXT,
        verdict TEXT,
        commit_sha TEXT,
        publication_status TEXT
      );
      CREATE TABLE IF NOT EXISTS logs (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        at TEXT NOT NULL,
        level TEXT NOT NULL,
        task_id TEXT,
        message TEXT NOT NULL
      );
      CREATE TABLE IF NOT EXISTS audit (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        at TEXT NOT NULL,
        task_id TEXT NOT NULL,
        agent TEXT NOT NULL,
        changes TEXT NOT NULL,
        tests TEXT NOT NULL,
        verdict TEXT NOT NULL,
        commit_sha TEXT,
        publication_status TEXT NOT NULL
      );
      CREATE TABLE IF NOT EXISTS reviews (
        id TEXT PRIMARY KEY,
        task_id TEXT NOT NULL,
        at TEXT NOT NULL,
        verdict TEXT NOT NULL,
        summary TEXT NOT NULL,
        defects_json TEXT NOT NULL,
        images_json TEXT NOT NULL,
        ingestion_ok INTEGER NOT NULL,
        ingestion_reason TEXT NOT NULL,
        recommendation TEXT NOT NULL,
        owner_decision TEXT NOT NULL,
        owner_note TEXT NOT NULL
      );
      CREATE TABLE IF NOT EXISTS control (
        id INTEGER PRIMARY KEY CHECK (id = 1),
        mode TEXT NOT NULL,
        overnight_json TEXT NOT NULL,
        active_run_id TEXT
      );
    `);
    const row = this.db.prepare("SELECT id FROM control WHERE id = 1").get();
    if (!row) {
      this.db.prepare("INSERT INTO control (id, mode, overnight_json, active_run_id) VALUES (1, 'stopped', ?, NULL)")
        .run(JSON.stringify(DEFAULT_OVERNIGHT));
    }
  }

  close(): void {
    this.db.close();
  }

  log(level: string, message: string, taskId: string | null = null): void {
    this.db.prepare("INSERT INTO logs (at, level, task_id, message) VALUES (?, ?, ?, ?)").run(now(), level, taskId, message);
  }

  logs(query = "", taskId = ""): { at: string; level: string; taskId: string | null; message: string }[] {
    const rows = this.db.prepare("SELECT at, level, task_id, message FROM logs ORDER BY id DESC LIMIT 400").all() as Record<string, string | null>[];
    return rows
      .map((row) => ({ at: String(row.at), level: String(row.level), taskId: row.task_id, message: String(row.message) }))
      .filter((row) => (!query || row.message.toLowerCase().includes(query.toLowerCase())) && (!taskId || row.taskId === taskId));
  }

  createTask(draft: TaskDraft): Task {
    const stamp = now();
    const task: Task = {
      id: id("task"),
      title: draft.title.trim(),
      description: draft.description.trim(),
      priority: draft.priority ?? 50,
      assignedAgent: draft.assignedAgent ?? "cursor",
      dependencies: draft.dependencies ?? [],
      authorizedScope: draft.authorizedScope?.trim() || "",
      acceptanceCriteria: draft.acceptanceCriteria?.trim() || "",
      referenceImages: draft.referenceImages ?? [],
      maxAttempts: Math.min(Math.max(draft.maxAttempts ?? 3, 1), 3),
      runtimeBudgetSeconds: draft.runtimeBudgetSeconds ?? 1200,
      reviewRequirements: draft.reviewRequirements?.trim() || "Independent review is required before completion.",
      ownerApprovalRequired: draft.ownerApprovalRequired ?? false,
      publicationPermission: draft.publicationPermission ?? "none",
      state: "QUEUED",
      attempt: 1,
      parentTaskId: null,
      corrective: "",
      resultSummary: "",
      blockedReason: "",
      createdAt: stamp,
      updatedAt: stamp,
      startedAt: null,
      finishedAt: null,
      sortOrder: this.nextSort(),
      retryAfter: null,
    };
    if (!task.title || !task.description) throw new Error("A task needs a title and a description.");
    this.insertTask(task);
    this.log("info", "Queued " + task.id + " " + task.title, task.id);
    return task;
  }

  private nextSort(): number {
    const row = this.db.prepare("SELECT COALESCE(MAX(sort_order), 0) AS n FROM tasks").get() as { n: number };
    return Number(row.n) + 1;
  }

  private insertTask(task: Task): void {
    this.db.prepare(`INSERT INTO tasks (
      id, title, description, priority, assigned_agent, dependencies, authorized_scope, acceptance_criteria,
      reference_images, max_attempts, runtime_budget_seconds, review_requirements, owner_approval_required,
      publication_permission, state, attempt, parent_task_id, corrective, result_summary, blocked_reason,
      created_at, updated_at, started_at, finished_at, sort_order, retry_after
    ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`).run(
      task.id, task.title, task.description, task.priority, task.assignedAgent, JSON.stringify(task.dependencies),
      task.authorizedScope, task.acceptanceCriteria, JSON.stringify(task.referenceImages), task.maxAttempts,
      task.runtimeBudgetSeconds, task.reviewRequirements, task.ownerApprovalRequired ? 1 : 0, task.publicationPermission,
      task.state, task.attempt, task.parentTaskId, task.corrective, task.resultSummary, task.blockedReason,
      task.createdAt, task.updatedAt, task.startedAt, task.finishedAt, task.sortOrder, task.retryAfter,
    );
  }

  listTasks(): Task[] {
    const rows = this.db.prepare("SELECT * FROM tasks ORDER BY sort_order ASC, priority DESC").all() as Record<string, unknown>[];
    return rows.map(mapTask);
  }

  getTask(taskId: string): Task | null {
    const row = this.db.prepare("SELECT * FROM tasks WHERE id = ?").get(taskId) as Record<string, unknown> | undefined;
    return row ? mapTask(row) : null;
  }

  saveTask(task: Task): void {
    task.updatedAt = now();
    this.db.prepare(`UPDATE tasks SET title=?, description=?, priority=?, assigned_agent=?, dependencies=?, authorized_scope=?,
      acceptance_criteria=?, reference_images=?, max_attempts=?, runtime_budget_seconds=?, review_requirements=?,
      owner_approval_required=?, publication_permission=?, state=?, attempt=?, parent_task_id=?, corrective=?,
      result_summary=?, blocked_reason=?, updated_at=?, started_at=?, finished_at=?, sort_order=?, retry_after=?
      WHERE id=?`).run(
      task.title, task.description, task.priority, task.assignedAgent, JSON.stringify(task.dependencies), task.authorizedScope,
      task.acceptanceCriteria, JSON.stringify(task.referenceImages), task.maxAttempts, task.runtimeBudgetSeconds, task.reviewRequirements,
      task.ownerApprovalRequired ? 1 : 0, task.publicationPermission, task.state, task.attempt, task.parentTaskId, task.corrective,
      task.resultSummary, task.blockedReason, task.updatedAt, task.startedAt, task.finishedAt, task.sortOrder, task.retryAfter, task.id,
    );
  }

  reorder(ids: string[]): void {
    const update = this.db.prepare("UPDATE tasks SET sort_order = ?, updated_at = ? WHERE id = ?");
    ids.forEach((taskId, index) => update.run(index + 1, now(), taskId));
  }

  openRun(taskId: string, agent: string, role: string, pid: number | null): string {
    const runId = id("run");
    this.db.prepare("INSERT INTO runs (id, task_id, agent, role, pid, started_at) VALUES (?, ?, ?, ?, ?, ?)").run(runId, taskId, agent, role, pid, now());
    this.db.prepare("UPDATE control SET active_run_id = ? WHERE id = 1").run(runId);
    return runId;
  }

  finishRun(runId: string, fields: { exitCode: number | null; stdoutPath: string; stderrPath: string; verdict: string; commitSha: string; publicationStatus: string }): void {
    this.db.prepare("UPDATE runs SET finished_at=?, exit_code=?, stdout_path=?, stderr_path=?, verdict=?, commit_sha=?, publication_status=? WHERE id=?")
      .run(now(), fields.exitCode, fields.stdoutPath, fields.stderrPath, fields.verdict, fields.commitSha, fields.publicationStatus, runId);
    this.db.prepare("UPDATE control SET active_run_id = NULL WHERE id = 1 AND active_run_id = ?").run(runId);
  }

  activeRun(): { id: string; taskId: string; agent: string; pid: number | null; role: string } | null {
    const row = this.db.prepare("SELECT id, task_id, agent, pid, role FROM runs WHERE finished_at IS NULL ORDER BY started_at DESC LIMIT 1").get() as Record<string, unknown> | undefined;
    if (!row) return null;
    return { id: String(row.id), taskId: String(row.task_id), agent: String(row.agent), pid: row.pid == null ? null : Number(row.pid), role: String(row.role) };
  }

  setRunPid(runId: string, pid: number): void {
    this.db.prepare("UPDATE runs SET pid = ? WHERE id = ?").run(pid, runId);
  }

  audit(entry: { taskId: string; agent: string; changes: string; tests: string; verdict: string; commitSha: string; publicationStatus: string }): void {
    this.db.prepare("INSERT INTO audit (at, task_id, agent, changes, tests, verdict, commit_sha, publication_status) VALUES (?, ?, ?, ?, ?, ?, ?, ?)")
      .run(now(), entry.taskId, entry.agent, entry.changes, entry.tests, entry.verdict, entry.commitSha, entry.publicationStatus);
  }

  audits(): Record<string, unknown>[] {
    return this.db.prepare("SELECT * FROM audit ORDER BY id DESC LIMIT 100").all() as Record<string, unknown>[];
  }

  saveReview(review: StoredReview): void {
    this.db.prepare(`INSERT INTO reviews (id, task_id, at, verdict, summary, defects_json, images_json, ingestion_ok, ingestion_reason, recommendation, owner_decision, owner_note)
      VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`).run(
      review.id, review.taskId, review.at, review.verdict, review.summary, JSON.stringify(review.defects), JSON.stringify(review.imagesIngested),
      review.ingestionOk ? 1 : 0, review.ingestionReason, review.recommendation, review.ownerDecision, review.ownerNote,
    );
  }

  latestReview(taskId = ""): StoredReview | null {
    const row = (taskId
      ? this.db.prepare("SELECT * FROM reviews WHERE task_id = ? ORDER BY at DESC LIMIT 1").get(taskId)
      : this.db.prepare("SELECT * FROM reviews ORDER BY at DESC LIMIT 1").get()) as Record<string, unknown> | undefined;
    return row ? mapReview(row) : null;
  }

  reviews(): StoredReview[] {
    return (this.db.prepare("SELECT * FROM reviews ORDER BY at DESC LIMIT 50").all() as Record<string, unknown>[]).map(mapReview);
  }

  setOwnerDecision(reviewId: string, decision: string, note: string): void {
    this.db.prepare("UPDATE reviews SET owner_decision = ?, owner_note = ? WHERE id = ?").run(decision, note, reviewId);
  }

  control(): ControlState {
    const row = this.db.prepare("SELECT mode, overnight_json, active_run_id FROM control WHERE id = 1").get() as { mode: ControlState["mode"]; overnight_json: string; active_run_id: string | null };
    const overnight = { ...DEFAULT_OVERNIGHT, ...JSON.parse(row.overnight_json) } as OvernightConfig;
    return { mode: row.mode, overnight, activeRunId: row.active_run_id };
  }

  setMode(mode: ControlState["mode"]): void {
    this.db.prepare("UPDATE control SET mode = ? WHERE id = 1").run(mode);
    this.log("info", "Control mode " + mode);
  }

  setOvernight(overnight: OvernightConfig): void {
    this.db.prepare("UPDATE control SET overnight_json = ? WHERE id = 1").run(JSON.stringify(overnight));
  }

  counts(): Record<string, number> {
    const counts: Record<string, number> = {};
    for (const row of this.db.prepare("SELECT state, COUNT(*) AS n FROM tasks GROUP BY state").all() as { state: string; n: number }[]) {
      counts[row.state] = Number(row.n);
    }
    return counts;
  }

  recoverInterrupted(): string[] {
    const recovered: string[] = [];
    for (const task of this.listTasks()) {
      if (task.state !== "RUNNING" && task.state !== "BUILDING" && task.state !== "TESTING" && task.state !== "REVIEWING") continue;
      const run = this.activeRun();
      const alive = run?.pid ? pidAlive(run.pid) : false;
      if (alive) continue;
      task.state = "BLOCKED";
      task.blockedReason = "The hub restarted before the agent process recorded a result. Retry starts a new attempt and does not resume a hidden process.";
      task.finishedAt = now();
      this.saveTask(task);
      if (run) this.finishRun(run.id, { exitCode: null, stdoutPath: "", stderrPath: "", verdict: "", commitSha: "", publicationStatus: "interrupted" });
      recovered.push(task.id);
      this.log("warn", task.blockedReason, task.id);
    }
    return recovered;
  }
}

function pidAlive(pid: number): boolean {
  try {
    process.kill(pid, 0);
    return true;
  } catch {
    return false;
  }
}

function mapTask(row: Record<string, unknown>): Task {
  return {
    id: String(row.id),
    title: String(row.title),
    description: String(row.description),
    priority: Number(row.priority),
    assignedAgent: row.assigned_agent === "codex" ? "codex" : "cursor",
    dependencies: JSON.parse(String(row.dependencies)) as string[],
    authorizedScope: String(row.authorized_scope),
    acceptanceCriteria: String(row.acceptance_criteria),
    referenceImages: JSON.parse(String(row.reference_images)) as string[],
    maxAttempts: Number(row.max_attempts),
    runtimeBudgetSeconds: Number(row.runtime_budget_seconds),
    reviewRequirements: String(row.review_requirements),
    ownerApprovalRequired: Number(row.owner_approval_required) === 1,
    publicationPermission: row.publication_permission === "origin-main" ? "origin-main" : "none",
    state: String(row.state) as TaskState,
    attempt: Number(row.attempt),
    parentTaskId: row.parent_task_id ? String(row.parent_task_id) : null,
    corrective: String(row.corrective),
    resultSummary: String(row.result_summary),
    blockedReason: String(row.blocked_reason),
    createdAt: String(row.created_at),
    updatedAt: String(row.updated_at),
    startedAt: row.started_at ? String(row.started_at) : null,
    finishedAt: row.finished_at ? String(row.finished_at) : null,
    sortOrder: Number(row.sort_order),
    retryAfter: row.retry_after ? String(row.retry_after) : null,
  };
}

function mapReview(row: Record<string, unknown>): StoredReview {
  return {
    id: String(row.id),
    taskId: String(row.task_id),
    at: String(row.at),
    verdict: String(row.verdict),
    summary: String(row.summary),
    defects: JSON.parse(String(row.defects_json)),
    imagesIngested: JSON.parse(String(row.images_json)),
    ingestionOk: Number(row.ingestion_ok) === 1,
    ingestionReason: String(row.ingestion_reason),
    recommendation: String(row.recommendation),
    ownerDecision: String(row.owner_decision),
    ownerNote: String(row.owner_note),
  };
}

export function assertPublishAllowed(task: Task, statusText: string, branch: string): string | null {
  if (task.publicationPermission !== "origin-main") return "Publication is not authorized for this task.";
  if (task.ownerApprovalRequired) return "Owner approval is still required.";
  if (branch !== "main") return "Publication is only allowed from main. Current branch: " + branch;
  if (/^(\?\?|[ MADRCU]{1,2})\s+/.test(statusText) && /(?:^|\n)\s*(?:M |\?\? )?(\.env|work\/|dist\/)/.test(statusText)) {
    return "The worktree contains private or generated paths. Publication was not started.";
  }
  return null;
}
