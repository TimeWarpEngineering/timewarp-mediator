# Round 2 — general
**Date:** 2026-12-09
**Scope reviewed:** fix delta since round 1, commit `fd50e33`. Not the whole branch.

## Summary

Round 1 M1 stays fixed. The comparison benchmark, the martinothamar-scoped benchmark, and the generated-requests sample no longer have file-level `using` directives. Martinothamar and MediatR types in the comparison project are fully qualified, and `global using TimeWarp.Mediator` is the only mediator import. In `aot-benchmark-runner.cs`, `benchmarks` is now `dispatchBenchmarks` and both `table` names are `tableStringBuilder`. The two-line comment that sat outside a region is gone: the NoInlining sentence is in the Design region, and the boxing sentence was already there. The twelve `Measure` rows are unchanged. `dotnet_diagnostic.TW0007.severity` is not set to none. Alias and `using static` directives left in the generators tests are exempt: the decompiled `GlobalUsingsRuleAnalyzer` returns before reporting when the directive is global, static, or aliased. The compilation-test project removes the `TimeWarp.SourceGenerators` package, so host usings there are outside the rule. `## Results` and `### How to validate` record a `--no-incremental` solution build and the `BenchmarkAot` build as 0 warnings and 0 errors, and they record reruns of the touched test projects and `verify-samples`. That record covers the fix. No build, test, or audit was re-run. `tests/timewarp-mediator-generators-tests/global-usings.cs` gains `global using System.Text.Json` with no use in that project. The directive is in the allowed file, and this repo does not elevate unused-using diagnostics, so that is not a finding.

## Issues

No new issues.
