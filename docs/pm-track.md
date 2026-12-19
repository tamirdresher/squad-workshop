# PM Track — Drive the Product, Let Agents Write Code

← Back to [Workshop Index](../README.md)

This track is for PMs, PGMs, docs leads, managers, and product-minded engineers who want to understand Squad without hand-writing the app.

## What you will do

- Define the product goal and acceptance criteria.
- Ask the Lead to explain tradeoffs in product language.
- Let Backend, Frontend, and Tester write the implementation.
- Review behavior in the running app.
- Inspect `.squad/decisions.md` to see whether the team captured useful context.

## Recommended path

| Path | Modules | Time | Outcome |
|---|---|---:|---|
| PM quick path | Module 0 + Module 1 | 2–2.5h | Build and review the MVP. |
| PM full path | Module 0 + Module 1 + Module 2 artifact review | ~3h | See whether memory compounds. |
| Advanced demo | Module 3 | facilitator-led | Observe Ralph autonomous mode without owning setup risk. |

## Copy/paste PM prompts

Use these inside `copilot --agent squad`.

```text
Act as my product team. Build the smallest useful Reading List MVP. Explain every technical tradeoff in product language before committing to it.
```

```text
Before coding, write acceptance criteria from the user's point of view and ask me to approve them.
```

```text
After coding, summarize what changed as user-facing behavior, not implementation details. Tell me how to verify it manually.
```

```text
Tester, create acceptance tests from the user's point of view. Lead, tell me which risks remain.
```

```text
Lead, explain the architecture decision in plain English: what did we choose, why, what did we reject, and what product risk does it create?
```

## How to review without reading code

1. Run the app using the commands the team gives you.
2. Add a book with a title, author and an initial status of unread or read.
3. Confirm that book and its status appear in the list.
4. Stop and restart the backend, then refresh the page and verify the book and status persist in SQLite. A page refresh alone is not enough.
5. Compare behavior to the acceptance criteria.
6. Read `.squad/decisions.md` and ask: would this help a future teammate understand why we built it this way?

**Minimum:** add, list, SQLite persistence across restart, and tests. **Stretch:** change an existing book's status after creation; agree the update operation and its tests before asking agents to build it.

Approve the SQLite decision in Module 1 **Step 5 before Step 4**. Step 5 also creates the issue and feature branch; Step 6 opens a real PR. Review the diff, tests and running behavior against that issue before making a human acceptance decision. A merge is optional.

If the team writes code but you feel lost, stop it and ask for a product-language recap before continuing.
