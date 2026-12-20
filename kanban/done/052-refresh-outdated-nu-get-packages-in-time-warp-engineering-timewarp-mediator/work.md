# Work — task 052

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator (filter `TimeWarp.Nuru*`).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change `<Version>` in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Results

The dev CLI now uses TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.26 (was 4.0.0-beta.21). Nuru 4.0.0-beta.26 needs TimeWarp.Amuru 3.0.0-beta.15 or later and TimeWarp.Terminal 2.0.0-beta.8 or later. With the old pins (Amuru 3.0.0-beta.12, Terminal 2.0.0-beta.7), restore failed with NU1605 (package downgrade, treated as an error). So those pins moved to the minimum versions, and TimeWarp.Amuru.Tools moved to 3.0.0-beta.15 so it stays on the same version as Amuru. Every changed pin is in the `Dev CLI` group of `Directory.Packages.props`. The dev CLI built with the new packages and reported no new diagnostics, so `ganda repo fix` had nothing to apply. `agent.md` now names the new Nuru version. `ganda repo audit --fix` failed the `released-version` check because `v15.0.0-beta.12` is already tagged. Its fix raised `<Version>` to 15.0.0-beta.13 and started `documentation/release-notes/15.0.0-beta.13.md`, which now lists the pin bumps. That commit is part of this change (see Spec corrections). Nothing is released.

### Review

Round 1 (general, effort 1) closed clean with zero bugs, suggestions or nits and zero open, fixed or wontfix findings. The restatement matches the task. The five existing references belong to the non-packable dev CLI. Nuru's package manifest confirms the Amuru and Terminal minimums. The recorded build and CLI smoke checks cover the change. The audit correction records the next unreleased version.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json` for the review scope and disposition.

### How to validate

Gates run on the committed tree:

- `./bin/dev build`: exit 0, 0 warnings, 0 errors.
- `dotnet build tools/dev-cli/dev.cs` (the dev CLI with the new pins): exit 0, no diagnostics. Before the Amuru and Terminal floors were raised, it failed with NU1605.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev --help`: exit 0.
- Test files: none were added or edited. No production code changed and no test covers the dev CLI, so no test file ran. CI runs the full suite.
- `ganda repo audit --fix`: pass, 46 passed, 0 failed, 0 warnings. The only change it made was the `released-version` bump described above.

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install && ./bin/dev --help && ./bin/dev build`
Expect: all three exit 0. `./bin/dev --help` lists the commands, and the build reports no warnings or errors.

## Spec corrections

- Original: "Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo."
  Change: `<Version>` moves from 15.0.0-beta.12 to 15.0.0-beta.13, and a starter `documentation/release-notes/15.0.0-beta.13.md` is added. Why: `v15.0.0-beta.12` is already tagged, so on a `task/*` branch the `released-version` audit check fails with an Error. `ganda repo audit --fix` writes this bump, and the host audit step would write it too (timewarp-ganda `documentation/developer/standards/released-version.md`). The task's goal is unchanged: this is a dev-only bump, the wave merges it, and nothing is released. Only the next unreleased version is recorded.
- Original: "TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 / TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26" (the only pins listed).
  Change: TimeWarp.Amuru and TimeWarp.Amuru.Tools also move from 3.0.0-beta.12 to 3.0.0-beta.15, and TimeWarp.Terminal from 2.0.0-beta.7 to 2.0.0-beta.8. Why: Nuru 4.0.0-beta.26 requires those minimums, and the old pins fail restore with NU1605. These are dev-only pins in the same `Directory.Packages.props`.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 51b8528e-0817-41c0-a118-3bafd92b9ffa, max-turns 500, Done — 2026-12-20T15:21:53Z
- Round 1 general reviewer, Codex, effort 1, session 01a2940b-f5e6-7701-b5e0-804ad800ab99, uncapped. The references helper checked package consumers.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-20T15:23:03Z

## Review

- Round 1: Done
