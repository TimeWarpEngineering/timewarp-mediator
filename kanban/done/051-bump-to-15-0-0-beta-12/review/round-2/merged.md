# Round 2 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/051-bump-to-15-0-0-beta-12/task.md:36
- Description: The original checklist requires `ganda repo audit` to pass. Round 1 found the box open and no audit result in `## Results`.
- Suggestion: Run `ganda repo audit` on this branch, record the result under `## Results`, and check the box only if it passes.
- Source: general
- Disposition notes: Stays fixed. The checklist item is still unchecked. `## Results`, the checklist parenthetical, and Done when say the walk's host audit step audits the pushed head and the implementer oracle does not run it. That matches this review's ground rule. This round did not run the audit.

### M2 — Severity: suggestion — Status: fixed
- File: documentation/release-notes/15.0.0-beta.12.md:13
- Description: The Build paragraph listed the pin bumps since `v15.0.0-beta.11` and omitted Microsoft.NET.Test.Sdk and xunit.runner.visualstudio.
- Suggestion: Name those two test pins in the same sentence.
- Source: general
- Disposition notes: Stays fixed. The sentence now names Microsoft.NET.Test.Sdk 18.13.0 and xunit.runner.visualstudio 4.0.2. `git diff v15.0.0-beta.11 576dbe9e -- Directory.Packages.props` shows those two versions and no other moved pin that the sentence omits. Where the sentence lives is M3.

### M3 — Severity: bug — Status: open
- File: documentation/release-notes/15.0.0-beta.12.md:13
- Description: Commit `8a9af388` changes the release notes after bump commit `576dbe9e`. The task says the version bump is the only product commit, that the branch gets no later product commit, and that the bump commit is the one the release attestation covers. `git diff --stat 576dbe9e HEAD -- . ':(exclude)kanban'` is this one file (1 insertion, 1 deletion). The trees differ (`576dbe9e^{tree}` `5e5013bc039fe292dce2ebcb2d345412b64cc799`, `HEAD^{tree}` `63c7b457123a7cf2f45bdd7026f154fcd24dba55`). `tw-release` says a hand commit on the bump branch after the bump commit leaves an unattested tip, and that tip becomes the merge tree and fails the release attestation gate. Commits `44aa98cf`, `71457ada`, and `e94567a3` stay under `kanban/`. The fix-pass note calls `8a9af388` a documentation commit. On this task a product commit is any commit that changes a path outside `kanban/`. Checked with `git diff --stat 576dbe9e HEAD -- . ':(exclude)kanban'` and `git diff v15.0.0-beta.11 576dbe9e -- Directory.Packages.props`.
- Suggestion: Fold the release-notes edit into `576dbe9e` and drop `8a9af388`, so the bump commit is still the only product commit when the host audit attests the branch. Leave the later kanban commits. Add one row to `glossary.md`: product commit means a commit that changes a path outside `kanban/`.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- One reviewer. M3 is the commit placement of the M2 text. M2 stays fixed for the wording.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were viewed.
