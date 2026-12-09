# Round 1 — merged findings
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
- Description: `## Results` and `### How to validate` say `./bin/dev build --clean` ends with `0 Warning(s)` and `0 Error(s)`. The comparison benchmark project is in `timewarp-mediator.slnx`, which `./bin/dev build` builds. It still has file-level `using` directives, and so does `tests/timewarp-mediator-benchmarks-martinothamar-scoped/martin-scoped-ping.cs` and `samples/timewarp-mediator-examples-generated-requests/program.cs`. The task says to fix further findings TimeWarp.SourceGenerators reports, not only the three rules whose opt-out this task removes. Results mention the TW0007 warnings and then claim the build has none. `tests/Directory.Build.props` sets `TreatWarningsAsErrors` to false (the AOT-only block in the comparison csproj is what turns it back on), so these warnings do not fail the build. Targeted check, because the recorded zero-warning line contradicts the same Results paragraph: `dotnet build tests/timewarp-mediator-benchmarks-comparison/timewarp-mediator-benchmarks-comparison.csproj -c Release --nologo -v q` reported 18 TW0007 warnings and 0 errors. No TWA0023, TWA0053, or TWA0054 appeared in that output.
- Suggestion: Move the file-level usings in the benchmark projects and the generated-requests sample into each project's `global-usings.cs`, which is the fix TW0007 names. Do not set `dotnet_diagnostic.TW0007.severity` to none. Re-record the solution warning count from a build whose log is not hidden by `--quiet`.
- Source: general
- Disposition notes: Fixed. File-level usings moved into each project's `global-usings.cs` (new one for the martinothamar-scoped benchmark); the comparison project names martinothamar and MediatR types fully qualified. No TW0007 severity change. The AOT-only lane's TWA0023/TWA0053 hits in `aot-benchmark-runner.cs` are fixed too. `dotnet build timewarp-mediator.slnx -c Release --no-incremental` and the `-p:BenchmarkAot=true` build both report 0 warnings, 0 errors. The old zero came from `./bin/dev build --clean` cleaning Debug while building Release.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

The prompt listed no screenshots under `evidence/`. The task kitchen has no `evidence/` files. No screenshot was viewed.
