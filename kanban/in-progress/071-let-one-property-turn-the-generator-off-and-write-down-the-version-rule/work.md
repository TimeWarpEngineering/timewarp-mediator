## Goal (implementer restatement)

Let one property turn the generator off and write down the version rule. Both packages have the same version.
- Make `TimeWarpMediatorGenerator=false` stop emission and the generator's diagnostics. Add the missing condition to the props file.
- Correct `documentation/migration.md:192`, which says `false` does not stop emission. `TimeWarpMediatorAssembly` keeps its meaning.
- Write the version rule in the Design region of `mediator-generator.cs`.
- **Done when:** a compilation test sets the property to `false` and gets no generated source and no TWM008.

## Session

2026-12-26. Checked task 058 recommendation T11, decisions, and findings RR-discovery-04 and RR-contracts-06 against the generator after 070. Downstream target removal waits for the next release.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:22:28Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 5da6d5f6-43ff-45c3-8ab0-8695e2a23be3, max-turns 80, artifacts verdict.json — 2026-12-26T02:23:59Z

- Fixed round 1 M1 in the architecture and migration guides, agent.md and the Mediator skill. This documentation pass changed no tests and the finding named no test files.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T02:25:32Z

## Results

Projects can set `TimeWarpMediatorGenerator=false` before or after importing the package props to stop generated source and generator diagnostics. The analyzer still uses `TimeWarpMediatorAssembly` for membership. The generator defaults to enabled when the property is absent. Its Design region records that both packages must use the same version.

Review disposition: clean after two rounds at effort 1 (general). Final counts: 0 open, 1 fixed (M1, suggestion), 0 wontfix. Records are in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke the M1 documentation fix by following both Build properties links. Expect the table to distinguish generator output from analyzer membership.

- Smoke with `./bin/dev build`. Passed with zero warnings and errors on both implementation and M1 passes.
- `tests/timewarp-mediator-generators-compilation-tests/generator-diagnostics-tests.cs` is an xUnit project source without a standalone guard. CI runs it. Expect no generated trees with runtime references and no TWM008 without them when disabled.
- `tests/timewarp-mediator-generators-compilation-tests/host-compiler.cs` is a shared helper without a standalone guard. CI exercises it through the compilation tests.
- `dotnet vstest tests/*compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --Tests:GeneratorDiagnosticsTests,IncrementalGeneratorTests` passed all 17 cases.
- `dotnet msbuild` with `-getProperty:TimeWarpMediatorGenerator` returned the expected default of true. Importing the props after setting false preserved false and left TimeWarpMediatorAssembly true.
- `ganda repo audit --fix` passed all 46 checks with zero warnings on both implementation and M1 passes.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
