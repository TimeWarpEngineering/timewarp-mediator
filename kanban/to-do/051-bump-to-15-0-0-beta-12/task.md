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

## Checklist

- [ ] `<Version>` in `source/Directory.Build.props` is `15.0.0-beta.12`
- [ ] The five consumer-facing files above name `15.0.0-beta.12`
- [ ] `documentation/release-notes/15.0.0-beta.12.md` exists and matches the diff since `v15.0.0-beta.11`
- [ ] `AnalyzerReleases.Unshipped.md` is unchanged
- [ ] `./bin/dev check-version` passes
- [ ] `ganda repo audit` passes
- [ ] No tag and no `./bin/dev release` in this walk

## Session

- Created: 01a258e1-d627-7613-bcde-ad5c33b8dabe (2026-12-09), Steven asked to bump past the published 15.0.0-beta.11 and then release
