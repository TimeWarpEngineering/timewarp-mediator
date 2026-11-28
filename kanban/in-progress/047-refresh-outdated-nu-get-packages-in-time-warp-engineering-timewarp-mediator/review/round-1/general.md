# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch `task/047-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (product paths: `Directory.Packages.props`, `agent.md`, `tools/dev-cli/endpoints/workflow-command.cs`, `.timewarp/line-cap-baseline.json`)

## Summary

The change moves the six dev-only TimeWarp pins forward to the versions the task lists:
Build.Tasks 2.0.1-beta.2, Nuru and Nuru.DevCli 4.0.0-beta.18, Amuru and Amuru.Tools 3.0.0-beta.11,
and Terminal 2.0.0-beta.3. `<Version>` in `source/Directory.Build.props` stays `15.0.0-beta.11`.
No other pin changes. `TimeWarp.SourceGenerators` 1.0.0-beta.17 was not on the outdated list and
was left alone. Two comments that named the old Nuru and Nuru.DevCli pin as a fact now name
beta.18. Risk is low.

Checks:
- `rg` found no remaining references to the old pins outside kanban and release notes.
- `~/.nuget/packages/timewarp.nuru/4.0.0-beta.18/lib` holds only `net11.0`, which matches the
  `agent.md` statement.
- `.timewarp/line-cap-baseline.json` records a line-cap failure that was already on master
  (558 lines in a design doc this diff does not touch). It uses the ratchet baseline that other
  TimeWarp repos already have (`timewarp-amuru`, `timewarp-architecture`, `timewarp-builder`
  master). It is not a way of silencing the check for code this change adds.

Recorded gates: `## Results` records `./bin/dev build` passing, a `dev.cs --help` run against the
new pins, and `ganda repo audit` passing after the baseline. `### How to validate` covers the
change. That is enough for a pin-only change.

The goal restatement matches the task. It goes past "edit Directory.Packages.props only" with the
two comment edits and the baseline, but it says why for both. That is not a misread.

## Issues

None.
