import fs from "node:fs";
import http from "node:http";
import path from "node:path";
import { probeEditor } from "./agents.ts";
import { agentSnapshot, cancelActive, tick } from "./orchestrator.ts";
import { automationRoot, hubHome, insideRoot, repoRoot } from "./paths.ts";
import { writeMorningReport } from "./report.ts";
import { HubStore } from "./store.ts";
import type { OvernightConfig, TaskDraft } from "./types.ts";

const IMAGE = new Set([".png", ".jpg", ".jpeg", ".webp", ".gif"]);

export interface HubServer {
  server: http.Server;
  store: HubStore;
  port: number;
  stop(): Promise<void>;
}

function readBody(req: http.IncomingMessage): Promise<string> {
  return new Promise((resolve, reject) => {
    const chunks: Buffer[] = [];
    let size = 0;
    req.on("data", (chunk: Buffer) => {
      size += chunk.length;
      if (size > 1_000_000) reject(new Error("Body too large."));
      else chunks.push(chunk);
    });
    req.on("end", () => resolve(Buffer.concat(chunks).toString("utf8")));
    req.on("error", reject);
  });
}

function send(res: http.ServerResponse, status: number, body: unknown, type = "application/json"): void {
  const payload = type === "application/json" ? JSON.stringify(body) : String(body);
  res.writeHead(status, { "Content-Type": type + "; charset=utf-8", "X-Content-Type-Options": "nosniff", "Cache-Control": "no-store" });
  res.end(payload);
}

export function startHub(options: { home?: string; port?: number; host?: string } = {}): Promise<HubServer> {
  const store = new HubStore(options.home || hubHome());
  store.recoverInterrupted();
  const host = options.host || "127.0.0.1";
  const requested = options.port ?? Number(process.env.MYTH_AUTOMATION_PORT || 18770);
  let boundPort = requested;
  let ticking = false;
  const timer = setInterval(() => {
    if (ticking) return;
    ticking = true;
    tick(store).catch((error: Error) => store.log("error", error.message)).finally(() => { ticking = false; });
  }, 2000);
  const dashboard = path.join(automationRoot, "dashboard");
  const server = http.createServer(async (req, res) => {
    try {
      const url = new URL(req.url || "/", "http://127.0.0.1");
      if (host !== "127.0.0.1") {
        send(res, 500, { error: "The hub refuses a non-local bind." });
        return;
      }
      if (req.method === "GET" && (url.pathname === "/" || url.pathname === "/index.html")) {
        send(res, 200, fs.readFileSync(path.join(dashboard, "index.html"), "utf8"), "text/html");
        return;
      }
      if (req.method === "GET" && (url.pathname === "/app.js" || url.pathname === "/app.css")) {
        const type = url.pathname.endsWith(".js") ? "text/javascript" : "text/css";
        send(res, 200, fs.readFileSync(path.join(dashboard, path.basename(url.pathname)), "utf8"), type);
        return;
      }
      if (req.method === "GET" && url.pathname === "/media") {
        serveMedia(url, res, store.home);
        return;
      }
      if (req.method !== "GET" && !mutationAllowed(req, boundPort)) {
        send(res, 403, { error: "State changes require a local dashboard request." });
        return;
      }
      if (req.method === "GET" && url.pathname === "/api/overview") {
        const control = store.control();
        const agents = agentSnapshot();
        const editor = probeEditor();
        send(res, 200, {
          control,
          counts: store.counts(),
          agents,
          editor,
          active: store.activeRun(),
          startedAt: process.env.MYTH_AUTOMATION_STARTED || null,
          usage: { cursor: "not exposed by the installed CLI", codex: "not exposed by codex login status" },
          lastError: store.logs("").find((line) => line.level === "warn" || line.level === "error")?.message || "",
        });
        return;
      }
      if (req.method === "GET" && url.pathname === "/api/tasks") {
        send(res, 200, { tasks: store.listTasks() });
        return;
      }
      if (req.method === "POST" && url.pathname === "/api/tasks") {
        const body = JSON.parse(await readBody(req)) as TaskDraft;
        send(res, 201, { task: store.createTask(body) });
        return;
      }
      if (req.method === "POST" && url.pathname === "/api/tasks/reorder") {
        const body = JSON.parse(await readBody(req)) as { ids: string[] };
        store.reorder(body.ids || []);
        send(res, 200, { tasks: store.listTasks() });
        return;
      }
      const taskMatch = url.pathname.match(/^\/api\/tasks\/([^/]+)(?:\/(cancel|retry))?$/);
      if (taskMatch && req.method === "POST") {
        const task = store.getTask(decodeURIComponent(taskMatch[1]));
        if (!task) { send(res, 404, { error: "Task not found." }); return; }
        if (taskMatch[2] === "cancel") {
          if (store.activeRun()?.taskId === task.id) cancelActive(store);
          task.state = "CANCELLED";
          task.finishedAt = new Date().toISOString();
          task.blockedReason = "Cancelled by the owner.";
          store.saveTask(task);
          store.log("info", task.blockedReason, task.id);
        } else if (taskMatch[2] === "retry") {
          task.state = "READY";
          task.blockedReason = "";
          task.retryAfter = null;
          store.saveTask(task);
          store.log("info", "Owner retried " + task.id, task.id);
        }
        send(res, 200, { task: store.getTask(task.id) });
        return;
      }
      if (req.method === "PATCH" && taskMatch) {
        const task = store.getTask(decodeURIComponent(taskMatch[1]));
        if (!task) { send(res, 404, { error: "Task not found." }); return; }
        const body = JSON.parse(await readBody(req)) as Partial<TaskDraft>;
        if (body.title) task.title = body.title;
        if (body.description) task.description = body.description;
        if (body.priority != null) task.priority = body.priority;
        if (body.assignedAgent) task.assignedAgent = body.assignedAgent;
        if (body.dependencies) task.dependencies = body.dependencies;
        if (body.authorizedScope != null) task.authorizedScope = body.authorizedScope;
        if (body.acceptanceCriteria != null) task.acceptanceCriteria = body.acceptanceCriteria;
        if (body.referenceImages) task.referenceImages = body.referenceImages;
        if (body.ownerApprovalRequired != null) task.ownerApprovalRequired = body.ownerApprovalRequired;
        if (body.publicationPermission) task.publicationPermission = body.publicationPermission;
        store.saveTask(task);
        send(res, 200, { task });
        return;
      }
      if (req.method === "GET" && url.pathname === "/api/logs") {
        send(res, 200, { logs: store.logs(url.searchParams.get("q") || "", url.searchParams.get("taskId") || "") });
        return;
      }
      if (req.method === "GET" && url.pathname === "/api/reviews") {
        send(res, 200, { reviews: store.reviews(), reference: "docs/qa/evidence/timber-road-world/independent-visual-review/02-valley-reference/Valley-approved-reference.png" });
        return;
      }
      if (req.method === "POST" && url.pathname.startsWith("/api/reviews/") && url.pathname.endsWith("/decision")) {
        const reviewId = decodeURIComponent(url.pathname.split("/")[3]);
        const body = JSON.parse(await readBody(req)) as { decision: string; note?: string };
        if (body.decision !== "approve" && body.decision !== "reject") { send(res, 400, { error: "Decision must be approve or reject." }); return; }
        const review = store.reviews().find((item) => item.id === reviewId);
        if (!review) { send(res, 404, { error: "Review not found." }); return; }
        store.setOwnerDecision(reviewId, body.decision, body.note || "");
        const task = store.getTask(review.taskId);
        if (task) {
          task.state = body.decision === "approve" ? "COMPLETED" : "BLOCKED";
          task.finishedAt = new Date().toISOString();
          task.blockedReason = body.decision === "reject" ? "Owner rejected the review." : "";
          task.resultSummary = body.decision === "approve" ? "Owner approved." : task.resultSummary;
          store.saveTask(task);
          store.log("info", "Owner " + body.decision + " " + reviewId, task.id);
        }
        send(res, 200, { ok: true });
        return;
      }
      if (req.method === "POST" && url.pathname === "/api/control") {
        const body = JSON.parse(await readBody(req)) as { action: string };
        applyControl(store, body.action);
        send(res, 200, { control: store.control() });
        return;
      }
      if (req.method === "GET" && url.pathname === "/api/overnight") {
        send(res, 200, store.control().overnight);
        return;
      }
      if (req.method === "PUT" && url.pathname === "/api/overnight") {
        const body = JSON.parse(await readBody(req)) as OvernightConfig & { confirm?: string };
        const current = store.control().overnight;
        if (body.enabled && body.confirm !== "ENABLE_OVERNIGHT") {
          send(res, 400, { error: "Enabling overnight requires confirm ENABLE_OVERNIGHT." });
          return;
        }
        const next: OvernightConfig = {
          enabled: Boolean(body.enabled),
          startTime: body.startTime || current.startTime,
          stopTime: body.stopTime || current.stopTime,
          maxDurationMinutes: Number(body.maxDurationMinutes || current.maxDurationMinutes),
          maxRetries: Math.min(Number(body.maxRetries || current.maxRetries), 3),
          taskSelection: body.taskSelection || current.taskSelection,
          workingDirectories: Array.isArray(body.workingDirectories) ? body.workingDirectories : current.workingDirectories,
          publication: body.publication === "origin-main" ? "origin-main" : "none",
          enabledAt: body.enabled ? new Date().toISOString() : null,
          sessionStartedAt: body.enabled ? current.sessionStartedAt : null,
        };
        store.setOvernight(next);
        store.log("info", next.enabled ? "Owner enabled overnight mode." : "Overnight mode is off.");
        send(res, 200, next);
        return;
      }
      if (req.method === "POST" && url.pathname === "/api/report") {
        send(res, 200, writeMorningReport(store));
        return;
      }
      send(res, 404, { error: "Not found." });
    } catch (error) {
      send(res, 400, { error: error instanceof Error ? error.message : "Bad request." });
    }
  });
  return new Promise((resolve) => {
    server.listen(requested, host, () => {
      const address = server.address();
      const port = typeof address === "object" && address ? address.port : requested;
      boundPort = port;
      resolve({
        server,
        store,
        port,
        stop: () => new Promise((done) => {
          clearInterval(timer);
          server.close(() => { store.close(); done(); });
        }),
      });
    });
  });
}

function mutationAllowed(req: http.IncomingMessage, port: number): boolean {
  const host = String(req.headers.host || "");
  if (host !== "127.0.0.1:" + port && host !== "localhost:" + port) return false;
  const origin = req.headers.origin;
  if (origin && origin !== "http://127.0.0.1:" + port && origin !== "http://localhost:" + port) return false;
  return req.headers["x-myth-requested-with"] === "dashboard";
}

function applyControl(store: HubStore, action: string): void {
  if (action === "start") store.setMode("running");
  else if (action === "pause") store.setMode("pause_after_current");
  else if (action === "resume") store.setMode("running");
  else if (action === "stop") store.setMode("stopped");
  else if (action === "emergency") {
    cancelActive(store);
    store.setMode("stopped");
    const active = store.listTasks().find((task) => task.state === "RUNNING" || task.state === "REVIEWING" || task.state === "TESTING" || task.state === "BUILDING");
    if (active) {
      active.state = "CANCELLED";
      active.blockedReason = "Emergency stop cancelled the hub-owned process.";
      active.finishedAt = new Date().toISOString();
      store.saveTask(active);
    }
    store.log("warn", "Emergency stop.");
  } else if (action === "overnight") {
    const overnight = store.control().overnight;
    if (!overnight.enabled) throw new Error("Overnight mode is off. Enable it explicitly before starting it.");
    overnight.sessionStartedAt = new Date().toISOString();
    store.setOvernight(overnight);
    store.setMode("overnight");
  } else throw new Error("Unknown control.");
}

function serveMedia(url: URL, res: http.ServerResponse, home: string): void {
  const rootName = url.searchParams.get("root") || "repo";
  const rel = url.searchParams.get("path") || "";
  const base = rootName === "hub" ? home : repoRoot;
  const resolved = insideRoot(base, rel);
  if (!resolved || !IMAGE.has(path.extname(resolved).toLowerCase()) || !fs.existsSync(resolved) || !fs.statSync(resolved).isFile()) {
    send(res, 404, { error: "Image not available." });
    return;
  }
  const types: Record<string, string> = { ".png": "image/png", ".jpg": "image/jpeg", ".jpeg": "image/jpeg", ".webp": "image/webp", ".gif": "image/gif" };
  res.writeHead(200, { "Content-Type": types[path.extname(resolved).toLowerCase()] || "application/octet-stream", "Cache-Control": "no-store" });
  fs.createReadStream(resolved).pipe(res);
}
