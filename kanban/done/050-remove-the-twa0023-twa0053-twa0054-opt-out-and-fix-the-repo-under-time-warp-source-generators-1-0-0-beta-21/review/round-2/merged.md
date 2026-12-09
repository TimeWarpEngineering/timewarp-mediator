# Round 2 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:25
- Description: Round 1. The recorded solution build was not warning-free. Benchmark and sample projects still in `timewarp-mediator.slnx` had file-level `using` directives (TW0007), and `tests/Directory.Build.props` sets `TreatWarningsAsErrors` to false, so those warnings did not fail the build. The AOT-only lane also had TWA0023 and TWA0053 hits in `aot-benchmark-runner.cs`.
- Suggestion: Move the file-level usings into each project's `global-usings.cs`. Do not set `dotnet_diagnostic.TW0007.severity` to none. Re-record the solution warning count from a build whose log is not hidden by an incremental or `--quiet` result.
- Source: general
- Disposition notes: Fixed in `fd50e33` and re-checked this round. File-level usings in the comparison benchmark, the martinothamar-scoped benchmark, the generated-requests sample, and the two generator test projects that the analyzer covers are in `global-usings.cs`. Martinothamar types use `global::Mediator` and MediatR types use the `MediatR` prefix. `aot-benchmark-runner.cs` renames `benchmarks` to `dispatchBenchmarks` and both `table` names to `tableStringBuilder`, and the comment that sat outside a region is now in Design. No TW0007 severity change. No test assertion was weakened. `## Results` records `dotnet build timewarp-mediator.slnx -c Release --no-incremental` and the `-p:BenchmarkAot=true` build as 0 warnings and 0 errors. This round did not re-run that build.

## Duplicates / conflicts

- One reviewer. Nothing to collapse. No new findings on the fix delta.

## Evidence

The prompt listed no screenshots under `evidence/`. The task kitchen has no `evidence/` files. No screenshot was viewed.
