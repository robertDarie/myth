import fs from "node:fs";
import path from "node:path";
import { HubStore } from "./store.ts";

function localDay(when = new Date()): string {
  const month = String(when.getMonth() + 1).padStart(2, "0");
  const day = String(when.getDate()).padStart(2, "0");
  return when.getFullYear() + "-" + month + "-" + day;
}

export function writeMorningReport(store: HubStore, when = new Date()): { markdown: string; html: string; directory: string } {
  const day = localDay(when);
  const directory = path.join(store.home, "Reports", day);
  fs.mkdirSync(directory, { recursive: true });
  const tasks = store.listTasks();
  const reviews = store.reviews();
  const audits = store.audits();
  const grouped = (state: string) => tasks.filter((task) => task.state === state);
  const lines = [
    "# Myth automation morning report " + day,
    "",
    "Generated " + when.toISOString() + ".",
    "",
    "## Queue",
    "",
    "- Completed: " + grouped("COMPLETED").length,
    "- Failed: " + grouped("FAILED").length,
    "- Blocked: " + grouped("BLOCKED").length,
    "- Waiting for owner: " + grouped("WAITING_FOR_OWNER").length,
    "- Remaining open: " + tasks.filter((task) => !["COMPLETED", "FAILED", "CANCELLED"].includes(task.state)).length,
    "",
    "## Tasks",
    "",
  ];
  for (const task of tasks) {
    lines.push("### " + task.title, "", "- ID: `" + task.id + "`", "- State: " + task.state, "- Agent: " + task.assignedAgent, "- Attempt: " + task.attempt + " of " + task.maxAttempts, "- Result: " + (task.resultSummary || "(none)"), "- Blocked: " + (task.blockedReason || "(none)"), "");
  }
  lines.push("## Reviews", "");
  if (!reviews.length) lines.push("No review has been recorded.", "");
  for (const review of reviews) {
    lines.push("- " + review.at + " " + review.taskId + " verdict " + review.verdict + ". Ingestion: " + review.ingestionReason + ". Owner: " + (review.ownerDecision || "pending") + ".", "", review.summary, "");
  }
  lines.push("## Audit", "");
  if (!audits.length) lines.push("No audit rows.", "");
  for (const row of audits) {
    lines.push("- " + String(row.at) + " task " + String(row.task_id) + " agent " + String(row.agent) + " verdict " + String(row.verdict) + " commit " + String(row.commit_sha || "(none)") + " publication " + String(row.publication_status));
  }
  lines.push("", "Overnight mode was not started by this report.", "");
  const markdown = lines.join("\n");
  const html = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Morning report " + day + "</title></head><body><pre>" + escapeHtml(markdown) + "</pre></body></html>\n";
  fs.writeFileSync(path.join(directory, "report.md"), markdown);
  fs.writeFileSync(path.join(directory, "report.html"), html);
  return { markdown, html, directory };
}

function escapeHtml(value: string): string {
  return value.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}
