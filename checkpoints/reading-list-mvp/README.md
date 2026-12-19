# Reading List — Module 1 recovery checkpoint

A deliberately small .NET 10 + React/TypeScript app for pairs without a runnable
app by **11:35**. Add a book with its initial `unread` or `read` status and list
all books. SQLite keeps the list after refreshing or restarting the backend.

**Not included:** changing an existing book's status, filtering, authentication,
edit/delete, or deployment. Filtering is the learner's Module 2 Step 7 feature.
When reviewing this checkpoint, choose the status **in the add form**; there is
no mark-read/unread action. This intentionally does not implement that stretch
behavior explicitly labeled stretch in Module 1 and the PM track.

## Prerequisites

- .NET SDK 10 (validated with 10.0.405).
- Node.js 22.12 or newer (validated with 22.24.0), npm, and Git.
- Two terminals, one for each server.

Package versions are pinned; npm and NuGet lockfiles are included. `nuget.config`
and `frontend/.npmrc` use Microsoft's package-feed proxies. These must be
reachable on your network. Do not copy credentials into either file.
If the proxy is unavailable on a personal device, ask the facilitator about
switching the feed URLs to the public registries; do not disable TLS validation.

## Run — Windows PowerShell

From the folder containing `ReadingList.slnx`:

```powershell
dotnet restore ReadingList.slnx --locked-mode
dotnet build ReadingList.slnx --no-restore
dotnet test ReadingList.slnx --no-build
dotnet run --project backend --no-launch-profile -- --urls http://127.0.0.1:5080
```

In a second terminal, from the same folder:

```powershell
Set-Location frontend
npm ci
npm run build
npm run dev
```

Open **http://127.0.0.1:5173**. Keep both terminals running. Stop each with Ctrl+C.
Port 5080 is the API; port 5173 is Vite, which proxies `/api` to the backend.
If a port is already in use, stop your own old server or ask the facilitator;
do not terminate another pair's process.

## Run — macOS / Linux

From the folder containing `ReadingList.slnx`:

```bash
dotnet restore ReadingList.slnx --locked-mode
dotnet build ReadingList.slnx --no-restore
dotnet test ReadingList.slnx --no-build
dotnet run --project backend --no-launch-profile -- --urls http://127.0.0.1:5080
```

In a second terminal, from that same folder:

```bash
cd frontend
npm ci
npm run build
npm run dev
```

Open **http://127.0.0.1:5173**. Stop each server with Ctrl+C.
`npm run build` type-checks and bundles the frontend; there is no separate npm
test suite. `npm run preview` can preview the build while the API is running;
it uses the same proxy, but is not a production hosting setup.

## API and persistence

- `GET /api/books` → `200` and a JSON array, initially `[]`.
- `POST /api/books` with `{"title":"Dune","author":"Frank Herbert","status":"unread"}`
  → `201` and `{id,title,author,status}`; `id` is a server-generated UUID.
- Missing, empty or whitespace-only title/author, and missing or invalid status
  → `400` validation problem details. Status is exactly `unread` or `read`.
- Title/author are trimmed; duplicate books are allowed. GET preserves insertion
  order. SQL values are parameterized.

**Storage choice:** direct `Microsoft.Data.Sqlite`, not EF Core. One table and
two operations do not need an ORM or migrations in this recovery app. The schema
is created at startup; each operation opens and disposes its own connection.
This keeps the decision easy for learners to inspect and extend.

Default database: `backend/data/reading-list.db` (relative to the backend content
root, not your shell's directory). The app creates its parent directory.
Keep the same database path across restarts. To start fresh, stop the API before
deleting that file. Database files and build/install outputs are gitignored.

Override the path in PowerShell before starting the API:

```powershell
$env:Database__Path = Join-Path (Get-Location) "data\my-reading-list.db"
dotnet run --project backend --no-launch-profile -- --urls http://127.0.0.1:5080
# After stopping the server:
Remove-Item Env:Database__Path
```

Or in bash:

```bash
Database__Path="$PWD/data/my-reading-list.db" dotnet run --project backend --no-launch-profile -- --urls http://127.0.0.1:5080
```

Manual API smoke check (PowerShell):

```powershell
$book = @{ title = "Dune"; author = "Frank Herbert"; status = "unread" } | ConvertTo-Json
Invoke-RestMethod http://127.0.0.1:5080/api/books -Method Post -ContentType application/json -Body $book
Invoke-RestMethod http://127.0.0.1:5080/api/books
```

Or bash:

```bash
curl -f -H 'Content-Type: application/json' -d '{"title":"Dune","author":"Frank Herbert","status":"unread"}' http://127.0.0.1:5080/api/books
curl -f http://127.0.0.1:5080/api/books
```

Stop and restart **only the backend**, then repeat GET: the same book ID should
still appear. Refresh the browser to verify the UI reloads persisted books.
The xUnit WebApplicationFactory tests cover empty list, both valid statuses,
required-field/invalid-status 400s without saving, and a new app instance using
the same file. Each test owns and cleans up its own database.

## Use this checkpoint

1. Stop your pair's existing generation and app servers. Save any open work.
2. Locate this `reading-list-mvp` folder in the facilitator's workshop checkout.
   Copy **its contents**, not the workshop repository, into your own lab repo.
   Do not copy or replace `.squad/`, `.github/`, `.git/`, team files or histories.
   This checkpoint intentionally contains none of those directories.
3. Use a branch and preserve a snapshot of your stalled implementation first.
   Review files before committing; never stage secrets or database files.

Windows PowerShell (replace both paths):

```powershell
$checkpoint = "C:\path\to\workshop\checkpoints\reading-list-mvp"
$lab = "C:\path\to\reading-list-squad-lab"
Set-Location $lab
git switch -c checkpoint/module-1-recovery
git status --short
# Stage only your existing safe source files, if any, then commit that snapshot.
# Example: git add backend frontend
# Example: git commit -m "wip: save work before recovery checkpoint"

# Explicit allowlist includes the hidden config files and preserves .squad/.
# These names overwrite matching checkpoint files. If your partial app used
# different project names inside these folders, move those source folders aside
# (outside this lab repo) before copying so stale projects cannot conflict.
$items = @("backend", "tests", "frontend", "ReadingList.slnx", "nuget.config", "README.md")
$checkpoint = (Resolve-Path $checkpoint).Path
foreach ($item in $items) {
    Get-ChildItem (Join-Path $checkpoint $item) -Recurse -Force -File |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules|dist|data)\\|\.db($|-)' } |
        ForEach-Object {
            $target = Join-Path $lab $_.FullName.Substring($checkpoint.Length + 1)
            New-Item -ItemType Directory -Force -Path (Split-Path $target -Parent) | Out-Null
            Copy-Item -LiteralPath $_.FullName -Destination $target -Force
        }
}
# Merge, rather than replace, your existing ignore rules.
Get-Content (Join-Path $checkpoint ".gitignore") | Add-Content (Join-Path $lab ".gitignore")
git add backend tests frontend ReadingList.slnx nuget.config README.md .gitignore
git diff --cached --stat
git commit -m "feat: recover Module 1 with Reading List checkpoint"
```

macOS / Linux (replace both paths):

```bash
checkpoint="/path/to/workshop/checkpoints/reading-list-mvp"
lab="/path/to/reading-list-squad-lab"
cd "$lab"
git switch -c checkpoint/module-1-recovery
git status --short
# Stage only safe existing source and commit a snapshot, if needed.
# Move differently named partial source folders outside the lab first.
# Exclude outputs even if the facilitator rehearsed the checkpoint in place.
tar -C "$checkpoint" --exclude='bin' --exclude='obj' --exclude='node_modules' \
  --exclude='dist' --exclude='data' --exclude='*.db*' \
  -cf - backend tests frontend ReadingList.slnx nuget.config README.md | tar -xf -
cat "$checkpoint/.gitignore" >> .gitignore
git add backend tests frontend ReadingList.slnx nuget.config README.md .gitignore
git diff --cached --stat
git commit -m "feat: recover Module 1 with Reading List checkpoint"
```

4. Run the build, tests and both servers using the commands above. Add one book,
   restart the backend, then refresh and confirm the same book remains.
   Your existing `.squad/team.md` and issue link must still be present.
5. Finish **Module 1 Step 6** on this recovery branch: review the adopted code,
   record the direct-SQLite decision, push and open a PR linked to the existing
   MVP issue (restore `$issueNumber` from its URL if needed). The human owner
   decides whether to accept it; merging is optional. Do not claim the pair
   generated code it adopted.
6. Continue **Module 2 Step 7** in your existing Squad session. Give this prompt:

   ```text
   We recovered with the Module 1 Reading List checkpoint. Explore backend/,
   tests/, frontend/, and README.md. Preserve our existing .squad team and memory.
   Record the checkpoint's direct-SQLite storage decision in .squad/decisions.md.
   Title/author validation already exists; preserve it and its tests.
   Now implement Module 2 Step 7: add unread/read filtering in API and UI,
   an All / Unread / Read toggle, and focused regression tests.
   Do not implement changing an existing book's status unless I ask.
   ```

Checkpoint adoption does not replace the workshop's planning, decision capture
or independent review exercises. Ask your Lead/Tester to review the code and
record what was adopted before proceeding.

## Validation evidence (19 December 2026)

Validated on Windows with .NET SDK 10.0.405, Node 22.24.0 and npm 11.8.0:

| Command / check | Observed result |
|---|---|
| `dotnet build ReadingList.slnx` | PASS — 0 warnings, 0 errors |
| `dotnet test ReadingList.slnx --no-build` | PASS — 14 passed, 0 failed, 0 skipped |
| `dotnet restore ReadingList.slnx --locked-mode` | PASS — both projects restored |
| `npm ci` (in `frontend`) | PASS — 21 packages added |
| `npm run build` (in `frontend`) | PASS — TypeScript checked; Vite 7.3.8 transformed 28 modules |
| curl POST, then GET `/api/books` | PASS — created book returned and listed |
| Stop backend; start a new backend process; curl GET | PASS — same UUID and values persisted |
| Vite root and proxied GET `/api/books` | PASS — HTTP 200 and same persisted book |
| curl POST with status `reading` | PASS — HTTP 400 |

The original restart smoke used an explicit `Database:Path` under the checkpoint's
`data/` directory and confirmed the same UUID in a replacement backend process.
All owned processes were stopped by exact PID, and smoke databases/logs and
build/install outputs were removed after validation.

Initial dependency checks exposed a SQLite warning and an npm advisory; the
delivered versions were upgraded and rebuilt. The final .NET build had no
warnings. A separate `npm audit --json` attempt was rate-limited by the feed
(HTTP 429); no clean npm security-audit claim is made. No browser-driven UI
test or macOS/Linux execution was performed; frontend validation was compilation
plus live HTTP/proxy checks. Independent review remains the facilitator's task.
