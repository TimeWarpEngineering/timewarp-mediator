# Bump to 15.0.0-beta.12

## Description

`15.0.0-beta.11` is already on nuget.org. `./bin/dev check-version` fails and tells us to bump. Master has moved since tag `v15.0.0-beta.11` (task 050, pull request 148). Stamp the next prerelease and write its notes. Steven asked for this bump and then the release.

Change `<Version>` in `source/Directory.Build.props` from `15.0.0-beta.11` to `15.0.0-beta.12`. Update the same version string where a consumer is told the current package version:

- `readme.md`
- `source/timewarp-mediator/readme.md`
- `source/timewarp-mediator-generators/readme.md`
- `source/timewarp-mediator-analyzers/readme.md`
- `skills/tw-mediator/SKILL.md`

Add `documentation/release-notes/15.0.0-beta.12.md`. Write it from `git log v15.0.0-beta.11..HEAD` and the diff, skipping kanban-only commits. The consumer-visible change is task 050: `///` documentation comments are gone from the shipped `TimeWarp.Mediator` assembly, and CS1591 is silenced on that project, so the package no longer carries that IntelliSense text. Public type and member names are unchanged. The dispatcher behavior is unchanged. Names that cannot end with their type stem keep their names through the internal `[TypeStemIdentifier]` attribute. Dev-tool pin bumps (Nuru, SourceGenerators, and the rest of task 050) are not product features.

Leave `source/timewarp-mediator-analyzers/AnalyzerReleases.Unshipped.md` unchanged.

The version bump is the only product commit. Make no later product commit on the branch. The bump commit is the one the release attestation covers.

This walk stops when the bump pull request has merged. It does not run `./bin/dev release`, create a tag, or push packages. After this merge, the master push CI must go green, and the release is `./bin/dev release` from a clean synced master.

## Goal (implementer restatement)

`15.0.0-beta.11` is published and master has moved (task 050), so stamp `15.0.0-beta.12`. Set `<Version>` in `source/Directory.Build.props` and every consumer-facing install line (root readme, the three package readmes, the `tw-mediator` skill) to `15.0.0-beta.12`. Write `documentation/release-notes/15.0.0-beta.12.md` from the product diff since `v15.0.0-beta.11`: `///` docs removed from `TimeWarp.Mediator`, CS1591 silenced there, public names and dispatch unchanged, `[TypeStemIdentifier]` keeps MediatR names; dev-tool pin bumps are build notes, not features. Leave `AnalyzerReleases.Unshipped.md` alone. One product commit only. No tag, no release, no package push.

Done when: the version reads `15.0.0-beta.12` in all six files, the notes match the diff, `./bin/dev check-version` passes, the build is green, and `ganda repo audit` passes on the pushed head (the walk's host audit step runs it; the implementer oracle may not).

## Checklist

- [x] `<Version>` in `source/Directory.Build.props` is `15.0.0-beta.12`
- [x] The five consumer-facing files above name `15.0.0-beta.12`
- [x] `documentation/release-notes/15.0.0-beta.12.md` exists and matches the diff since `v15.0.0-beta.11`
- [x] `AnalyzerReleases.Unshipped.md` is unchanged
- [x] `./bin/dev check-version` passes
- [ ] `ganda repo audit` passes (owned by the walk's host audit step on the pushed head; not run by the implementer)
- [x] No tag and no `./bin/dev release` in this walk

## Results

Bump `TimeWarp.Mediator` and `TimeWarp.Mediator.Generators` to `15.0.0-beta.12`, past the published `15.0.0-beta.11`. `<Version>` in `source/Directory.Build.props` and the install lines in `readme.md`, the three package readmes, and `skills/tw-mediator/SKILL.md` now name `15.0.0-beta.12`. `documentation/release-notes/15.0.0-beta.12.md` covers the only consumer-visible change since the tag (task 050). The `///` documentation comments are gone from `TimeWarp.Mediator`, so IntelliSense shows no summary text, and CS1591 is silenced on that project. Public names and dispatch are unchanged, and `[TypeStemIdentifier]` keeps the MediatR names `Unit.Value`, `MediatorBehaviorAttribute.Scope`, and `next`. `Unit`'s operator parameters were renamed, which does not affect source. Dev-tool pin bumps appear as build notes. `AnalyzerReleases.Unshipped.md` is unchanged. This change makes no tag, no release, and no package push.

Gates:

- `./bin/dev build`: passed
- Test files: none. The change edits no test file and no code. The version string and markdown have no covering test runfile, so CI runs the full suite.
- `./bin/dev check-version`: passed ("Source is 1 prerelease increment ahead of v15.0.0-beta.11 ... safe to release")
- `./bin/dev pack`: passed. Both `15.0.0-beta.12` nupkgs passed layout checks, and the package smoke printed `package-pong`.
- `./bin/dev deps check`: not run, because no package reference changed.
- `ganda repo audit`: not run in the implementer pass. The implement oracle forbids it; the walk's host audit step audits and attests the pushed head after this pass and sends any failure back. Its result is the walk's audit record, not this list.
- Fix pass round 1 (M2): `documentation/release-notes/15.0.0-beta.12.md` only (markdown). No build or test input changed. `./bin/dev build`: passed. No test file covers the notes.
- Fix pass round 2 (M3): history rewrite plus one `glossary.md` row (markdown). The release-notes edit from `8a9af388` and the glossary row are folded into the bump commit `chore(release): bump to 15.0.0-beta.12`, so it is again the only product commit on the branch (`git diff --stat <bump> HEAD -- . ':(exclude)kanban'` is empty). The branch was force-pushed with lease. No build or test input changed. `./bin/dev build`: passed. `./bin/dev check-version`: passed. No test file covers the notes or the glossary.

Review disposition: clean. Roster: general, effort 1, three rounds. Final counts: bug 0 open and 2 fixed, suggestion 0 open and 1 fixed, nit 0. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-3/merged.md`, `review/disposition.md`.

- Round 1, general, effort 1: M1 bug and M2 suggestion, both fixed in the fix pass. `review/round-1/merged.md`.
- Round 2, general, effort 1: M1 and M2 stay fixed. M3 bug was open because the pin sentence sat in commit `8a9af388`, after bump commit `576dbe9e`. `review/round-2/merged.md`.
- Fix pass for round 2: M3 fixed by folding the notes edit and the glossary row into bump commit `f34cb9a0` and dropping `8a9af388`.
- Round 3, general, effort 1: M1, M2, and M3 stay fixed. No new findings. `review/round-3/merged.md`. `review/disposition.md` records clean.

### How to validate

Smoke: `./bin/dev check-version`, then `./bin/dev pack`.
Expect: check-version reports the source `15.0.0-beta.12` as new. Pack writes `TimeWarp.Mediator.15.0.0-beta.12.nupkg` and `TimeWarp.Mediator.Generators.15.0.0-beta.12.nupkg`, verifies both layouts, and the smoke consumer prints `package-pong`. `grep -rn 15.0.0-beta.11 readme.md source skills` finds nothing.

## Session

- Created: 01a258e1-d627-7613-bcde-ad5c33b8dabe (2026-12-09), Steven asked to bump past the published 15.0.0-beta.11 and then release
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4071c73d-a790-4b86-917e-77e70dff1a62, max-turns 500, Done — 2026-12-09T05:04:32Z
- Review oracle round 1: general (grok), effort 1, 2026-12-09. Open findings M1 and M2 in `review/round-1/merged.md`. No disposition yet.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25930-7213-7c90-8abd-ee7c30da783e, max-turns 80, artifacts general.md, merged.md — 2026-12-09T05:11:46Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 6278be18-604a-47fb-a339-70d656682f45, max-turns 500, Done — 2026-12-09T05:12:35Z
- Review oracle round 2: general (grok, vendor xai, model grok-4.7), session 01a25937-c7bd-7fe2-a09b-9bc55c5dc32c, max-turns 80, 2026-12-09. Open finding M3 in `review/round-2/merged.md`. M1 and M2 stay fixed. No disposition.
- Implement oracle: implement-fix-3 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session cab6252e-e709-47cd-9f65-09c2d0fb9620, max-turns 500, Done — 2026-12-09T05:19:58Z
- Review oracle round 3: general (grok, vendor xai, model grok-4.7), session 01a2593e-8cad-79b1-ba4b-0c4a575c652e, max-turns 80, 2026-12-09. M1, M2, and M3 stay fixed. No new findings. Disposition clean.

## Learnings

- Misread (round 1, corrected in the fix pass): the first `## Goal (implementer restatement)` Done when dropped the original checklist item `ganda repo audit` passes. The fix pass put that item back and named the walk's host audit step as the owner. Round 2 re-read the restatement against the original task. The stamp, the five install lines, the notes, one product commit, and the no-tag / no-release stop still match. The branch then had a second product commit. That was finding M3, not a restatement mismatch. Round 3 re-read the restatement against the original task. They still match, and M3 is fixed.

## Review

- Round 1: Blocked — open M1, M2
- Fix pass for round 1: M1 fixed (audit ownership recorded under `## Results` and in the checklist and Done when; the audit itself is the host step's). M2 fixed (Build paragraph names Microsoft.NET.Test.Sdk 18.13.0 and xunit.runner.visualstudio 4.0.2). The notes fix is a documentation commit; `<Version>` and source stay as the bump commit set them.
- Round 2: Blocked — open M3
- Fix pass for round 2: M3 fixed. `8a9af388` (release-notes pin sentence) and a new `glossary.md` row (product commit = a commit that changes a path outside `kanban/`) are folded into the bump commit; later kanban commits are kept. The bump commit is the only product commit again. Branch force-pushed with lease.
- Round 3: Done
