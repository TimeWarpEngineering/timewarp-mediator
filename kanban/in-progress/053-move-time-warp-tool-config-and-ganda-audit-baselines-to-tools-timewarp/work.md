# Work: 053 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure: save `tools-timewarp-path-migration.sh` (blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`) outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the Allowed updates edits, one commit, then post-checks Q1 to Q9. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a stopping `paths-ignore` filter, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json`, and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions again before changing anything.

## Results

### Review disposition

Round 1 was clean (effort 1, general). No bugs, suggestions or nits were raised. There are zero open, fixed or wontfix findings. The four moves preserve blob IDs and modes, and the two path edits match revision 2. The recorded discovery, classification and baseline probes cover the migration. Q10 belongs to the host and Q11 follows the merge. See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

### Implementation

Moves this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/` under repo change spec `tools-timewarp-paths` revision 2. `ttp apply` moved four tracked files with bytes and mode unchanged: `.timewarp/dev.jsonc` to `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` to `.tools/timewarp/ganda/ganda.jsonc`, and `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` to `.tools/timewarp/ganda/audit/`. No key, value or baseline entry changed. The repository tracks no `source-comments` or `region-annotations` baseline, so those two rows stay `missing`. The commit also points two references at the canonical `dev.jsonc`: one in `agent.md` (prose) and one in a `tools/dev-cli/endpoints/workflow-command.cs` comment. These are allowed edits. The only workflow has no path filters, so no workflow changed. Git hooks, `.gitignore` (`/.timewarp/signals/`), `.editorconfig` and every other path are unchanged. No version bump and no release.

### How to validate

Smoke: `git ls-tree -r HEAD -- .timewarp .tools`, then `ganda config repo check-version` from the root and from `source/`.
Expect: only `.tools/timewarp/...` entries, with the same blobs as `.timewarp/...` at origin/HEAD. `Config file:` names `.tools/timewarp/ganda/ganda.jsonc`. `ganda repo audit` passes and reports 25 analyzer suppressions, none above the baseline. A pull request that changes only `assets/logo.png` still classifies as `Build path changed ... Full build` (the canonical `dev.jsonc` is read).

Gates (on migration commit bd71f5aa):

- `./bin/dev build`: exit 0, Build succeeded, 0 warnings, 0 errors
- Test files: none added or edited. The only code edit is a comment in the dev CLI's `workflow-command.cs`, and no test file covers it. CI runs the full suite.
- `ganda repo audit --fix`: exit 0, 46 passed, 0 failed, 0 warnings, no tracked file changed

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: legacy-only => move
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: legacy-only => move
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Checks:
- Recheck ran: 4 of the 6 legacy paths tracked at origin/HEAD f3d5714a (dev.jsonc, ganda.jsonc, suppression-baseline.json, line-cap-baseline.json); change needed
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:27 pins TimeWarp.Nuru.DevCli 4.0.0-beta.26; tools/dev-cli has no version pin of its own
- P3 ran: origin/HEAD tracks .timewarp/dev.jsonc 100644 9c983e5e, .timewarp/ganda.jsonc 100644 d40d1835, .timewarp/line-cap-baseline.json 100644 d195a19f, .timewarp/suppression-baseline.json 100644 cc50de12; nothing under .tools
- P4 ran: Config file .timewarp/ganda.jsonc from root and source/ (legacy-only state); strategy not set (git-tag), packages not set; no conflict warning
- P5 ran: from root and source/: assets/logo.png (buildPaths) pull_request decision: build; kanban-only pull_request decision: skip; kanban-only push decision: build; no conflict warning, no could not be read. dev.jsonc declares no nonBuildPaths
- P6 ran: ganda repo audit --verbose exit 0, 44 passed, 1 warning (vscode-window-icon, .vscode/settings.json missing); analyzer-suppressions 25, none above the baseline; source-file-line-cap pass; source-comments skip (off by config); region-annotations pass; dev-audit skipped (only non-build paths changed)
- P7 ran: ttp refs: agent.md:26 (prose, .timewarp/dev.jsonc); tools/dev-cli/endpoints/workflow-command.cs:11 (code comment, .timewarp/dev.jsonc); no .tools/ match
- P8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every legacy path (no-filter)
- P9 source review: agent.md:26 prose (replace); workflow-command.cs:11 comment (replace); .gitignore /.timewarp/signals/ is outside the mapping (no edit); no paths filter, no needs or stop line; ganda.jsonc declares no worktree.onCreate
- Q1 ran: ttp check: pass (4 canonical files keep mode 100644 and their blobs from origin/HEAD)
- Q2 ran: git diff -M origin/HEAD...HEAD: 4 renames at 100%; agent.md and workflow-command.cs one line each; kanban 053 files only otherwise
- Q3 ran: Config file .tools/timewarp/ganda/ganda.jsonc from root and source/; strategy and packages as in P4; no conflict warning
- Q4 ran: same decisions as P5 from root and source/ (logo build, kanban pull_request skip, kanban push build); no conflict warning
- Q5 ran: the claimed worktree is a linked worktree, and Q3 and Q4 ran there from root and source/. Q3 in a scratch git clone --no-local of the branch, from root and source/, gave Config file .tools/timewarp/ganda/ganda.jsonc. The clone was removed
- Q6 ran: ganda repo audit --verbose exit 0, 45 passed, 1 warning. analyzer-suppressions 25, source-file-line-cap pass, source-comments skip and region-annotations pass, as in P6. dev-audit now passed instead of skipped because the commit touches a .cs file. Suppression probe (CA1822 pragma in handler-type-name.cs): analyzer-suppressions FAIL, names .tools/timewarp/ganda/audit/suppression-baseline.json. Line-cap probe (redesign-review.md to 560 lines): source-file-line-cap FAIL, "560 lines, baseline 558" (the count read from the canonical baseline; the message names no baseline path). Both probes reverted; git status clean
- Q7 ran: base to apply-only commit: pull_request decision: build (Build path changed: .timewarp/dev.jsonc); push decision: build. Migration commit to a probe that changes only .tools/timewarp/dev-cli/dev.jsonc: pull_request decision: build (Build path changed: .tools/timewarp/dev-cli/dev.jsonc)
- Q8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every canonical path; legacy decisions equal P8
- Q9 n/a: ganda.jsonc declares no worktree.onCreate
- Q10 host: see the walk's audit and the pull request checks
- Q11 after merge: Flow 273
```

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4c5252e6-0093-4ffc-bf03-fa8d06b0e71d, max-turns 500, Done — 2026-12-21T09:06:53Z
- Round 1 general review, effort 1, Codex session 01a297da-f125-72a2-a847-e02053e7fc15, with read-only reference search by /root/references.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T09:08:43Z

## Review

- Round 1: Done
