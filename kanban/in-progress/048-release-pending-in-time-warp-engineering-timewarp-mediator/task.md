# Release pending in TimeWarpEngineering/timewarp-mediator

## Description

Release pending in TimeWarpEngineering/timewarp-mediator.
State: needs-release
source 15.0.0-beta.11 is ahead of feed 15.0.0-beta.10
Release 15.0.0-beta.11 as already chosen. Do not mint a newer version.
An empty product diff is expected. The version is already in the tree. This pull request may change only the task kitchen. The wave releases that version after merge.

Version: keep <Version> in source/Directory.Build.props at 15.0.0-beta.11. Do not bump it. When this task changes no other product file, an empty product diff is correct, and the wave releases this version after merge. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261206T211935Z-5dd746
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session a6a1938d-09b1-448e-8033-7450149b3912, max-turns 500, Done — 2026-12-06T21:22:55Z

## Goal (implementer restatement)

Get TimeWarp.Mediator and TimeWarp.Mediator.Generators 15.0.0-beta.11 ready for release. The version is already set in `source/Directory.Build.props` and is one prerelease step ahead of the feed (15.0.0-beta.10).

Acceptance criteria:

- `<Version>` stays `15.0.0-beta.11` (no bump, `-beta.N` form).
- `15.0.0-beta.11` is not yet published on nuget.org (`dev check-version` passes).
- Release notes for 15.0.0-beta.11 exist (`documentation/release-notes/15.0.0-beta.11.md`).
- The solution builds.
- This pull request changes only the task kitchen. The wave releases the version after merge.

## Results

No product change: `<Version>` is already `15.0.0-beta.11` in `source/Directory.Build.props`, its release notes are already in `documentation/release-notes/15.0.0-beta.11.md`, and `dev check-version` reports that the version is not yet on nuget.org (latest there is 15.0.0-beta.10). This pull request only records the release check in the task kitchen. The wave releases 15.0.0-beta.11 after merge.

Gates:

- `./bin/dev check-version`: passed ("Version in source is new — safe to release", TimeWarp.Mediator and TimeWarp.Mediator.Generators checked; latest on NuGet 15.0.0-beta.10).
- `./bin/dev build --quiet`: passed.
- Tests: none run. No test file or production code changed. CI runs the full suite on the pull request.

### Audit fix pass (package-pin-currency)

Bumped the dev-only pins TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.19 -> 4.0.0-beta.20 and TimeWarp.Terminal 2.0.0-beta.3 -> 2.0.0-beta.6 in `Directory.Packages.props`. The dev CLI rebuilds and installs on them with no source change.

TimeWarp.SourceGenerators stays at 1.0.0-beta.17. 1.0.0-beta.21 enables TWA0023 and TWA0053 by default and fails the build (about 140 sites in `source/timewarp-mediator` and `tools/dev-cli`). TWA0053 reports every `///` XML doc comment outside the Purpose, Design, and Open Questions regions, but `source/timewarp-mediator/timewarp-mediator.csproj` re-enables CS1591 (warnings as errors) so every public member of the shipped package must have an XML doc. Deleting the docs to satisfy TWA0053 fails CS1591, and an `.editorconfig` downgrade is not allowed in this pass. Blocked on TimeWarp.SourceGenerators exempting XML doc comments (at least on documented public API) from TWA0053.

Gates for this pass:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: passed on the new Nuru, Nuru.DevCli, and Terminal pins.
- `./bin/dev build --quiet`: passed.
- Tests: none run. No production code or test file changed. CI runs the full suite on the pull request.

### How to validate

Smoke: from this branch, run `grep '<Version>' source/Directory.Build.props` and `./bin/dev check-version`.

Expect: the version is `15.0.0-beta.11`, and check-version prints "Version in source is new — safe to release". After merge, `./bin/dev release` from a clean, synced master tags `v15.0.0-beta.11`.

## Parked

2026-12-07 at merge: No CI checks ran on PR #146 into master (waited 10m; saw no workflow run for head 804efd6); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.
