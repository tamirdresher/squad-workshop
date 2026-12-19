# Facilitator Guide — Squad Workshop

← Back to [Workshop Index](../README.md)

Use this when running the workshop for a mixed PM/engineering audience.

Open the [companion slide deck](../presentations/squad-workshop.html) in a browser. It follows Orientation and Modules 1–4; the module documents remain the step-by-step instructions.

## Pre-session checklist

- GitHub Copilot CLI installed: `copilot --version`.
- GitHub CLI authenticated: `gh auth login -s project`; verify with `gh auth status`.
- Node.js **22.12+** (including the checkpoint's Vite requirement), .NET SDK 10+, Squad CLI **2.0.0** (`npm install -g @bradygaster/squad-cli@2.0.0`). Newer 2.0.x should also work; 2.0.0 was smoke-tested on 2026-12-19 with Copilot CLI 1.0.129-5.
- Confirm `squad --version` actually resolves to 2.0.0; use `Get-Command squad -All` / `where.exe squad` if an old WinGet/native install shadows npm.
- On Windows/npm 2.0.0, complete the prerequisites' **one-time pre-class user-level `SQUAD_CLI` setup**, which also sets the current process. Fully restart terminal/IDE/Copilot hosts; a new tab in an old host may inherit stale environment. Module 1 **0f** verifies the inherited path and requires doctor **`0 failed`** before Copilot. Repeat setup if npm's installation path changes; remove/update the variable when abandoning this installation. Never commit the absolute path. macOS/Linux do not need this Windows-shim workaround.
- One known-good facilitator machine with every tool installed.
- Backup `reading-list-squad-lab` repo or branch for demo continuity.
- Repo creation plan: personal/private, org-created, or facilitator-created.
- Pairing plan for PMs who do not want to drive terminal commands alone.
- Send the refreshed `tamirdresher-squad-course-refresh` branch explicitly until the refresh is merged; do not send an unqualified default-branch clone.
- Rehearse the included [Reading List MVP recovery app](../checkpoints/reading-list-mvp/README.md) at `checkpoints/reading-list-mvp/`. Its source-only handoff preserves the learner's team/memory; it is a recovery fallback, not the starting lab. Verify the package-feed access and run/test commands on the teaching network before class.

## AI NEXT 3-hour run-of-show (10:00-13:00)

**20 December 2026.** Tools/access must be checked before arrival. One substantial app lab, a shortened memory iteration, then a prepared advanced tour: the full standalone module budgets do not fit in three hours. About **125 minutes (69%)** are hands-on; advanced topics are demonstrations/concepts, not promised completed labs. References below are module/step numbers, not slide numbers.

| Time | Mode | Module / step and outcome |
|---|---|---|
| 10:00–10:07 | Explain | Module 0: roles, charter, routing, memory and human acceptance; state the reduced scope. |
| 10:07–10:12 | Demo | Module 1 **0d–0f**: 2.0.0 init, skip @copilot, distinguish the four built-ins from the learner cast, show `doctor`. |
| 10:12–10:27 | Hands-on | Module 0 **0.1–0.4**, Module 1 **0–2**: intended identity, accessible lab repo, init and approved team. Blocked after five minutes: pair. |
| 10:27–10:40 | Hands-on | Module 1 **3 → 5**: approve the tiny spec and SQLite access decision; create the real issue and feature branch before implementation. |
| 10:40–11:15 | Hands-on | Module 1 **4**: build only add/list, initial status, SQLite persistence and tests. Ask for actual run/build/test commands; no optional MCP setup. |
| **11:15–11:25** | **Break** | **Ten-minute break.** Stop or explicitly account for active agent work; do not start an unattended watch/loop. |
| 11:25–11:48 | Hands-on | Module 1 **4 completion + 6**: run the app, prove persistence across backend restart, run tests and fix a meaningful review finding. **Runnable app by 11:35** or move to the verified recovery checkpoint/pairing fallback. |
| 11:48–12:03 | Hands-on | Module 1 **6**: inspect diff/tests, commit on feature branch, push and open an issue-linked PR. Peer review and human decision. **PR by 12:03**; merge optional. Module 2 **8** reuses these mechanics. |
| 12:03–12:20 | Hands-on | Reduced Module 2 **7**: read/unread filtering in API + UI + regression test; ask which prior decision was reused. Validation expansion is stretch. |
| 12:20–12:27 | Hands-on | Module 2 **9**, brief **9.6**: find one useful decision, history fact and routing rule. Explain local/two-layer state and the project MCP memory bridge; do not migrate learners' backends. |
| **12:27–12:35** | **Prepared demo** | **Advanced tour starts at 12:27.** Module 3 **10a–10f, 11a–11e**: prepared triage/bounded-execution evidence, watch versus loop, `configured: true`, scope/timeouts and **Ctrl+C** stop. No class-wide recurring jobs. |
| 12:35–12:43 | Prepared demo | Module 4 **13–14**: prepared cloud PR; local preset save/list; manifest + registry/discover; issue delegation only to an authorized preconfigured peer. Explain sub-squads, worktrees, upstream versus peer, ACA/AKS deployment patterns. |
| 12:43–12:49 | Concept/demo | Aspire/MAF integration: use a prepared permitted dashboard or clearly labeled historical trace. This is not a new Module 3 installation exercise. |
| 12:49–12:52 | Concept/demo | Agent testing: show structural checks plus one session-behavior/acceptance failure. Do not install an evaluation framework live. |
| 12:52–13:00 | Debrief | Each pair names one useful decision/review finding and one remaining risk. Set follow-up work; finish at 13:00. |

### Hard checkpoints and recovery

- **11:35:** runnable add/list app. Use the included [recovery checkpoint](../checkpoints/reading-list-mvp/README.md) or pair with a working environment. Preserve the existing team and issue, run the checkpoint's 14 tests and restart-persistence check, then finish Module 1 Step 6's PR/review before Module 2. State honestly whether a pair generated or recovered the app.
- **12:03:** actual issue-linked PR and observed test results. Preserve this milestone rather than adding CRUD/stretch scope.
- **12:27:** stop extending the lab and start the advanced tour. A configured server, historical trace or prepared PR is not evidence that the class ran that integration live.

### Cut list — in order

1. Keep Module 0 **0.5** MCP installs, Module 2 external marketplace setup/**9.6** migration, remote preset publishing, Teams/email bridges, new sub-squad machines and ACA/AKS deployment out of the timed core.
2. Ten minutes late: replace Module 2 **7** implementation with a prepared before/after feature-and-test comparison; preserve **9** artifact inspection. Explain the reduced hands-on time.
3. Twenty minutes late: compress the advanced demonstrations using prepared results; retain watch versus loop, cloud versus local, preset versus peer, Aspire concept and an agent-testing example. Do not wait for a fresh cloud agent.
4. **Do not cut:** the break, actual running/test evidence, useful memory inspection, real issue/branch/PR linkage or final human acceptance. Recover/pair instead of sacrificing review.

### Stretch list — only after the core

- Finish Module 2 **7** validation cases and tests; try **9.5b–c** to see whether a bundled skill changes review behavior.
- Add an explicit change-status operation and persistence tests **after updating the acceptance criteria**.
- Module 4 **14a**: save/list/show a local preset; a second repo is optional.
- Module 3 **10a–10c**: inspect an authorized triage-only round and stop it. No unsupervised `--execute`.
- Write one narrow `configured: true` loop instruction and explain its stop/cost/review boundaries without leaving it running.

## Facilitation rules

- Do not spend the workshop debugging Docker unless Module 3 is explicitly on the agenda.
- If an install fails, let the participant observe and drive prompts on a working facilitator machine.
- Keep Module 3 execution modes as demos unless branch protection and review expectations are clear.
- Use the 2.0.0 local paths: `squad preset ...`, manifest + registry/discover, and `git worktree add -b ...`. `squad delegate` needs an issue-accepting contract and authorized target; `squad subsquads` is the plural command for configured multi-machine squads, distinct from independent peers and local worktrees.
- If you demo `--monitor-teams` / `--monitor-email`, preconfigure a Teams/email MCP bridge ahead of time or skip that slice entirely.
- Make PMs approve acceptance criteria before agents write code.
- Follow Module 1 **3 → 5 → 4 → 6**: SQLite decision and issue/branch before implementation, real PR and human decision afterward. Minimum is add/list + initial status + restart persistence + tests; changing an existing status is stretch.
- Stop both watch and loop with **Ctrl+C in their running terminal**, then confirm exit. Do not substitute a watcher sentinel for stopping a loop.
- Pause after every major agent response and ask: "What would you review if this were a real team?"

## Accessibility glossary

| Term | Plain-English explanation |
|---|---|
| Repo | The project folder and its GitHub copy. |
| Commit | A saved checkpoint. |
| PR | A proposed change ready for review. |
| API | The backend contract the UI calls. |
| Test | A repeatable check that behavior still works. |
| Decision | A recorded tradeoff and rationale. |
| Agent | An AI team member with a role. |

## Failure handling

- `copilot` missing: install GitHub Copilot CLI (`npm install -g @github/copilot`) and restart the terminal.
- GitHub auth wrong account: run `gh auth status`, then `gh auth login -s project`.
- Repo creation denied: switch to personal/private or facilitator-created repo.
- Agents drift into implementation jargon: ask the Lead for a product-language recap.
