# Automation hub validation

Local only. The queue was stopped after the check. Overnight mode was not enabled. No gameplay files were changed by an agent.

## What ran

`node --experimental-strip-types --test tools/automation/src/self-check.test.ts` passed 8 tests. Those tests do not call a model. They cover secret redaction, review JSON parsing, image-path evidence, queue order, the overnight window, publication refusal, restart recovery, the project lock, a localhost dashboard request, pause, cancel, and a Cursor task that stays `WAITING_FOR_OWNER` because the Agent CLI is not installed.

A disposable Codex review was then started against `work/AutomationHub/sandbox-review/answer.txt`, which contains `4`. The acceptance criterion was the digit `5`. Codex CLI `0.167.0-alpha.3.2` started a thread and returned:

`You've hit your usage limit. ... try again at 7:34 AM.`

The hub stored the task as `WAITING_FOR_QUOTA` and did not buy credits or switch to an API key. The model did not review the file, so the deliberate defect was not detected. The retry clock recorded from that message is 7:34 local time. Cursor was not invoked.

## Screenshots

- `automation-overview.png`
- `automation-tasks.png`
- `automation-agents.png`
- `automation-visual.png`
- `automation-logs.png`
- `automation-controls.png`

The valley painting on the visual tab is the approved reference. No gameplay capture is attached, and no review row exists.
