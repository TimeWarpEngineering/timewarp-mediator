## Goal (implementer restatement)

Measure what an edit above a handler costs
Editing a line above a handler may make the generator run again for everything. The cost is not known.
- Time the `Model` step in the architecture host (91 requests) for a one-line edit above a handler.
- Move locations out of the compared facts only if the time matters.
- **Done when:** the time is recorded, and an incrementality test states what an edit above a handler re-runs.

## Session

2026-12-26 — Measure the pipeline after task 080.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:47:00Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 56ba8d77-560c-4d4d-8405-832ce89f1920, max-turns 80, artifacts verdict.json — 2026-12-26T02:48:36Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T02:50:26Z

## Measurement

Task 058 T25 and RR-discovery-08 still apply after 080. TypeModel includes Location in record equality. CandidateGraph.Create runs inside Model and returns generated sources and diagnostics.

- Used the Release generator at b789b406 and Roslyn 5.12 on .NET 11. A local in-memory probe loaded timewarp-architecture b01b710c5 web-application via the MSBuild Compile list (259 files), SDK generated project files, net11 reference assemblies, project.assets.json compile references and existing Debug project DLLs. Used postgres, DEBUG and NET11_0 symbols and HostCompiler.CreateDriver with tracking enabled and matching parse options. The generated manifest contained 91 requests and the generator reported zero diagnostics.
- For each trial, branched from the same primed driver and compilation. Inserted one newline before the first public class Handler in submit-tip-handler-application.cs via WithChangedText and ReplaceSyntaxTree. Read the single TimeWarpMediator.Model tracked step's ElapsedTime. This excludes parsing, candidate extraction and the rest of the driver.
- Initial default runtime sample (10 warmups, 50 trials) had a 7.23 ms median and 15.60 ms p95. With DOTNET_TieredCompilation=0 to reduce warmup effects (20 warmups, 200 trials), median was 2.13 ms, nearest-rank p95 was 10.92 ms and range was 1.75–15.61 ms.
- HostCandidates was Modified. Model ran and returned Unchanged. Options, ReferencedAssemblies, Sources and Diagnostics were Cached. The typical few milliseconds and cached downstream sources do not justify splitting diagnostic locations out of equality and maintaining a separate way to keep spans current. These local step timings do not establish end-to-end editor latency.

## Results

A blank line above a handler reruns the generator model but leaves generated sources cached. The 91-request architecture host measured 2.13 ms median for Model with tiered compilation disabled and 7.23 ms in the shorter default-runtime sample. Keep location equality and add an incrementality test that checks the step reasons and identical generated text.

### Review

- Round 1 (effort 1, general, claude-opus-5-6): no bugs, one suggestion (M1, record the location-equality decision in the Design regions). Fix pass 2 addressed M1 in both Design regions. TypeModel explains the measured cost of keeping spans current, and the test explains why Model returns Unchanged while Sources stays Cached. See `review/round-1/`.
- Round 2 (effort 1, general, claude-opus-5-6): M1 fixed, no new findings. Final counts: 0 open, 1 fixed (suggestion), 0 wontfix. Disposition: clean. See `review/round-2/`.

### How to validate

Fix pass 2 repeated the build and focused tests after the comment changes.

- Smoke — Run the incremental generator tests and repeat the host edit described above.
- Expect — Host candidates change, references stay cached, Model returns Unchanged and Sources stays cached with identical text. Timing is observational.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-mediator-generators-compilation-tests/incremental-generator-tests.cs` is an xUnit file without a standalone JARIBU_MULTI guard. `dotnet vstest tests/*compilation*/bin/Release/net11.0/*compilation-tests.dll --Tests:IncrementalGeneratorTests` passed all six tests. CI runs the suite.
- `ganda repo audit --fix` passed all 46 checks with zero warnings on both the initial implementation and fix pass 2.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
