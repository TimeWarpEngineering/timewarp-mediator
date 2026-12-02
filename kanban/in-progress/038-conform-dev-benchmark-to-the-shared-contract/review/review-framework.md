# Review framework

## Budget (by-diff)

- Lines changed: 1402
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Framework — task 038

**Date:** 2026-12-03
**Host task:** kanban/in-progress/038-conform-dev-benchmark-to-the-shared-contract/
**Diff scope:** branch `task/038-conform-dev-benchmark-to-the-shared-contract` vs `master` merge base (e910a96..54f946a)
**Plan / brief:** `## Goal (implementer restatement)` in task.md. Replace the local `dev benchmark` and `--gate` with the shared Nuru.DevCli `benchmark list` / `benchmark run --base`, and delete the stored baselines.
**Effort:** 3 (by-diff budget). Roster: general only.
**Reviewer roster:** general (review oracle, claude-opus-5-5)
**Session IDs:** review oracle round 1, session id not exposed to the oracle

## Ground rules

- Reviewers are read-only on product code. They write only under `review/round-N/`.
- Severity is bug, suggestion, or nit. Status starts as open.
- Do not invent issues to fill space. Zero issues is a valid outcome.
- Review the diff and the code around its call sites. Check falsifiable claims against the
  diff and the kitchen `## Results` and `### How to validate` record.
- Do not re-run a full build, a full test run, an audit, or the hooks.
- Exception: one targeted command may check one suspected bug. The finding names the command
  and the reason.
- A missing or thin recorded result is a finding, not a reason to run the gates.
- Prior rounds are immutable. New work goes in `round-(N+1)/`.
