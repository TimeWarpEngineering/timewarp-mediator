# Review framework — task 049

**Date:** 2026-12-07
**Host task:** kanban/in-progress/049-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/
**Diff scope:** branch `task/049-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (merge-base `ff4ea6f`). Product change is the `TimeWarp.SourceGenerators` pin in `Directory.Packages.props` and the three `severity = none` lines in `.editorconfig`. Kitchen edits are `task.md` (move from to-do plus implementer Results).
**Plan / brief:** Pin `TimeWarp.SourceGenerators` at 1.0.0-beta.21 (or newer if nuget.org has a later version), switch TWA0023, TWA0053, and TWA0054 off in `.editorconfig` with one line each naming task 050, and do not fix those findings here.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok `987cbea4-cef4-4c69-b20e-7db68d49b9cc` (2026-12-07). Implementer session `de23e031-a854-4dc6-9020-8fe2edc05284` (claude).

## Budget (by-diff)

- Lines changed: 162
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
