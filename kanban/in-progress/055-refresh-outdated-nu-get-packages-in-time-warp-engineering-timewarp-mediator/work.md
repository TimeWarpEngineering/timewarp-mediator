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

## Notes

- Bumped the three pins in `Directory.Packages.props` (commit f24bd621).
- New diagnostic id after the bump: TWA0023 only (the build before the bump had 0 warnings; after: 13 TWA0023 sites in `tests/`). SourceGenerators 1.0.0-beta.23 now reports TWA0023 on lambda parameters.
- `ganda repo fix TWA0023 --dry-run`: "no code fix in the project's analyzer packages", 0 files would change. Hand-fixed every in-repo site by renaming the lambda parameter to its type stem (`mediatorOptions`, `mediatRServiceConfiguration`, `manifestRequest`, `manifestNotification`, `methodInfo`, `fieldInfo`, `nuruTelemetryOptions`, `serviceCollection`, `zipArchiveEntry`, `xElement`). 13 sites in `tests/`, 8 in `tools/dev-cli/` (commit 5bae283b).
- **Blocker:** the dev CLI (`tools/dev-cli`, not in the slnx) imports the root `Directory.Build.props`, so TimeWarp.SourceGenerators runs on it with warnings as errors. With beta.23, TWA0023 also reports 26 sites inside the content sources that `TimeWarp.Nuru.DevCli 4.0.0-beta.26` (the latest on nuget.org) compiles into the dev CLI, e.g. `~/.nuget/packages/timewarp.nuru.devcli/4.0.0-beta.26/content/any/services/ci-run-promotion.cs(131,16)` `run` → `CiRunSummary`, and `dev-doctor-runner.cs`, `packable-project-service.cs`, `dev-audit-checks.cs`, `check-version-command.cs`, `release-command.guards.cs`, `benchmark-run-command.cs`, `dev-doctor-nuget-checks.cs`. This repo cannot edit those files. TWA0038 already skips package content via `NuGetPackageRoot`; TWA0023 does not. timewarp-nuru master still pins SourceGenerators 1.0.0-beta.22, so no fixed DevCli is on the way yet. Not worked around: removing TimeWarp.SourceGenerators from the dev CLI or downgrading TWA0023 in `.editorconfig` would be an analyzer suppression the task did not approve.
- Unblocks when either (a) TimeWarp.SourceGenerators ships a TWA0023 that skips NuGet package content (as TWA0038 does), or (b) TimeWarp.Nuru.DevCli ships a version whose content sources are clean under TWA0023 beta.23 and this task bumps it.
- `ganda repo audit --fix` also applied `released-version` (bumped `<Version>` 15.0.0-beta.13 → 15.0.0-beta.14 and started `documentation/release-notes/15.0.0-beta.14.md`). task.md says "Do not change <Version> in source/Directory.Build.props", so that change was reverted and not committed. The resumed walk's audit will raise it again; a person decides between the task line and the audit check.

## Results

Blocked (no PR). The three dev-only TimeWarp pins are bumped and every in-repo TWA0023 site is hand-fixed, so the solution builds with 0 warnings. The dev CLI does not compile: TWA0023 in TimeWarp.SourceGenerators 1.0.0-beta.23 reports 26 sites in content sources shipped by TimeWarp.Nuru.DevCli 4.0.0-beta.26, which this repo cannot edit.

### How to validate

- Smoke: `./bin/dev build` — Expect: build succeeds, 0 warnings, 0 errors.
- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install` — Expect (once unblocked): exit 0. Today: exit 1 with TWA0023 errors only under `~/.nuget/packages/timewarp.nuru.devcli/4.0.0-beta.26/content/`, none under `tools/dev-cli/`.

Gates:

- `./bin/dev build` (slnx, after the hand-fixes): pass, 0 warnings, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: fail, 26 TWA0023 errors, all in `TimeWarp.Nuru.DevCli 4.0.0-beta.26` package content.
- Test files edited (`tests/timewarp-mediator-generators-compilation-tests/manifest-document.cs`, `tests/timewarp-mediator-generators-tests/handler-binding-tests.cs`, `tests/timewarp-mediator-generators-tests/scoped-pipeline-tests.cs`, `tests/timewarp-mediator-generators-tests/unit-value-task-tests.cs`, `tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs`, `tests/timewarp-mediator-benchmarks-martinothamar-scoped/martin-scoped-ping.cs`): not standalone runfiles (xunit / benchmark projects, no `#if !JARIBU_MULTI` guard) and `./bin/dev test` has no `files` parameter; CI runs them. Edits are lambda parameter renames only; the build compiled them.
- `ganda repo audit --fix`: fail, verify-build (dev CLI self-install, the blocker above). All 46 other checks pass. The `released-version` fix was reverted (see Notes).

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9bac4314-97a3-4f58-88ff-c8d0a5b78211, max-turns 500, Blocked — 2026-12-21T18:17:27Z

## Blocked

2026-12-21: TimeWarp.SourceGenerators 1.0.0-beta.23's TWA0023 reports 26 lambda-parameter sites in the content sources of TimeWarp.Nuru.DevCli 4.0.0-beta.26 (the latest), so tools/dev-cli no longer compiles. Unblocks when SourceGenerators ships a TWA0023 that skips NuGet package files (as TWA0038 does), or when Nuru.DevCli ships sources clean under beta.23 and this task bumps it. Also needs a person's decision: the audit's released-version check bumps <Version>, which task.md forbids.
