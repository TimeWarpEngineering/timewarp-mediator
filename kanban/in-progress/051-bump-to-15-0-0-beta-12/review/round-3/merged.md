# Round 3 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/051-bump-to-15-0-0-beta-12/task.md:36
- Description: The original checklist requires `ganda repo audit` to pass. Round 1 found the box open and no audit result in `## Results`.
- Suggestion: Run `ganda repo audit` on this branch, record the result under `## Results`, and check the box only if it passes.
- Source: general
- Disposition notes: Stays fixed. The checklist item is still unchecked. `## Results`, the checklist parenthetical, and Done when say the walk's host audit step audits the pushed head and the implementer oracle does not run it. This round did not run the audit.

### M2 — Severity: suggestion — Status: fixed
- File: documentation/release-notes/15.0.0-beta.12.md:13
- Description: The Build paragraph listed the pin bumps since `v15.0.0-beta.11` and omitted Microsoft.NET.Test.Sdk and xunit.runner.visualstudio.
- Suggestion: Name those two test pins in the same sentence.
- Source: general
- Disposition notes: Stays fixed. The sentence in bump commit `f34cb9a0` names Microsoft.NET.Test.Sdk 18.13.0 and xunit.runner.visualstudio 4.0.2. `git diff v15.0.0-beta.11 f34cb9a0 -- Directory.Packages.props` shows those versions and no other moved pin that the sentence omits. The notes file at `HEAD` matches round 2 HEAD tree `63c7b457`.

### M3 — Severity: bug — Status: fixed
- File: documentation/release-notes/15.0.0-beta.12.md:13
- Description: Commit `8a9af388` changed the release notes after bump commit `576dbe9e`. The task says the version bump is the only product commit.
- Suggestion: Fold the release-notes edit into the bump commit and drop `8a9af388`. Leave the later kanban commits. Add one `glossary.md` row: product commit means a commit that changes a path outside `kanban/`.
- Source: general
- Disposition notes: Fixed. History rewrite replaced `576dbe9e` with `f34cb9a0`, which adds the notes (including the pin sentence) and the glossary row. `8a9af388` is not on the branch. `git diff --stat f34cb9a0 HEAD -- . ':(exclude)kanban'` is empty. `git log --name-status 3a2db65a..HEAD` shows one commit that touches a path outside `kanban/`. `glossary.md` line 11 defines product commit. No tag points at `f34cb9a0` or `HEAD`.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were viewed.
