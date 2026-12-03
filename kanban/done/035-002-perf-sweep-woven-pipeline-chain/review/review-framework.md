# Review framework

## Budget (by-diff)

- Lines changed: 776
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

# Review framework — task 035-002

**Date:** 2026-12-03
**Host task:** kanban/in-progress/035-002-perf-sweep-woven-pipeline-chain/
**Diff scope:** branch `task/035-002-perf-sweep-woven-pipeline-chain` vs `master` (`git diff master...HEAD`, head `d00c3be`): `mediator-emitter.cs`, `mediator-emitter.publish.cs`, `chain-lifetime-tests.cs`, `generated-mediator-tests.cs`, kitchen `task.md`
**Plan / brief:** task.md `## Goal (implementer restatement)`: chain steps stop paying `GetRequiredService` on every Send without changing construction point or observed instances
**Effort:** 2 (by-diff budget), roster axis general
**Reviewer roster:** general (review oracle, single pass)
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), session id not exposed to the oracle

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
