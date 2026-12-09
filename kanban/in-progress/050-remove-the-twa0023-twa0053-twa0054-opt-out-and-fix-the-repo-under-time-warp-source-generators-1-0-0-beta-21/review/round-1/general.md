# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/050-remove-the-twa0023-twa0053-twa0054-opt-out` vs `master`

## Summary

The ten pins match the table, the three `severity = none` lines and their baseline entries are gone, and the shipped names `Unit.Value`, `MediatorBehaviorAttribute.Scope`, and `IPipelineBehavior.Handle`'s `next` parameter stay behind the documented `[TypeStemIdentifier]` opt-out. XML docs on `TimeWarp.Mediator` are removed and CS1591 stays silenced from the root props, which is the choice the task asked to record. The recorded solution build is not warning-free: benchmark projects still in `timewarp-mediator.slnx` emit TW0007, and `tests/Directory.Build.props` turns warnings-as-errors off, so a successful exit code hides them.

## Issues

### Issue 1 — Severity: bug
- File: tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:25
- Description: `## Results` and `### How to validate` say `./bin/dev build --clean` ends with `0 Warning(s)` and `0 Error(s)`. The comparison benchmark project is in `timewarp-mediator.slnx`, which `./bin/dev build` builds. It still has file-level `using` directives, and so does `tests/timewarp-mediator-benchmarks-martinothamar-scoped/martin-scoped-ping.cs` and `samples/timewarp-mediator-examples-generated-requests/program.cs`. The task says to fix further findings TimeWarp.SourceGenerators reports, not only the three rules whose opt-out this task removes. Results mention the TW0007 warnings and then claim the build has none. `tests/Directory.Build.props` sets `TreatWarningsAsErrors` to false (the AOT-only block in the comparison csproj is what turns it back on), so these warnings do not fail the build. Targeted check, because the recorded zero-warning line contradicts the same Results paragraph: `dotnet build tests/timewarp-mediator-benchmarks-comparison/timewarp-mediator-benchmarks-comparison.csproj -c Release --nologo -v q` reported 18 TW0007 warnings and 0 errors. No TWA0023, TWA0053, or TWA0054 appeared in that output.
- Suggestion: Move the file-level usings in the benchmark projects and the generated-requests sample into each project's `global-usings.cs`, which is the fix TW0007 names. Do not set `dotnet_diagnostic.TW0007.severity` to none. Re-record the solution warning count from a build whose log is not hidden by `--quiet`.
- Status: open
