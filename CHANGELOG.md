# Changelog

All notable changes to this Squad Workshop will be documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

---

## [Unreleased]

### Validated against Squad CLI 2.0.0 on 2026-12-19

- Addressed review findings: loop instructions are read once at startup and rounds are serial (`--max-concurrent` is watch-only); restart after editing `loop.md`. The bounded checkpoint-compatible example runs API tests/frontend compilation, reuses matching failure issues, and never opens implementation PRs.
- Documented the mandatory receiving-repository `squad:cross-squad` label and authorized one-time provisioning; empty `contact.labels` means no additional contact labels.
- Made Windows/npm `SQUAD_CLI` a one-time pre-class user-level setup plus current-process assignment. Fully restart terminal/IDE/Copilot hosts (new tabs can inherit stale environment); Step 0f verifies the inherited path and doctor `0 failed`. Update/remove the variable when the installation changes; never commit its absolute value. macOS/Linux do not need the Windows-shim workaround.
- Pinned workshop installation to `@bradygaster/squad-cli@2.0.0`, raised the verifier minimum, and documented PATH shadowing by older native/WinGet installations. Newer 2.0.x should also work; they were not smoke-tested.
- Corrected init output, @copilot offer/scripted skip, built-in Fact Checker/RAI/Ralph/Scribe, `.github/skills/` and the project MCP configuration.
- Documented and executed the Windows/npm 2.0.0 `SQUAD_CLI` bridge workaround: with npm first on PATH, doctor initially failed to resolve `squad.CMD`; the explicit JavaScript entry restored `13 passed, 0 failed`.
- Replaced the failing external-skill exercise with inspection of the bundled testing skill.
- Corrected loop shutdown to Ctrl+C across module, coach, troubleshooting and quick-reference guidance.
- Added a verified local peer manifest/registry exercise, explicit PR-only versus issue-accepting delegation contracts, and `git worktree add -b` for new branches.
- Aligned MVP acceptance to add/list, initial status, SQLite restart persistence and tests; moved the storage decision before generation while retaining step numbers. Changing an existing status is stretch.
- Added a real issue → feature branch → PR → diff/tests → human review lifecycle and the AI NEXT 10:00–13:00 run-of-show with break, hard checkpoints, recovery handoff and cuts/stretch work.
- Validation covers local CLI commands and scripts, not a paid generated-app run or remote issue/PR creation.
- Integrated the source-only Reading List MVP recovery checkpoint (.NET 10 + SQLite, 14 API tests, React/TypeScript), with copy-in guidance preserving the learner's Squad state, explicit generated-output ignores and a documented 11:35 recovery path.
- Raised the workshop Node minimum to 22.12.0 to cover the checkpoint's Vite requirement, beyond Squad's own lower `node:sqlite` minimum; added focused prerequisite-gate regression tests and checkpoint link checking.
- Corrected Module 1 Step 2 and the Module 3 routing examples: Squad 2.0.0 names members by role by default, so the examples use role labels; themed universes are opt-in.

### Added

- Companion browser slide deck at `presentations/squad-workshop.html`, following Orientation and Modules 1–4.
- Advanced module section for verified v0.11 presets, `squad discover` / `squad delegate`, and honest "sub-squad" patterns using peer squads or git worktrees.
- Verified `squad watch` monitoring patterns for `--monitor-teams`, `--monitor-email`, `--two-pass`, and board-aware execution.
- Preset install example for shared GitHub preset repos, plus full peer-squad registry add/list/remove/discover/delegate flow.
- Context hygiene and economy-mode notes for closing/troubleshooting and budget guidance.

### Changed

- Set the Squad CLI minimum to 1.1.0 across prerequisites, learner guidance, and the prerequisite verifier.
- Updated the existing module-based workshop in place, retaining its MIT license and upstream attribution.
- Pointed workshop links to `tamirdresher/squad-workshop` and current Squad source/docs to `github/squad` and `github.github.com/squad`; historical issue references retain their original URLs.
- Updated skills references to the current `.github/skills/` location, with fallback notes for older `.copilot/skills/` repos.
- Removed unverified `squad watch` guidance and replaced it with commands/behaviors confirmed in v0.11 public help and docs.

### Attribution

- Adapted from `joslat/squad-workshop` by Jose Luis Latorre Millas and contributors, licensed under MIT.

---

## [1.0.0] — 2026-05-08 (upstream base)

### Added

- Module 1 — Basic: build a .NET 10 + React reading-list app with Squad end-to-end.
- Module 2 — Intermediate: second-wave feature, memory compounding test, artifact inspection.
- Module 3 — Advanced: Ralph autonomous triage/loop mode (`squad watch` / `squad loop`) plus Teams/email bridges.
- Prerequisites, troubleshooting, coach agent, reusable prompts, issue templates, link-check workflow, and PowerShell script verification workflow.
