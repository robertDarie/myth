import fs from "node:fs";
import path from "node:path";
import { hubHome } from "./paths.ts";

export interface HeldLock {
  pid: number;
  taskId: string;
  agent: string;
  cwd: string;
  at: string;
}

function lockPath(home: string): string {
  return path.join(home, "project.lock");
}

function alive(pid: number): boolean {
  try {
    process.kill(pid, 0);
    return true;
  } catch {
    return false;
  }
}

export function readLock(home = hubHome()): HeldLock | null {
  const file = lockPath(home);
  if (!fs.existsSync(file)) return null;
  try {
    const held = JSON.parse(fs.readFileSync(file, "utf8")) as HeldLock;
    if (!held.pid || !alive(held.pid)) {
      fs.rmSync(file, { force: true });
      return null;
    }
    return held;
  } catch {
    return null;
  }
}

export function acquireLock(held: HeldLock, home = hubHome()): boolean {
  const current = readLock(home);
  if (current && current.cwd === held.cwd && current.pid !== held.pid) return false;
  if (current && current.taskId !== held.taskId) return false;
  fs.mkdirSync(home, { recursive: true });
  fs.writeFileSync(lockPath(home), JSON.stringify(held, null, 2));
  return true;
}

export function releaseLock(taskId: string, home = hubHome()): void {
  const current = readLock(home);
  if (!current || current.taskId === taskId) fs.rmSync(lockPath(home), { force: true });
}
