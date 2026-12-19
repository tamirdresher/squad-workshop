# Module 1 — Basic: Build a Tiny Full-Stack App with Your Repo-Native AI Team

> A solo-dev workshop: build something with Squad, not just opinions.

← Back to [Workshop Index](../README.md)

---

## At a glance

**⏱️ ~90–120 min** · build a working .NET 10 + React reading-list app with the team.

*Budget extra on your first run — it can take up to ~2 hours, because agent generation plus the first cold .NET/npm build dominate the time.*

| Step | What you do |
|---|---|
| 0 | Create the repo and initialize Squad |
| 1 | Launch the GitHub Copilot CLI with the Squad agent |
| 2 | Cast a lean solo-dev team |
| 3 | Make the team explore before writing code |
| 5 | Record the SQLite decision, then create the issue and feature branch |
| 4 | Build the first vertical slice |
| 6 | Open a real PR, inspect tests/diff, and make a human review decision |

**Order: 0 → 1 → 2 → 3 → 5 → 4 → 6.** Step numbers are retained for existing deck references; Step 5 now happens before any app code is generated.

> New here? Keep the [cheat sheet](../docs/cheat-sheet.md) open in a second tab.

---

## Goal

In one sitting, build a small but real app — a **Personal Reading List** — with:

- A .NET 10 minimal API backend
- A tiny React frontend
- Tests
- At least one architectural decision recorded by the team

The point is not to make the next unicorn. The point is to see whether Squad's team model genuinely reduces context friction.

---

## Prerequisites

See [docs/prerequisites.md](../docs/prerequisites.md) for full install instructions and version-specific notes.

**Quick check — run this before continuing:**

```powershell
./scripts/Verify-Prerequisites.ps1
```

All lines should show `PASS`. Fix any that don't before proceeding.

| Tool | Minimum version |
|---|---|
| Node.js | 22.12.0 |
| .NET SDK | 10.0.0 |
| Git | any recent |
| GitHub CLI | 2.89.0 |
| GitHub Copilot CLI | current |
| Squad CLI | 2.0.0 |
| PowerShell 7 | 7.x |

---

## Step 0: Create the repo and initialize Squad

### 0a. Create a fresh project directory

```powershell
mkdir reading-list-squad-lab
cd reading-list-squad-lab
git init
```

### 0b. Create a minimal README and make the first commit

Before creating the remote repo, give git something to push:

```powershell
@"
# Reading List Squad Lab

A personal reading list app built as a Squad workshop exercise.

- .NET 10 minimal API backend
- React + TypeScript frontend
- SQLite storage that persists across backend restarts
"@ | Set-Content README.md

git add README.md
git commit -m "initial commit: project description"
```

### 0c. Create a GitHub repo and push

```powershell
gh repo create reading-list-squad-lab --public --source . --push
```

> This creates the GitHub repo, links it as `origin`, and pushes the initial commit in one command. `--push` uses your current branch name automatically — no need to specify `master` or `main`.
>
> If you'd rather not publish a workshop exercise, use `--private` instead of `--public`. No subsequent step depends on the repo being public.
>
> **No repo creation rights?** Use `--private` in your own namespace, ask the facilitator for a pre-created repo, or stay local and skip push steps until a remote is available.
>
> If the repo already exists on GitHub, link it manually and push:
> ```powershell
> git remote add origin https://github.com/<your-username>/reading-list-squad-lab.git
> git push -u origin HEAD
> ```

### 0d. Initialize Squad

```powershell
squad init
```

**Expected on Squad CLI 2.0.0:** a list of created files under `.squad/` and `.github/`, including bundled skills in **`.github/skills/`**, followed by:

```text
Squad initialized. Run copilot --agent squad and tell it what you're building.
```

- In an **interactive terminal**, init offers to add GitHub's **@copilot coding agent**. Choose **No / skip** for the core workshop; Module 4 Step 13 covers adding it deliberately, repository access and auto-assignment. This is separate from the local Copilot CLI you use throughout.
- In a **non-interactive/scripted run**, the observed line is `Non-interactive mode — skipping @copilot setup. Add later with: squad copilot enable`. It exits successfully without waiting for input; use Module 4's verified `squad copilot --auto-assign` command later.
- Four built-in agent folders are scaffolded immediately: **`fact-checker/`, `rai/`, `ralph/`, `scribe/`**. They are not evidence that the learner's Lead/Backend/Frontend/Tester cast is already configured. Step 2 creates that cast; Scribe is already a built-in.
- The Squad state/memory MCP bridge is configured in the project's **`.mcp.json`**, not by adding `squad_state` to your personal `~/.copilot/mcp-config.json`.

### 0e. Commit the Squad scaffolding

```powershell
git add -A
git commit -m "squad init: scaffold team workspace"
git push
```

### 0f. Verify everything is healthy

**Windows + npm installation:** verify the one-time [pre-class setup](../docs/prerequisites.md) was inherited by this host. In the 2.0.0 smoke test, putting npm's shim first on PATH otherwise made the project MCP bridge fail to resolve `squad.CMD`. Step 0f verifies the environment and lab health; it is not a per-terminal setup step.

```powershell
if ($IsWindows -and (
    [string]::IsNullOrWhiteSpace($env:SQUAD_CLI) -or
    -not (Test-Path -LiteralPath $env:SQUAD_CLI -PathType Leaf)
)) {
    throw "Complete the Windows/npm prerequisite setup, fully restart the host, then retry Step 0f."
}
squad doctor
```

If the Windows check fails because setup was missed or npm's installation path changed, run this prerequisite block:

```powershell
if ($IsWindows) {
    $cli = Join-Path (npm root -g).Trim() '@bradygaster\squad-cli\dist\cli-entry.js'
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) {
        throw "Install Squad CLI 2.0.0 first."
    }
    [Environment]::SetEnvironmentVariable('SQUAD_CLI', $cli, 'User')
    $env:SQUAD_CLI = $cli
}
```

Fully restart terminal/IDE/Copilot hosts before class; a new tab in an old host may inherit stale environment. After lab initialization, require `squad doctor` to report `0 failed` before launching Copilot. Repeat setup if npm's installation path changes; remove/update the variable when abandoning this installation. Never commit the absolute path. macOS/Linux do not need this Windows-shim workaround.

Rerun Step 0f's verification after restarting. See the [Windows npm bridge workaround](../docs/troubleshooting.md#windows-npm-bridge-cannot-resolve-the-cli) if the check still fails.

**Expected:** `squad doctor` reports **`0 failed`**. The clean local 2.0.0 smoke test reported `Summary: 13 passed, 0 failed, 0 warnings, 2 info`; exact counts may differ as checks evolve.

What to look for:

- `.squad/` exists and parses cleanly
- `.github/agents/squad.agent.md` is present
- Node.js `>= 22.5.0` is detected with `node:sqlite` available
- The summary reports **`0 failed`**

> If your output differs slightly but still ends with **`0 failed`**, continue. If it reports failures, fix those before opening the Copilot CLI.

> **Optional — install the workshop coach now.** From a separate terminal in the workshop repo root:
> ```powershell
> ./scripts/Install-WorkshopAgents.ps1
> ```
> Then in your lab terminal, `copilot --agent squad-coach` is available any time you get stuck.

---

## Step 1: Launch the GitHub Copilot CLI with the Squad agent

From inside the `reading-list-squad-lab` directory, start the Copilot CLI:

```powershell
copilot --agent squad
```

You should see Copilot start a session with a prompt ready for input.

> **Why the Copilot CLI and not the VS Code Chat panel?**
> The Squad README says it directly: *"The interactive shell (squad with no arguments) has been deprecated. For the best Squad experience, use the GitHub Copilot CLI instead."*
> The Copilot CLI gives you tool execution, agent routing, MCP access, and full Squad integration from the terminal.

### Enabling auto-approve (optional but recommended)

Squad makes many tool calls per session. To avoid approving each one:

```
/allow-all
```

This is the equivalent of the `--yolo` flag. You can also start with:

```powershell
copilot --agent squad -- --yolo
```

### Selecting the right model

By default, the Copilot CLI may start with a mid-tier model (e.g. `GPT-5.4 (medium)`). For a workshop that involves multi-agent coordination, code generation across .NET and React, architectural decisions, and code review — **use the strongest model available.**

> **Want different models per agent?** The `/model` choice here applies to the whole session. To run Ralph and the Scribe on a cheap model while the Lead reviews on a premium one, see [docs/budget-and-models.md](../docs/budget-and-models.md) (`squad config model --agent …`).

Check the current model and available options:

```
/model
```

**Recommended models (in order of preference for this workshop):**

| Model | Why |
|---|---|
| **Claude Sonnet 4** or **Claude Opus** | Excellent at multi-step coding, nuanced review, and architectural reasoning |
| **GPT-5.4 (large)** | Stronger reasoning than medium; good all-rounder |
| **o3** or **o4-mini** | Strong reasoning models for complex planning |
| GPT-5.4 (medium) | Acceptable default, but may produce shallower reviews and weaker coordination |

Select the model you want from the list shown by `/model`. The model affects every agent in the session — Lead review quality, Tester edge-case detection, and Scribe memory all benefit from a more capable model.

> **Tip:** If you're unsure what's available, just run `/model` and pick the largest/most capable option. You can always switch mid-session.

---

## Step 2: Start with a lean solo-dev team

At the Copilot CLI prompt (`❯`), type:

```
I'm a solo developer building a small full-stack app called "Reading List."
Use a lean team: Lead, Backend, Frontend, Tester, and Scribe.
Stack: .NET 10 minimal API, React with TypeScript, and simple SQLite storage.
Keep architecture boring and maintainable.
Set up the team now.
```

**What to watch for:**
- Squad should propose team members with descriptive role names: Lead, Backend, Frontend, Tester and Scribe. Squad 2.0.0 uses role names by default and uses a fictional universe only if you ask for one. Keep role names for this workshop, because later prompts address members by role.
- Each member gets a role (Lead, Backend, Frontend, Tester, Scribe)
- You will be asked to confirm — type **yes**

### PRD / spec prompt

Squad may ask whether you have a PRD or spec document:

```
Do you have a PRD or spec document? (file path, paste it, or skip)
❯ 1. Skip — I'll give tasks directly
  2. Yes, let me provide one
  3. Other (type your answer)
```

**Select `1. Skip — I'll give tasks directly`.** In this workshop, we feed the team structured task prompts step by step instead of a single upfront document. Step 3 is our "spec" — giving the team the stack, folder structure, and architecture plan as a direct prompt.

**After confirmation, verify:**

```powershell
# In a separate terminal (not the copilot session):
dir .squad/agents/
```

You should see directories for each team member (e.g. `ralph/`, `scribe/`, and your newly cast agents).

> **Tip — add yourself as a human member.** Open `.squad/team.md` and add yourself to the `## Members` table with role `👤 Human — Project Owner` and no charter path. This tells every agent that you are the decision-maker and that notifications/escalations should reach you:
>
> ```markdown
> | Your Name | 👤 Human — Project Owner | — | 👤 Human |
> ```
>
> Agents read `team.md` at the start of each session. With you listed, they will address uncertainty to you instead of blocking or guessing.

---

> **PM sidebar:** In this module you are the product owner. The agents can write the code; your job is to state the product goal, approve acceptance criteria, ask for product-language tradeoffs, and verify behavior. If the team dives into implementation details too quickly, ask the Lead to restate the plan in user-facing terms.

## Step 3: Make the team explore first

Back in the Copilot CLI session, type:

```
Before building anything, explore the repo, propose the folder structure,
capture one architecture decision in decisions.md, and explain the
implementation plan. Don't write any code yet — just plan.
```

**What to watch for:**
- The Lead should propose a folder structure (e.g. `backend/`, `frontend/`, `tests/`)
- An architecture decision should be captured
- The Scribe should log the planning session and merge decisions

### How decisions flow in Squad

Squad uses a staging workflow for decisions:

1. **An agent writes a decision** to `.squad/decisions/inbox/<agent>-<topic>.md`
2. **The Scribe picks it up**, merges it into `.squad/decisions.md`, and clears the inbox file
3. The inbox ends up empty — this is normal

So after this step, the inbox will be empty:

```powershell
# This will be empty — that's expected:
Get-ChildItem .squad/decisions/inbox/
```

The merged decision lives in `.squad/decisions.md`:

```powershell
# This is where decisions end up:
Get-Content .squad/decisions.md
```

You should see a structured decision entry with rationale and alternatives considered — not just chat fluff.

> **Note:** The Scribe may also place a copy at the repo root (`decisions.md`). The authoritative file is always `.squad/decisions.md`.

---

## Step 5: Record the SQLite decision before building

**Do this before Step 4.** SQLite is part of the agreed stack, not a late storage swap. Ask the Lead:

```text
Lead, keep SQLite as agreed. Before writing app code, choose the simplest
SQLite access approach for this workshop (for example EF Core or direct SQL).
Record the choice, rationale, rejected alternative and restart-persistence
test strategy in .squad/decisions.md. Do not switch to JSON or in-memory storage.
Ask me to approve the decision before implementation.
```

Verify the decision and approve it:

```powershell
Get-Content .squad/decisions.md
```

### Create the real issue and feature branch

From the lab repo in a separate terminal, **before implementation**:

```powershell
$issueUrl = gh issue create --title "Build the Reading List MVP" --body @"
## Acceptance criteria
- Add a book with title, author and an initial status of unread or read.
- List the saved books in the API and React UI.
- Store data in SQLite; books survive a backend restart.
- Tests cover create/list, the status value and persistence.
- Changing an existing book's status is stretch, not required for this MVP.
"@
if ($LASTEXITCODE -ne 0) { throw "Issue creation failed; fix access before continuing." }
$issueNumber = ($issueUrl.Trim() -split '/')[-1]
git switch -c "feat/$issueNumber-reading-list-mvp"
```

Keep this terminal open for Step 6, which reuses `$issueNumber`. Tell the Squad team the issue URL, active branch and approved acceptance criteria. **No GitHub access?** Work locally or pair with someone who has access; the real issue/PR milestone requires a remote and must not be reported as completed by a local-only pair.

---

## Step 4: Build the first vertical slice

Now give one bounded feature:

```
Build the first vertical slice:
- Backend: .NET 10 minimal API endpoint to add a book (POST /api/books)
- Backend: .NET 10 minimal API endpoint to list all books (GET /api/books)
- Data: persist books in SQLite using the approved Step 5 decision; they must survive a backend restart
- Frontend: React page that displays the book list
- Frontend: Simple form to add a book (title, author, status: unread/read)
- Tests: cover create/list, initial status and SQLite persistence across a fresh backend instance
Changing an existing book's status is stretch, not part of this slice.
Keep it minimal but production-clean. Use the folder structure from the plan.
```

**What to watch for:**
- Role separation: Backend agent writes API code, Frontend agent writes React code, Tester writes tests
- Your single prompt gets split across Backend / Frontend / Tester without you assigning tasks — that's the **routing layer** the README promised, in action
- The Lead should coordinate and review
- The Scribe should log what happened

**After it completes, verify the code was created:**

```powershell
# In a separate terminal:
Get-ChildItem -Recurse -Name -Include *.cs,*.tsx,*.ts,*.json | Where-Object { $_ -notmatch 'node_modules|\.squad' }
```

You should see backend `.cs` files, frontend `.tsx`/`.ts` files, and test files.

**Minimum acceptance check:** add a book with title, author and an initial unread/read status; confirm it appears in the list. Stop and restart the backend, refresh the UI, and confirm the book and its status remain. Run the tests and compare them with the issue's criteria. A browser refresh alone is not a persistence test. **Changing an existing book's status is stretch** and needs an explicit update operation plus tests.

**Try building and running:**

```powershell
# Backend
cd backend   # or wherever the API was placed
dotnet build
dotnet test

# Frontend
cd ../frontend  # or wherever the React app was placed
npm install
npm run build
```

> If paths differ from the above, check what the team actually created. Ask for the exact backend/frontend **run commands**, test project paths and observed results; the build commands above do not start either server. Run them, perform the restart-persistence check, then return to the repo root before Step 6.

### Stuck? Use the recovery checkpoint

If you still have no runnable app at the **11:35** checkpoint, use the [Reading List MVP recovery app](../checkpoints/reading-list-mvp/README.md) or pair with a working environment. Follow its source-only copy-in instructions: preserve your `.git/`, `.squad/`, `.github/`, issue link and team memory. Stop your own existing servers first. Its Vite frontend requires Node **22.12+**, as listed in the workshop prerequisites.

Run its build, **14-test** suite and backend/frontend, then prove add/list and persistence across a backend restart. Record the adopted direct-SQLite decision and state honestly that this is a recovered app. Continue with **Step 6's real PR and human review**, then Module 2 Step 7; adopting a checkpoint does not waive either milestone.

---

## Step 6: Open and review a real PR

Now trigger the review cycle:

```
Lead, review this feature branch against the linked MVP issue and the
approved SQLite decision. Inspect the actual diff and test results.
Be specific about what is good, what is missing and what must change.

Tester, verify create/list, initial unread/read status and SQLite data
surviving a fresh backend instance. Add missing acceptance tests.
Do not invent extra requirements such as unique book titles.

Scribe, capture any useful decisions or patterns from the review.
```

> **Skills** are small reusable markdown modules under `.github/skills/` on current releases (older repos may still use `.copilot/skills/`). `squad init` ships a starter set; Module 2 Step 9.5 inspects them in depth.

**What to watch for:**
- The Lead should give concrete review feedback (not just "looks good")
- The Tester should find and write tests for edge cases you didn't think of
- The Scribe should update skills in `.github/skills/` (or `.copilot/skills/` on older repos) or `.squad/identity/wisdom.md`

### Publish the branch and open the PR

Fix meaningful findings and rerun the affected tests first. In the **same lab terminal** as Step 5, from the repo root:

```powershell
git status --short
git diff --check
git diff
# Inspect for accidental files/secrets before staging.
git add -A
git commit -m "feat: implement reading list MVP (#$issueNumber)"
git push -u origin HEAD
$validation = Read-Host "Enter the exact build/test commands and observed PASS/FAIL results"
gh pr create --title "Reading List MVP" --body "Closes #$issueNumber`n`nValidation: $validation"
gh pr diff
gh pr checks
gh pr view --web
```

If the terminal was restarted, restore `$issueNumber` from the issue URL before running these commands. If a PR template exists in **your lab repo**, preserve its sections and include the issue link and validation evidence in that format instead of the minimal body above.

**Human review:** inspect the actual PR diff, tests/assertions, running behavior and restart-persistence evidence. `gh pr checks` may report no checks if CI is not configured; that is **not** a passing test result. Ask a peer to review, then the human owner decides **accept / request changes / defer**. Agents do not approve their own work on your behalf. **Merging is optional** and requires an explicit human decision.

**Verify:**

```powershell
# Check for new test files or updated tests
Get-ChildItem -Recurse -Name -Include *test*,*Test*,*spec* | Where-Object { $_ -notmatch 'node_modules' }

# Check for skills
if (Test-Path .github/skills) {
    Get-ChildItem -Recurse .github/skills/
} else {
    Get-ChildItem -Recurse .copilot/skills/
}

# Check wisdom
Get-Content .squad/identity/wisdom.md
```

This is where Squad is supposed to earn its keep. The solo-dev docs position the Lead as the safety net and the Tester as the discipline you would otherwise skip when tired, hungry, or overconfident. Usually all three.

---

## What to watch for

Success is not "the app compiles." A determined toaster can probably do that soon.

**Success looks like:**

- [ ] The Lead catches something useful during review
- [ ] The Tester adds test cases you would have skipped
- [ ] Decisions are actually preserved in `decisions.md` and referenced later
- [ ] The team structure reduces re-explaining context

**Failure looks like:**

- [ ] Too many agents for the task (overhead > value)
- [ ] Decorative memory (files exist but are never reused)
- [ ] Vague work splitting (agents duplicate effort or produce incoherent output)
- [ ] Endless agent theater with no measurable improvement over a single Copilot session

That is why this is a workshop and not a demo. Demos flatter tools. Workshops embarrass them. Which is healthy.

---

## You can stop here

If module 1 was useful, you have a working app, a working team, and a real issue-linked PR with a human review decision. Keep an unmerged PR open if you like; no merge is required to complete the workshop.

If you want to test whether the persistent memory actually compounds — i.e., whether the *second* feature goes faster than the first — continue to **[Module 2 — Intermediate](02-intermediate.md)**.

---

## Learn more

- [Squad official guide](https://github.github.com/squad/docs/guide) — comprehensive reference for all Squad concepts
- [Sample prompts](https://github.github.com/squad/docs/sample-prompts) — vetted prompt patterns to copy and adapt
- [Squad FAQ](https://github.github.com/squad/docs/guide/faq) — common questions and gotchas

---

← Back to [Workshop Index](../README.md) | Next: [Module 2 — Intermediate →](02-intermediate.md)
