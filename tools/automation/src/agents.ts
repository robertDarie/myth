import { spawn, spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { redact } from "./redact.ts";
import type { AgentProbe } from "./types.ts";

export interface CommandResult {
  exitCode: number | null;
  stdout: string;
  stderr: string;
  timedOut: boolean;
  pid: number | null;
}

function runCapture(command: string, args: string[]): { code: number | null; text: string } {
  const result = spawnSync(command, args, { encoding: "utf8", windowsHide: true, timeout: 8000 });
  const text = redact(`${result.stdout || ""}\n${result.stderr || ""}`).trim();
  return { code: result.status, text };
}

function where(name: string): string | null {
  const result = spawnSync("where.exe", [name], { encoding: "utf8", windowsHide: true, timeout: 8000 });
  if (result.status !== 0) return null;
  const line = (result.stdout || "").split(/\r?\n/).map((item) => item.trim()).find(Boolean);
  return line || null;
}

export function findCodex(): string | null {
  const onPath = where("codex");
  if (onPath && fs.existsSync(onPath)) return onPath;
  const root = path.join(process.env.LOCALAPPDATA || "", "OpenAI", "Codex", "bin");
  if (!fs.existsSync(root)) return null;
  const hits: { file: string; mtime: number }[] = [];
  for (const dir of fs.readdirSync(root)) {
    const file = path.join(root, dir, "codex.exe");
    if (fs.existsSync(file)) hits.push({ file, mtime: fs.statSync(file).mtimeMs });
  }
  hits.sort((a, b) => b.mtime - a.mtime);
  return hits[0]?.file ?? null;
}

const probeCache = new Map<string, { at: number; probe: AgentProbe }>();

function cached(name: string, load: () => AgentProbe): AgentProbe {
  const hit = probeCache.get(name);
  if (hit && Date.now() - hit.at < 15000) return hit.probe;
  const probe = load();
  probeCache.set(name, { at: Date.now(), probe });
  return probe;
}

export function probeCursor(): AgentProbe {
  return cached("cursor", probeCursorNow);
}

function probeCursorNow(): AgentProbe {
  const command = where("cursor-agent") || "";
  const agent = command ? "" : where("agent") || "";
  const bin = command || agent;
  if (!bin) {
    return {
      name: "cursor",
      state: "UNAVAILABLE",
      version: "",
      auth: "not checked",
      reason: "Cursor Agent CLI is not installed. The Cursor editor command opens the window and is not a headless agent. Official install, then a subscription login: irm https://cursor.com/install?win32=true | iex ; cursor-agent login. Do not set CURSOR_API_KEY for this hub.",
      command: "",
    };
  }
  const version = runCapture(bin, ["--version"]);
  const identity = (version.text + " " + path.basename(bin)).toLowerCase();
  if (agent && !command && !identity.includes("cursor")) {
    return {
      name: "cursor",
      state: "UNAVAILABLE",
      version: version.text.split("\n")[0] || "",
      auth: "not cursor",
      reason: "The agent command on PATH is not Cursor Agent CLI. Use cursor-agent so another product does not receive the task.",
      command: bin,
    };
  }
  const status = runCapture(bin, ["status"]);
  const loggedIn = /logged in/i.test(status.text) && !/not logged in/i.test(status.text);
  return {
    name: "cursor",
    state: loggedIn ? "AVAILABLE" : "UNAVAILABLE",
    version: version.text.split("\n")[0] || "",
    auth: loggedIn ? "subscription login" : "not logged in",
    reason: loggedIn ? "" : "Cursor Agent CLI is installed but not logged in. The owner must run cursor-agent login. This hub will not set an API key.",
    command: bin,
  };
}

export function probeCodex(): AgentProbe {
  return cached("codex", probeCodexNow);
}

function probeCodexNow(): AgentProbe {
  const command = findCodex() || "";
  if (!command) {
    return {
      name: "codex",
      state: "UNAVAILABLE",
      version: "",
      auth: "missing",
      reason: "Codex CLI was not found on PATH or under %LOCALAPPDATA%\\OpenAI\\Codex\\bin.",
      command: "",
    };
  }
  const version = runCapture(command, ["--version"]);
  const status = runCapture(command, ["login", "status"]);
  const chatGpt = /logged in using chatgpt/i.test(status.text);
  const apiKey = /api key/i.test(status.text);
  if (apiKey && !chatGpt) {
    return {
      name: "codex",
      state: "UNAVAILABLE",
      version: version.text.split("\n")[0] || "",
      auth: "API key",
      reason: "Codex is authenticated with an API key. This hub will not run it, because that can add usage-based billing. Sign in with ChatGPT subscription login instead.",
      command,
    };
  }
  return {
    name: "codex",
    state: chatGpt ? "AVAILABLE" : "UNAVAILABLE",
    version: version.text.split("\n")[0] || "",
    auth: chatGpt ? "ChatGPT" : "not logged in",
    reason: chatGpt ? "" : "Codex CLI is installed but login status did not report ChatGPT. The owner must run codex login.",
    command,
  };
}

export function probeEditor(): { version: string; reason: string } {
  const command = where("cursor") || "";
  if (!command) return { version: "", reason: "cursor was not found on PATH." };
  const version = runCapture(command, ["--version"]);
  const line = version.text.split(/\r?\n/).map((item) => item.trim()).filter(Boolean)[0] || "";
  return { version: line, reason: "This command opens the editor. It is not used to run tasks." };
}

export function spawnCommand(command: string, args: string[], options: { cwd: string; timeoutMs: number; stdin?: string; onPid?: (pid: number) => void }): Promise<CommandResult> {
  return new Promise((resolve) => {
    const child = spawn(command, args, { cwd: options.cwd, windowsHide: true, stdio: ["pipe", "pipe", "pipe"] });
    let stdout = "";
    let stderr = "";
    let timedOut = false;
    const timer = setTimeout(() => {
      timedOut = true;
      if (child.pid) killTree(child.pid);
    }, options.timeoutMs);
    if (child.pid && options.onPid) options.onPid(child.pid);
    child.stdout.setEncoding("utf8");
    child.stderr.setEncoding("utf8");
    child.stdout.on("data", (chunk) => { stdout += chunk; });
    child.stderr.on("data", (chunk) => { stderr += chunk; });
    child.on("error", (error) => {
      clearTimeout(timer);
      resolve({ exitCode: null, stdout: redact(stdout), stderr: redact(stderr + "\n" + error.message), timedOut, pid: child.pid ?? null });
    });
    child.on("close", (code) => {
      clearTimeout(timer);
      resolve({ exitCode: code, stdout: redact(stdout), stderr: redact(stderr), timedOut, pid: child.pid ?? null });
    });
    if (options.stdin) child.stdin.end(options.stdin);
    else child.stdin.end();
  });
}

export function killTree(pid: number): boolean {
  if (!pid || pid === process.pid) return false;
  const result = spawnSync("taskkill", ["/PID", String(pid), "/T", "/F"], { encoding: "utf8", windowsHide: true });
  return result.status === 0;
}

export function quotaSignal(text: string): boolean {
  return /usage limit|rate limit|insufficient_quota|too many requests|hit your usage|\b429\b/i.test(text);
}

export function quotaRetryAt(text: string, now = new Date()): string {
  const match = /try again at (\d{1,2}):(\d{2})\s*(AM|PM)/i.exec(text);
  if (!match) return new Date(now.getTime() + 15 * 60 * 1000).toISOString();
  let hour = Number(match[1]) % 12;
  if (match[3].toUpperCase() === "PM") hour += 12;
  const when = new Date(now);
  when.setHours(hour, Number(match[2]), 0, 0);
  if (when.getTime() <= now.getTime()) when.setDate(when.getDate() + 1);
  return when.toISOString();
}
