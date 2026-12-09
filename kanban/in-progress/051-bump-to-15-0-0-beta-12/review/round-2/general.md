# Round 2 — general
**Date:** 2026-12-09
**Scope reviewed:** fix delta `576dbe9e..HEAD` (product commit `8a9af388`, kitchen commits `44aa98cf`, `71457ada`, `e94567a3`). Prior round files were not rewritten.

## Summary

The fix pass put Microsoft.NET.Test.Sdk 18.13.0 and xunit.runner.visualstudio 4.0.2 into the Build paragraph. Those versions match `git diff v15.0.0-beta.11 576dbe9e -- Directory.Packages.props`, and every other pin that moved in that diff is already named. M2's text is right. M1 stays fixed: `## Results` records that `ganda repo audit` belongs to the walk's host audit step, and the checklist box is still open. The same pass added commit `8a9af388`, which edits `documentation/release-notes/15.0.0-beta.12.md` after bump commit `576dbe9e`. The task says that bump is the only product commit and the commit the release attestation covers. No tag points at `576dbe9e`, `8a9af388`, or `HEAD`. This review did not run build, test, or audit.

## Issues

### Issue 1 — Severity: bug
- File: documentation/release-notes/15.0.0-beta.12.md:13
- Description: Commit `8a9af388` changes the release notes after bump commit `576dbe9e`. The task says the version bump is the only product commit, that the branch gets no later product commit, and that the bump commit is the one the release attestation covers. `git diff --stat 576dbe9e HEAD -- . ':(exclude)kanban'` is this one file (1 insertion, 1 deletion). The trees differ (`576dbe9e^{tree}` `5e5013bc039fe292dce2ebcb2d345412b64cc799`, `HEAD^{tree}` `63c7b457123a7cf2f45bdd7026f154fcd24dba55`). `tw-release` says a hand commit on the bump branch after the bump commit leaves an unattested tip, and that tip becomes the merge tree and fails the release attestation gate. Commits `44aa98cf`, `71457ada`, and `e94567a3` stay under `kanban/`. The added sentence matches the props diff. Checked with `git diff v15.0.0-beta.11 576dbe9e -- Directory.Packages.props` because the notes claim a closed pin list. The fix-pass note calls `8a9af388` a documentation commit and keeps "product commit" for the version stamp. On this task a product commit is any commit that changes a path outside `kanban/`.
- Suggestion: Fold the release-notes edit into `576dbe9e` and drop `8a9af388`, so the bump commit is still the only product commit when the host audit attests the branch. Leave the later kanban commits. Add one row to `glossary.md`: product commit means a commit that changes a path outside `kanban/`.
- Status: open
