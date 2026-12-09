# Review framework — task 050

**Date:** 2026-12-09
**Host task:** kanban/in-progress/050-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix-the-repo-under-time-warp-source-generators-1-0-0-beta-21/
**Diff scope:** branch `task/050-remove-the-twa0023-twa0053-twa0054-opt-out` vs `master` (3 commits: claim move, the product fix, kitchen land). Product diff is the ten pins, the three `.editorconfig` opt-out removals, the TWA0053 prefix allow-list, the CS1591 re-enable removal, TWA0023 renames, and the internal `TypeStemIdentifier` opt-out.
**Plan / brief:** `task.md` Description and `## Goal (implementer restatement)`. Remove the TWA0023, TWA0053, and TWA0054 opt-out under TimeWarp.SourceGenerators 1.0.0-beta.22, fix what those rules and that package report, land the ten pins, and record the CS1591 choice.
**Effort:** round 1 was 3 (general); this node is round 2, effort 2 (general only)
**Reviewer roster:** general
**Session IDs:** round 1 review grok `01a258f0-1316-75d0-84a7-cca4dc078d8e` (2026-12-09). Round 2 review grok `01a258fe-df0d-7402-8e6a-a71722a107b1` (2026-12-09). Implementer sessions are on `task.md`.

## Round 2 scope

Re-review the fix delta since round 1, commit `fd50e33`, not the whole branch. That commit moves file-level usings into each project's `global-usings.cs` and fixes the BenchmarkAot-only TWA0023 and TWA0053 hits in `aot-benchmark-runner.cs`. Round 1 files stay frozen.

## Budget (by-diff)

- Lines changed: 249
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
