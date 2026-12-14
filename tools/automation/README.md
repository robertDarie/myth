# Myth Automation Hub

Local orchestrator for Thrones of Myth. It is not part of the game server and it does not start overnight work by itself.

## Start

From the repository root, run `Start-Myth-Automation.cmd`.

Dashboard: [http://127.0.0.1:18770/](http://127.0.0.1:18770/)

The server binds to `127.0.0.1` only. State-changing requests must come from that host and send `X-Myth-Requested-With: dashboard`. Runtime state, logs, and reports stay in `work/AutomationHub/`, which is untracked.

## What is installed on this machine

Measured while building this hub:

| Piece | Result |
| --- | --- |
| Cursor editor | `cursor` 3.34.14 opens the editor. It is not a headless agent. |
| Cursor Agent CLI | Not installed. Adapter state: UNAVAILABLE. |
| Grok Build CLI (`grok`) | Not installed. |
| ChatGPT desktop | Windows app alias `chatgpt-desktop.exe` is present. Package `OpenAI.Codex` 26.1209.2770.0. |
| Codex CLI | `codex-cli 0.167.0-alpha.3.2` under `%LOCALAPPDATA%\OpenAI\Codex\bin`. `codex login status` reports `Logged in using ChatGPT`. |
| Codex exec | Supports non-interactive `exec`, `--json`, `--image`, `--output-schema`, and `read-only` sandbox. |
| Existing ChatGPT chats | No supported interface was found that posts into an arbitrary ChatGPT product conversation. `codex resume` continues Codex sessions only. ChatGPT Projects are not exposed to the CLI. |
| Shared project context | Codex reads `AGENTS.md`. The hub also prepends `tools/automation/config/PROJECT_INSTRUCTIONS.md` to assigned prompts. MCP config is shared by the desktop app and Codex through `~/.codex/config.toml`. |
| Node, Python, Git | Node v24.18.0, Python 3.11.9, Git 2.45.1. |
| GitHub CLI | `gh` is not logged in. Git itself can still publish when credentials are already configured. |
| Unity | 6000.3.0f1 is installed. The hub does not launch a player unless a task authorizes that command. |

The hub will not set `CURSOR_API_KEY` or run Codex when the login is an API key. Those paths can add usage-based billing.

## Owner steps still required

1. Install Cursor's headless CLI and sign in with the existing subscription if Cursor should implement tasks: `irm https://cursor.com/install?win32=true | iex`, then `cursor-agent login`.
2. Run `gh auth login` only if GitHub CLI features are needed.
3. Enable overnight mode in the dashboard with the confirmation control. Do not expect the queue to run unattended before that.
4. Artistic approval stays on the Visual review tab. A reviewer recommendation does not approve the valley.

## Checks

```
node --experimental-strip-types --test tools/automation/src/self-check.test.ts
```

That test does not call a model.

A live `codex exec` was started on a disposable file that contains `4` while the criterion required `5`. Codex returned a usage limit and named 7:34 AM as the retry time. The task is `WAITING_FOR_QUOTA`. No credits were purchased, and the model did not review the file. Evidence: `docs/qa/evidence/automation-hub/`.
