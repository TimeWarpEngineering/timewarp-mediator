# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix-pass delta `54f946a..a09399b` (commit `a09399b`, "fix: time the benchmark after tier-1 code is installed"), plus the updated `## Results` and `### How to validate` in task.md.

## Summary

The fix pass addresses all five round-1 findings. The named-row sample now warms up by wall time (750 ms), sleeps 200 ms so the tier-1 compile can install, warms up again (250 ms), then times 100,000 calls. Tiered PGO stays on. The recorded before and after `ns=` values show the timed loop no longer measures tier-0 code (`state-pipeline` about 1050 → about 152 ns). The docs, the workflow comments, the unreleased 15.0.0 notes, the dev-cli design note, and the `RepoLayout` constant name are corrected. No new defects were found in the delta.

## Re-verification of round-1 findings

- **M1 (bug) — fixed.** `tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:52-54` replaces the 10,000-call warmup with `Warmup(invoke, PromoteWarmup)`, `Thread.Sleep(TierInstallPause)`, then `Warmup(invoke, SteadyWarmup)`. The time-bounded `Warmup` helper (`:84-92`) is correct. Stopwatch ticks are converted from `TimeSpan.TotalSeconds * Stopwatch.Frequency`. The Design region explains why tiered compilation is not turned off. `## Results` records three before and three after runs per row, plus delay-0 and TC-off cross-checks. The timed loop in `Run` is itself a tier-0 or OSR loop, but its cost is small next to the tier-1 `invoke` delegate, and it is the same at base and head. Not a finding.
- **M2 (bug) — fixed.** `documentation/release-notes/15.0.0.md:52-65` no longer links the deleted baseline and no longer claims a `--gate`. It keeps the 021-003 numbers and the beta.9 `net11.0` numbers with their commits, and points to `dev benchmark run <name> --base <git-ref>`. I checked the beta.9 figures against `master:documentation/benchmarks/comparison-baseline.md`: commit `9815fa7…`, `TimeWarpGeneratedInterfaceSend` 12.932 ns / 24 B, `InterfaceSendUnit` 9.942 ns / 0 B, `StatePipeline` 133.462 ns / 0 B. All match. The released beta notes are untouched.
- **M3 (suggestion) — fixed.** `.github/workflows/workflow.yml` (header, `workflow_dispatch` description, job comment, step name), `agent.md`, `documentation/overview.md`, and `documentation/architecture.md` all describe the weekly job as a `HEAD` plumbing smoke that prints a noise-band reading and does not fail on `regression`.
- **M4 (nit) — fixed.** `tools/dev-cli/benchmarks/mediator-benchmarks.cs:13-14` now says an earlier base tree builds and then fails the first sample (no `ns=` line), and that `--base` must be the `--metric` commit or later.
- **M5 (nit) — fixed.** `RepoLayout.GateTargetFramework` is renamed to `LibTargetFramework` (`tools/dev-cli/services/repo-layout.cs:48-50`). `rg GateTargetFramework` finds no other references outside `kanban/`.

## Issues

None new on the fix delta.

## Observation (outside the round-2 delta, not a finding)

- `documentation/posts/blogs/2026-10-13-timewarp-mediator-14-release.md:36` and `documentation/release-notes/github-release-v14.0.0-draft.md:49` link `blob/master/documentation/benchmarks/comparison-baseline.md`. That link stops resolving once this branch merges. Both are historical publications, so the 14.0 era is out of scope here. A follow-up could repin them to a commit permalink (for example `blob/9815fa7…/…`). This is not raised as a finding because it is outside the round-2 delta and the posts are historical.

## Recorded gates

`## Results` records, for the fix pass, `./bin/dev build` pass (0 warnings, 0 errors), `ganda repo audit` pass (42 passed, 1 warning `vscode-window-icon`), and `benchmark run interface-send --base HEAD --samples 3 --warmup 1` exit 0 with `dev-benchmark/v1` verdict `win`. The `win` is expected because it compares committed HEAD (old warmup) with the working tree (new warmup). No test file changed, and CI runs the suite. That record covers the delta. I ran no gates.
