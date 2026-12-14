import fs from "node:fs";
import path from "node:path";
import type { ReviewPayload, Task } from "./types.ts";

const CATEGORIES = ["texture clarity", "terrain", "water", "roads", "vegetation", "lighting", "building integration", "shadows", "visual artifacts", "occlusion", "reference consistency", "gameplay readability"];

export function imageIngestionEvidence(jsonl: string, files: string[]): { ok: boolean; matched: string[]; reason: string } {
  if (!files.length) return { ok: true, matched: [], reason: "No image was requested." };
  const matched = files.filter((file) => jsonl.includes(path.basename(file)));
  if (matched.length === files.length) {
    return { ok: true, matched: matched.map((file) => path.basename(file)), reason: "Every attached image path appeared in the Codex JSONL stream." };
  }
  return {
    ok: false,
    matched: matched.map((file) => path.basename(file)),
    reason: "The Codex JSONL stream did not contain every attached image path, so image ingestion is not confirmed.",
  };
}

export function parseReview(text: string): ReviewPayload | null {
  const start = text.indexOf("{");
  const end = text.lastIndexOf("}");
  if (start < 0 || end <= start) return null;
  try {
    const value = JSON.parse(text.slice(start, end + 1)) as ReviewPayload;
    if (value.verdict !== "accept" && value.verdict !== "needs_fixes") return null;
    if (typeof value.summary !== "string" || !Array.isArray(value.defects)) return null;
    if (!Array.isArray(value.imagesIngested)) return null;
    if (value.acceptanceRecommendation !== "recommend" && value.acceptanceRecommendation !== "withhold") return null;
    return value;
  } catch {
    return null;
  }
}

export function reviewPrompt(task: Task, instructions: string, evidence: string): string {
  return [
    instructions,
    "",
    "You are the independent reviewer. Do not modify files. Do not add scope.",
    "Task: " + task.title,
    task.description,
    task.corrective ? "Corrective context:\n" + task.corrective : "",
    "Acceptance criteria:\n" + task.acceptanceCriteria,
    "Review requirements:\n" + task.reviewRequirements,
    "Evidence:\n" + evidence,
    "Categories to cover when images are attached: " + CATEGORIES.join(", ") + ".",
    "Return only JSON matching the output schema.",
    "Set imagesIngested to the file names you actually received. If you did not receive an image, use an empty array and withhold acceptance.",
    "A recommendation is not owner approval.",
  ].filter(Boolean).join("\n");
}

export function implementationPrompt(task: Task, instructions: string): string {
  return [
    instructions,
    "",
    "Authorized scope: " + (task.authorizedScope || "(none)"),
    "Stay inside that scope. Do not publish, force-push, deploy, or enable billing.",
    "Task: " + task.title,
    task.description,
    task.corrective ? "Apply this correction:\n" + task.corrective : "",
    "Acceptance criteria:\n" + task.acceptanceCriteria,
    "Attempt " + task.attempt + " of " + task.maxAttempts + ".",
  ].filter(Boolean).join("\n");
}

export function loadInstructions(automationRoot: string): string {
  const file = path.join(automationRoot, "config", "PROJECT_INSTRUCTIONS.md");
  return fs.existsSync(file) ? fs.readFileSync(file, "utf8") : "";
}
