const headers = { "Content-Type": "application/json", "X-Myth-Requested-With": "dashboard" };
let latestReview = null;

async function api(path, options = {}) {
  const response = await fetch(path, { ...options, headers: { ...headers, ...(options.headers || {}) } });
  const body = await response.json();
  if (!response.ok) throw new Error(body.error || response.statusText);
  return body;
}

function show(tab) {
  for (const section of document.querySelectorAll("main > section")) section.classList.toggle("hidden", section.id !== tab);
  for (const button of document.querySelectorAll("nav button")) button.setAttribute("aria-current", button.dataset.tab === tab ? "true" : "false");
  if (tab === "logs") loadLogs();
  if (tab === "visual") loadVisual();
}

document.querySelectorAll("nav button").forEach((button) => button.addEventListener("click", () => show(button.dataset.tab)));

function metric(label, value, cls) {
  return `<div class="card"><div>${label}</div><div class="metric ${cls || ""}">${value}</div></div>`;
}

async function refresh() {
  const overview = await api("/api/overview");
  const counts = overview.counts;
  const elapsed = overview.startedAt ? Math.round((Date.now() - Date.parse(overview.startedAt)) / 1000) + "s" : "not recorded";
  document.querySelector("#metrics").innerHTML = [
    metric("Mode", overview.control.mode),
    metric("Active agent", overview.active ? overview.active.agent : "none"),
    metric("Completed", counts.COMPLETED || 0, "ok"),
    metric("Failed or blocked", (counts.FAILED || 0) + (counts.BLOCKED || 0), "bad"),
    metric("Hub uptime", elapsed),
    metric("Cursor", overview.agents.cursor.state, overview.agents.cursor.state === "AVAILABLE" ? "ok" : "bad"),
    metric("Codex", overview.agents.codex.state, overview.agents.codex.state === "AVAILABLE" ? "ok" : "bad"),
    metric("Editor", overview.editor.version || "not measured"),
  ].join("");
  document.querySelector("#availability").innerHTML = `<div class="card">Cursor ${overview.agents.cursor.state}<br>Codex ${overview.agents.codex.state}<br>Usage: ${overview.usage.codex}</div>`;
  document.querySelector("#active").textContent = (overview.active
    ? `Running ${overview.active.role} with ${overview.active.agent} on ${overview.active.taskId}, pid ${overview.active.pid ?? "not recorded"}.`
    : "No agent process is running.") + (overview.lastError ? " Last error: " + overview.lastError : "");
  document.querySelector("#agent-cards").innerHTML = ["cursor", "codex"].map((name) => {
    const agent = overview.agents[name];
    return `<div class="card"><h2>${name}</h2><p class="${agent.state === "AVAILABLE" ? "ok" : "bad"}">${agent.state}</p><p>${agent.version || "version not reported"}</p><p>Auth: ${agent.auth}</p><p>${agent.reason || "No error."}</p><p>Command: ${agent.command || "(none)"}</p></div>`;
  }).join("") + `<div class="card"><h2>Usage</h2><p>Cursor: ${overview.usage.cursor}</p><p>Codex: ${overview.usage.codex}</p></div>`;
  const tasks = await api("/api/tasks");
  document.querySelector("#task-table").innerHTML = `<table><thead><tr><th>Title</th><th>State</th><th>Agent</th><th>Attempt</th><th></th></tr></thead><tbody>${
    tasks.tasks.map((task) => `<tr><td>${escapeHtml(task.title)}<br><span>${escapeHtml(task.blockedReason || task.resultSummary || "")}</span></td><td>${task.state}</td><td>${task.assignedAgent}</td><td>${task.attempt}/${task.maxAttempts}</td><td><button data-cancel="${task.id}">Cancel</button> <button data-retry="${task.id}">Retry</button></td></tr>`).join("")
  }</tbody></table>`;
}

function escapeHtml(value) {
  return String(value).replace(/[&<>]/g, (ch) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;" }[ch]));
}

document.querySelector("#task-form").addEventListener("submit", async (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  const data = new FormData(form);
  await api("/api/tasks", {
    method: "POST",
    body: JSON.stringify({
      title: data.get("title"),
      description: data.get("description"),
      priority: Number(data.get("priority") || 50),
      assignedAgent: data.get("assignedAgent"),
      publicationPermission: data.get("publicationPermission"),
      ownerApprovalRequired: data.get("ownerApprovalRequired") === "on",
      authorizedScope: data.get("authorizedScope"),
      acceptanceCriteria: data.get("acceptanceCriteria"),
      referenceImages: String(data.get("referenceImages") || "").split(/\r?\n/).map((line) => line.trim()).filter(Boolean),
    }),
  });
  form.reset();
  refresh();
});

document.querySelector("#task-table").addEventListener("click", async (event) => {
  const cancel = event.target.dataset.cancel;
  const retry = event.target.dataset.retry;
  if (cancel) await api("/api/tasks/" + encodeURIComponent(cancel) + "/cancel", { method: "POST", body: "{}" });
  if (retry) await api("/api/tasks/" + encodeURIComponent(retry) + "/retry", { method: "POST", body: "{}" });
  if (cancel || retry) refresh();
});

async function loadVisual() {
  const body = await api("/api/reviews");
  latestReview = body.reviews[0] || null;
  document.querySelector("#reference-image").src = "/media?root=repo&path=" + encodeURIComponent(body.reference);
  const current = latestReview && latestReview.imagesIngested[0];
  document.querySelector("#current-image").src = current ? "/media?root=repo&path=" + encodeURIComponent(current) : "";
  document.querySelector("#review-text").textContent = latestReview
    ? `${latestReview.verdict}. ${latestReview.summary} Ingestion: ${latestReview.ingestionReason} Owner: ${latestReview.ownerDecision || "pending"}.`
    : "No review has been recorded.";
}

document.querySelector("#slider").addEventListener("input", (event) => {
  document.querySelector("#compare").style.setProperty("--pos", event.target.value + "%");
});
document.querySelector("#approve").addEventListener("click", () => decide("approve"));
document.querySelector("#reject").addEventListener("click", () => decide("reject"));
async function decide(decision) {
  if (!latestReview) return;
  await api("/api/reviews/" + encodeURIComponent(latestReview.id) + "/decision", { method: "POST", body: JSON.stringify({ decision }) });
  loadVisual();
}

async function loadLogs() {
  const q = document.querySelector("#log-query").value;
  const body = await api("/api/logs?q=" + encodeURIComponent(q));
  document.querySelector("#log-view").textContent = body.logs.map((line) => `${line.at} ${line.level} ${line.taskId || ""} ${line.message}`).join("\n");
}
document.querySelector("#log-search").addEventListener("click", loadLogs);

document.querySelectorAll("[data-action]").forEach((button) => button.addEventListener("click", async () => {
  const body = await api("/api/control", { method: "POST", body: JSON.stringify({ action: button.dataset.action }) });
  document.querySelector("#control-note").textContent = "Mode is " + body.control.mode + ".";
  refresh();
}));
document.querySelector("#report").addEventListener("click", async () => {
  const body = await api("/api/report", { method: "POST", body: "{}" });
  document.querySelector("#control-note").textContent = "Report written to " + body.directory;
});
document.querySelector("#overnight").addEventListener("submit", async (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  const data = new FormData(form);
  const enabled = data.get("enabled") === "on";
  await api("/api/overnight", {
    method: "PUT",
    body: JSON.stringify({
      enabled,
      confirm: enabled ? "ENABLE_OVERNIGHT" : "",
      startTime: data.get("startTime"),
      stopTime: data.get("stopTime"),
      maxDurationMinutes: Number(data.get("maxDurationMinutes")),
      maxRetries: Number(data.get("maxRetries")),
      workingDirectories: String(data.get("workingDirectories") || "").split(/\r?\n/).map((line) => line.trim()).filter(Boolean),
      publication: data.get("publication"),
    }),
  });
  document.querySelector("#control-note").textContent = enabled ? "Overnight settings saved. The queue is still stopped until you start it." : "Overnight mode is off.";
});
document.querySelector("#start-overnight").addEventListener("click", async () => {
  try {
    await api("/api/control", { method: "POST", body: JSON.stringify({ action: "overnight" }) });
    document.querySelector("#control-note").textContent = "Overnight window started.";
  } catch (error) {
    document.querySelector("#control-note").textContent = error.message;
  }
});

refresh();
setInterval(refresh, 2000);
