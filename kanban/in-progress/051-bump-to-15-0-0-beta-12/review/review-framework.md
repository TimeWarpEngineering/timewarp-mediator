# Review framework — task 051

**Date:** 2026-12-09
**Host task:** kanban/in-progress/051-bump-to-15-0-0-beta-12/
**Diff scope:** branch `task/051-bump-to-15-0-0-beta-12` vs `master` (merge-base `3a2db65a`). Product commit `576dbe9e`. 9 files, 129 lines. Kanban move commits `c628545c` and `44aa98cf` are not product.
**Plan / brief:** `task.md` `## Goal (implementer restatement)` and the original description. Stamp `15.0.0-beta.12` in `source/Directory.Build.props` and the five consumer install lines, and write `documentation/release-notes/15.0.0-beta.12.md` from the diff since `v15.0.0-beta.11`. One product commit. No tag and no release.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** implementer-claude `4071c73d-a790-4b86-917e-77e70dff1a62`. Review round 1: grok, general. Review round 2: grok, general, session `01a25937-c7bd-7fe2-a09b-9bc55c5dc32c`. Review round 3: grok, general, session `01a2593e-8cad-79b1-ba4b-0c4a575c652e`.

## Budget (by-diff)

- Lines changed: 82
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

## Round 2 scope

**Date:** 2026-12-09
**Diff scope:** fix delta `576dbe9e..HEAD`. Product commit `8a9af388` (`documentation/release-notes/15.0.0-beta.12.md`). Kitchen commits `44aa98cf`, `71457ada`, and `e94567a3`. Prior round files were not rewritten.
**Effort:** 1 (general only). The by-diff budget above stands (104 lines, turn cap 80).

## Round 3 scope

**Date:** 2026-12-09
**Diff scope:** fix delta since round 2. History rewrite replaced bump commit `576dbe9e` with `f34cb9a0`. Product paths that differ from round 2 HEAD tree `63c7b457`: `glossary.md` only. `git diff --stat f34cb9a0 HEAD -- . ':(exclude)kanban'` is empty. The round 1 scope line above still names the pre-rewrite hash. Prior round files were not rewritten.
**Effort:** 1 (general only). The by-diff budget above stands (82 lines, turn cap 80).
