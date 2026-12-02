# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 2 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:24
- Description: The fixed 10,000-call warmup ends well inside the tiered-compilation
  call-counting delay, so the timed loop measures mostly tier-0 code. Targeted check: build the
  comparison project to a temp dir, then run `--metric` with default settings,
  `DOTNET_TC_CallCountingDelayMs=0`, and `DOTNET_TieredCompilation=0`.
  Results (ns per call):
  - `state-pipeline`: about 1050 by default, about 395 with the delay at 0, about 278 fully optimized
  - `interface-send`: about 42, about 38, about 26

  The verdict does not measure the steady-state cost that a perf sweep changes.
- Suggestion: Warm up by time (about 0.5 to 1 s), sleep briefly so the tier-1 code installs,
  warm up again, then time the loop. Keep tiered PGO on. Record the before and after `ns=`
  values in `## Results`.
- Source: general
- Disposition notes:

### M2 — Severity: bug — Status: open
- File: documentation/release-notes/15.0.0.md:53
- Description: The unreleased 15.0.0 notes link the deleted `../benchmarks/comparison-baseline.md`
  and say the deleted `--gate` enforces it on net11.0.
- Suggestion: Keep the historical numbers inline. Drop the link and the gate claim, and point
  to `dev benchmark run <name> --base <git-ref>`. Do not edit the released beta notes.
- Source: general
- Disposition notes:

### M3 — Severity: suggestion — Status: open
- File: .github/workflows/workflow.yml:253
- Description: The weekly job's `--base HEAD` compares a commit with itself and never fails.
  The docs call it a "verdict", which reads as a regression check, but it is only a plumbing
  smoke.
- Suggestion: Either describe it as a smoke with a noise-band reading (workflow.yml,
  overview.md, architecture.md, agent.md), or set the base to the latest `v*` tag. Either way,
  state that the job does not fail on `regression`.
- Source: general
- Disposition notes:

### M4 — Severity: nit — Status: open
- File: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13
- Description: The Design comment says a base tree without `--metric` "fails PrepareAsync".
  The build succeeds, and the failure happens at the first sample (no `ns=` line).
- Suggestion: Correct the sentence, and note that `--base` must be this commit or later.
- Source: general
- Disposition notes:

### M5 — Severity: nit — Status: open
- File: tools/dev-cli/services/repo-layout.cs:48
- Description: `GateTargetFramework` is still named for the deleted gate.
- Suggestion: Rename it, for example to `LibTargetFramework`, and update its call sites.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. Single reviewer.
