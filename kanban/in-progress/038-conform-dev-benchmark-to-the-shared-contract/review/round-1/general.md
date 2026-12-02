# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/038-conform-dev-benchmark-to-the-shared-contract` vs `master` merge base (commits e910a96..54f946a), plus the shared `TimeWarp.Nuru.DevCli` 4.0.0-beta.19 benchmark sources it compiles (`content/any/benchmarks/reported-metric-benchmark.cs`, `services/dev-benchmarks.cs`, `services/benchmark-base-checkout.cs`).

## Summary

The change deletes the local `benchmark` route, `BenchmarkGate`, its test, and both stored
baselines, and registers eleven `ReportedMetricBenchmark` rows that run the comparison host
with `--metric <name>`. Wiring is correct: names match between `DevBenchmarks` and
`MetricBenchmark.Resolve`, the opt-in `reported-metric-benchmark.cs` is compiled through
`Directory.Build.targets`, the BenchmarkDotNet ranking is still reachable with no `--metric`,
and the weekly job stays off pull requests. Nothing outside historical release notes still
names `--gate` or the deleted files.

The main problem is what the new sample measures. The warmup is a fixed 10,000 calls, which
finishes well inside the runtime's tiered-compilation call-counting delay, so the timed loop
runs mostly unoptimized (tier-0) code. One unreleased release-notes file still links a deleted
baseline and says the deleted gate enforces it.

Recorded gates (`## Results`): build pass, audit pass, `benchmark list` and one
`benchmark run interface-send --base HEAD` smoke. They cover the wiring. They do not cover
whether the number is a steady-state cost.

## Issues

### Issue 1 — Severity: bug
- File: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:24
- Description: `Warmup = 10_000` calls then `Iterations = 100_000` timed calls in a fresh
  process. At ~40 ns per call the warmup takes well under 1 ms, but .NET does not start call
  counting for tier-1 until `TC_CallCountingDelayMs` (100 ms, reset by new tier-0 JIT activity)
  has passed. The dispatch, handler, and behavior methods therefore run at tier 0 for most or
  all of the timed loop. The verdict compares unoptimized code, so a change that only pays off
  after inlining, devirtualization, or PGO (the kind a perf sweep makes) can read as `noise` or
  even `regression`.
  Targeted check (the one command allowed by the review contract, run to test this suspicion):
  build the comparison project once to a temp dir with `dotnet build … -c Release -o /tmp/…`,
  then run `dotnet <dll> --metric <row>` three times each with default settings,
  `DOTNET_TC_CallCountingDelayMs=0`, and `DOTNET_TieredCompilation=0`.
  Results (ns per call):
  - `interface-send`: default 41.3 / 42.4 / 43.2, delay 0 36.6 / 38.9 / 38.3, fully optimized 25.3 / 25.7 / 27.1
  - `state-pipeline`: default 1066 / 1062 / 1033, delay 0 404 / 392 / 389, fully optimized 276 / 279 / 280

  The default `state-pipeline` sample is about 3.8 times the optimized cost. The deleted
  BenchmarkDotNet baseline recorded 133 ns for that row.
- Suggestion: Warm up by time rather than a fixed count. For example, loop for at least
  ~500 ms to 1 s, then `Thread.Sleep` briefly so the background tier-1 compiles install, then
  warm up again before timing (or time several batches and report the lowest). Keep tiered PGO
  on so the sample matches production. Record the before and after `ns=` values in `## Results`.
  Do not set `TieredCompilation=false` in the project, because that also changes the manual
  BenchmarkDotNet run.
- Status: open

### Issue 2 — Severity: bug
- File: documentation/release-notes/15.0.0.md:53
- Description: The 15.0.0 release notes are not released yet (`<Version>` is 15.0.0-beta.11).
  Their `## Benchmarks` section links `../benchmarks/comparison-baseline.md`, which this change
  deletes. It also says `./bin/dev benchmark --project comparison --gate` "enforces that file
  for later changes" and that "the gate runs on net11.0". After this change both statements are
  false and the link is broken. The task's "Update docs" item covers this file.
- Suggestion: Keep the historical numbers as prose with their commit. Drop the link and the
  gate sentence, and say regressions are now checked with
  `./bin/dev benchmark run <name> --base <git-ref>` (see `architecture.md#benchmarks`).
  Leave the released beta notes (beta.8, beta.9) alone, because they are historical.
- Status: open

### Issue 3 — Severity: suggestion
- File: .github/workflows/workflow.yml:253
- Description: The weekly job runs `benchmark run interface-send --base HEAD`, so it compares
  a commit with itself. The shared command exits 0 whenever it prints the object, so the job
  never fails. The verdict can only be `noise`, or a false `win` or `regression` from runner
  jitter. The comments and `overview.md` call it a "same-run verdict", which reads as a
  regression check. It is really a weekly smoke test that the plumbing still builds and runs.
- Suggestion: Either describe it as a plumbing smoke with a noise-band reading in
  `workflow.yml`, `overview.md`, `architecture.md`, and `agent.md`, or compare against a
  meaningful base (for example the latest `v*` tag, which `fetch-depth: 0` already provides).
  Either way, say plainly that the job does not fail on `regression`.
- Status: open

### Issue 4 — Severity: nit
- File: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13
- Description: "A base tree without `--metric` fails PrepareAsync." In a base tree from before
  this change the build succeeds. `PrepareAsync` only builds and checks that the dll exists.
  The failure comes in the first `MeasureAsync`: the old `program.cs` hands `--metric <name>`
  to `BenchmarkSwitcher`, and no `ns=` line is printed.
- Suggestion: Say "fails the first sample (no `ns=` line)". Also say that `--base` must be this
  commit or later.
- Status: open

### Issue 5 — Severity: nit
- File: tools/dev-cli/services/repo-layout.cs:48
- Description: The constant `GateTargetFramework` is still named for the regression gate this
  change deletes. The comment was updated but the name was not.
- Suggestion: Rename it to `LibTargetFramework` (or similar) and update its call sites.
- Status: open
