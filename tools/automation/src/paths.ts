import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));

export const repoRoot = path.resolve(here, "..", "..", "..");
export const automationRoot = path.resolve(here, "..");

export function hubHome(): string {
  const override = process.env.MYTH_AUTOMATION_HOME;
  const dir = override ? path.resolve(override) : path.join(repoRoot, "work", "AutomationHub");
  fs.mkdirSync(dir, { recursive: true });
  fs.mkdirSync(path.join(dir, "logs"), { recursive: true });
  fs.mkdirSync(path.join(dir, "Reports"), { recursive: true });
  return dir;
}

export function insideRoot(root: string, candidate: string): string | null {
  const base = path.resolve(root);
  const resolved = path.resolve(base, candidate);
  if (resolved !== base && !resolved.startsWith(base + path.sep)) return null;
  return resolved;
}
