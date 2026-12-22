# Work — task 055

## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator (filter `TimeWarp*`).

- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only. Bump them.
- Do not change `<Version>` in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Review

- Round 1: Done

## Notes

- Bumped the three pins in `Directory.Packages.props` (commit f24bd621).
- New diagnostic id after the bump: TWA0023 only (the build before the bump had 0 warnings; after: 13 TWA0023 sites in `tests/`). SourceGenerators 1.0.0-beta.23 now reports TWA0023 on lambda parameters.
- `ganda repo fix TWA0023 --dry-run`: "no code fix in the project's analyzer packages", 0 files would change. Hand-fixed every in-repo site by renaming the lambda parameter to its type stem (`mediatorOptions`, `mediatRServiceConfiguration`, `manifestRequest`, `manifestNotification`, `methodInfo`, `fieldInfo`, `nuruTelemetryOptions`, `serviceCollection`, `zipArchiveEntry`, `xElement`). 13 sites in `tests/`, 8 in `tools/dev-cli/` (commit 5bae283b).
- **Blocker:** the dev CLI (`tools/dev-cli`, not in the slnx) imports the root `Directory.Build.props`, so TimeWarp.SourceGenerators runs on it with warnings as errors. With beta.23, TWA0023 also reports 26 sites inside the content sources that `TimeWarp.Nuru.DevCli 4.0.0-beta.26` (the latest on nuget.org) compiles into the dev CLI, e.g. `~/.nuget/packages/timewarp.nuru.devcli/4.0.0-beta.26/content/any/services/ci-run-promotion.cs(131,16)` `run` → `CiRunSummary`, and `dev-doctor-runner.cs`, `packable-project-service.cs`, `dev-audit-checks.cs`, `check-version-command.cs`, `release-command.guards.cs`, `benchmark-run-command.cs`, `dev-doctor-nuget-checks.cs`. This repo cannot edit those files. TWA0038 already skips package content via `NuGetPackageRoot`; TWA0023 does not. timewarp-nuru master still pins SourceGenerators 1.0.0-beta.22, so no fixed DevCli is on the way yet. Not worked around: removing TimeWarp.SourceGenerators from the dev CLI or downgrading TWA0023 in `.editorconfig` would be an analyzer suppression the task did not approve.
- Unblocks when either (a) TimeWarp.SourceGenerators ships a TWA0023 that skips NuGet package content (as TWA0038 does), or (b) TimeWarp.Nuru.DevCli ships a version whose content sources are clean under TWA0023 beta.23 and this task bumps it.
- `ganda repo audit --fix` also applied `released-version` (bumped `<Version>` 15.0.0-beta.13 → 15.0.0-beta.14 and started `documentation/release-notes/15.0.0-beta.14.md`). task.md says "Do not change <Version> in source/Directory.Build.props", so that change was reverted and not committed. The resumed walk's audit will raise it again; a person decides between the task line and the audit check.

## Notes (resumed walk, 2026-12-22)

- The first walk's blocker is cleared: TimeWarp.Nuru.DevCli 4.0.0-beta.28 content sources are clean under TWA0023 (SourceGenerators 1.0.0-beta.23). `self-install` now exits 0 with no TWA0023 diagnostics. No suppression was added.
- TimeWarp.Nuru 4.0.0-beta.28 requires TimeWarp.Amuru >= 3.0.0-beta.17 and TimeWarp.Terminal >= 2.0.0-beta.10, so those pins moved with it.
- Merged `origin/master`. Its only conflict was an older copy of this task's `task.md`; the branch copy (with the resume note) was kept unchanged.
- The `released-version` audit fix is kept this time, as the resume note says.

## Spec corrections

Each follows the `## Resume note` in `task.md` and keeps the goal (refresh the outdated TimeWarp pins, no release).

- Original: "TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9". Change: 2.0.0-beta.10, the floor of TimeWarp.Nuru 4.0.0-beta.28.
- Original: the Outdated list names three packages. Change: also TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (DevCli named by the resume note; Nuru moves with it), and TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (the Nuru floor). All are dev CLI pins.
- Original: "Do not change <Version> in source/Directory.Build.props". Change: `<Version>` is 15.0.0-beta.14, written by `ganda repo audit --fix`. The resume note says to keep every audit fix, "including released-version bumps". No release is cut.
- Original: "Edit Directory.Packages.props in this repo only." Change: also the TWA0023 lambda parameter renames in `tests/` and `tools/dev-cli/`, the audit's `<Version>` bump with its release note, and the Nuru version named in `agent.md`.

## Results

The dev-only TimeWarp pins are refreshed: Build.Tasks 2.0.1-beta.4, SourceGenerators 1.0.0-beta.23, Nuru and Nuru.DevCli 4.0.0-beta.28, Amuru and Amuru.Tools 3.0.0-beta.17, and Terminal 2.0.0-beta.10. SourceGenerators beta.23 reports TWA0023 on lambda parameters, so 21 sites in `tests/` and `tools/dev-cli/` are renamed for their type. `ganda repo audit --fix` moved `<Version>` to 15.0.0-beta.14 and started its release note. The product packages' code is unchanged and this task cuts no release.

### How to validate

- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect: exit 0, no TWA0023.
- Smoke: `./bin/dev build`. Expect: 0 warnings, 0 errors.
- Smoke: `./bin/dev verify-samples`, then `./bin/dev pack`. Expect: "Samples verified successfully!", then `package-pong` and "Pack completed successfully!".
- Smoke: `./bin/dev check-version`. Expect: 15.0.0-beta.14 is new, one prerelease ahead of 15.0.0-beta.13.

### Gates

- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass.
- `./bin/dev build`: pass, 0 warnings, 0 errors (run again after the `<Version>` bump, same result).
- `./bin/dev verify-samples` and `./bin/dev pack` (they cover the edited dev CLI endpoints): pass. Each ran in its own local clone of commit 8f5570b6, so they could run at the same time as the build. The clones' local-path `origin` made SourceLink warn; the build in this worktree has no such warning.
- `./bin/dev check-version`: pass.
- Edited test files, not run here; CI runs them. They are xunit or benchmark projects with no `#if !JARIBU_MULTI` guard, and `./bin/dev test` has no `files` parameter. The edits are lambda parameter renames and the build compiles them:
  - `tests/timewarp-mediator-generators-compilation-tests/manifest-document.cs`
  - `tests/timewarp-mediator-generators-tests/handler-binding-tests.cs`
  - `tests/timewarp-mediator-generators-tests/scoped-pipeline-tests.cs`
  - `tests/timewarp-mediator-generators-tests/unit-value-task-tests.cs`
  - `tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs`
  - `tests/timewarp-mediator-benchmarks-martinothamar-scoped/martin-scoped-ping.cs`
- `ganda repo audit --fix`: pass, 46 passed, 0 failed, 0 warnings. The first run made the `<Version>` fix; the run on the final tree changed nothing.

### Review

Round 1, effort 1, general. Disposition **clean**. Zero bugs, suggestions or nits. Zero open, fixed or wontfix findings. The resume note and spec corrections account for the dependency floors and audit version bump. The recorded build covers the lambda renames, with test execution deferred to CI.

Host records in `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Session

- Round 1 general reviewer, Codex, session 01a29c39-1cee-7840-b642-8aba5c427b92, effort 1, uncapped. Package reference search by references (gpt-6-luna).

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9bac4314-97a3-4f58-88ff-c8d0a5b78211, max-turns 500, Blocked — 2026-12-21T18:17:27Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 303e8de6-3fab-464c-a865-c90b68f226f9, max-turns 500, Done — 2026-12-22T05:28:09Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-22T05:29:18Z

## Blocked

2026-12-21: TimeWarp.SourceGenerators 1.0.0-beta.23's TWA0023 reports 26 lambda-parameter sites in the content sources of TimeWarp.Nuru.DevCli 4.0.0-beta.26 (the latest), so tools/dev-cli no longer compiles. Unblocks when SourceGenerators ships a TWA0023 that skips NuGet package files (as TWA0038 does), or when Nuru.DevCli ships sources clean under beta.23 and this task bumps it. Also needs a person's decision: the audit's released-version check bumps <Version>, which task.md forbids.

Resolved 2026-12-22: TimeWarp.Nuru.DevCli 4.0.0-beta.28 is pinned, and the resume note in `task.md` settles the `<Version>` question (keep the audit bump).
