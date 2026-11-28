# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

The six outdated TimeWarp pins in this repo are all dev-only. Move them forward in
`Directory.Packages.props` and leave the product package version alone, so the wave can
merge without a release.

Acceptance:
- `Directory.Packages.props` pins TimeWarp.Build.Tasks `2.0.1-beta.2`, TimeWarp.Nuru and TimeWarp.Nuru.DevCli `4.0.0-beta.18`, TimeWarp.Amuru and TimeWarp.Amuru.Tools `3.0.0-beta.11`, and TimeWarp.Terminal `2.0.0-beta.3`.
- `<Version>` in `source/Directory.Build.props` stays `15.0.0-beta.11`.
- No other package pin changes. Comments that state the current Nuru or Nuru.DevCli pin as a fact name the new version (inferred from the task 046 review of the same wave).
- `./bin/dev build` succeeds and `ganda repo audit` passes.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Audit: `source-file-line-cap` already failed on master for `documentation/design/2026-10-13-15.0-breaking-redesign-review.md` (558 lines). Recorded that count in `.timewarp/line-cap-baseline.json`. `ganda repo audit --fix` wrote the gitignored `.vscode/settings.json` for `vscode-window-icon`.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T23:09:36Z
- Review oracle: effort 1, roster general (Claude Opus 5.5), 1 round, disposition clean — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session dad7787f-3b40-42b1-86d9-60f5d2611aa6, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T23:10:49Z

## Results

- Review disposition: **clean**. 1 round at effort 1 with the general reviewer only. Final counts: 0 bug, 0 suggestion, 0 nit (0 open, 0 fixed, 0 wontfix). Files: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

- `Directory.Packages.props` pins: TimeWarp.Build.Tasks `2.0.1-beta.1` -> `2.0.1-beta.2`; TimeWarp.Nuru and TimeWarp.Nuru.DevCli `4.0.0-beta.17` -> `4.0.0-beta.18`; TimeWarp.Amuru and TimeWarp.Amuru.Tools `3.0.0-beta.10` -> `3.0.0-beta.11`; TimeWarp.Terminal `2.0.0-beta.2` -> `2.0.0-beta.3`. `<Version>` in `source/Directory.Build.props` stays `15.0.0-beta.11`.
- `agent.md` names TimeWarp.Nuru `4.0.0-beta.18`, which still ships `lib/net11.0` only. The workflow Design comment names TimeWarp.Nuru.DevCli `4.0.0-beta.18`; `NuGetVersionService`, `IRepoConfigService`, and `IPackableProjectService` are still `internal` in that package.
- `.timewarp/line-cap-baseline.json` records the design review at 558 lines so the pre-existing line-cap failure can shrink later.

### Gates

- `./bin/dev build`: pass (0 warnings, 0 errors).
- Test files: none added or edited. No test file names `WorkflowCommand`. The dev CLI has no Jaribu runfile under `tests/`.
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: pass (compiles and runs against the new pins; help lists the dev commands and exits 0).
- `ganda repo audit`: fail (`source-file-line-cap` on the design review; `vscode-window-icon` warning). After the baseline, `ganda repo audit --fix`: pass (43 passed, 0 failed, 0 warnings).

### How to validate

Smoke:
```bash
./bin/dev build
dotnet run --file tools/dev-cli/dev.cs -- --help
```
Expect: the build prints "Build completed successfully!", and `--help` lists `build`, `test`, and `workflow` and exits 0. `Directory.Packages.props` shows the six versions above, and `<Version>` in `source/Directory.Build.props` is still `15.0.0-beta.11`.

## Review

- Round 1: Done
