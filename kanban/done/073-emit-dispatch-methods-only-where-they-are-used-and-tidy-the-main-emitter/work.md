## Goal (implementer restatement)

Emit Dispatch methods only where they are used and tidy the main emitter
- Call `OrderedRequests` from `EmitObjectSend`, and state the one-entry-per-request rule on `EmissionGraph`.
- Correct lines 9-10 of `mediator-emitter.cs`, and leave each emitter's own rules in its own file.
- Delete `ValueTask_ErgonomicsMatchTheMigrationPage`.
- Steven agreed (2026-12-25): emit `Dispatch_*` only for requests with behaviors and make it private. Delete the benchmark row and the Design sentence.

## Session

Checked task 058 recommendation T21, decisions and disposition against the current emitters and benchmark runner.

CandidateGraph groups handlers by request key and skips ambiguous bindings. All Send forms already use the cached handler for requests without behaviors. The comparison benchmark was the only direct caller of the prototype, and its metric selector and dev CLI entry were removed together.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:26:08Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0cd034b4-0231-4e11-acc5-bb4bd2bb246b, max-turns 120, artifacts verdict.json — 2026-12-26T01:28:10Z

Fix pass for M1–M3 covers typed Send failures, redundant private dispatch guards and emitter design rules.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:30:18Z

## Results

The generator now emits private Dispatch_* methods only for requests with behaviors. Typed and object Send share most-derived-first ordering. The comparison suite and dev CLI drop the interceptor prototype, and the compilation tests check that unchained requests have no dispatch method and colliding chained requests have distinct private methods. The Unit tests no longer exercise framework-only ValueTask examples.

Private dispatch methods now use the dispatcher's validated service provider and skip duplicate null checks. The documentation explains which failures escape typed Send synchronously, and the registration and chain emitters record the lifetime and lazy resolution decisions.

### How to validate

- Smoke — Run `./bin/dev benchmark list` and check the generated host tests in CI.
- Expect — The list has ten metrics and omits call-site-inlining. Requests without behaviors call cached handlers directly. Both colliding requests with behaviors reach their own handlers.
- `./bin/dev build` passed with zero warnings and zero errors.
- `./bin/dev --capabilities` lists no files parameter for test. None of the changed files below has a standalone Jaribu guard.
- `host-dispatch-tests.cs` compiled. CI runs the xUnit tests.
- `type-switch-tests.cs` compiled. CI runs the xUnit tests.
- `unit-value-task-tests.cs` compiled. CI runs the xUnit tests.
- `dispatch-benchmarks.cs` compiled as part of the comparison project.
- `metric-benchmark.cs` compiled as part of the comparison project.
- `time-warp-handlers.cs` compiled as part of the comparison project.
- `./bin/dev benchmark list` passed with the expected ten metrics.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Fix pass for M1, M2 and M3

- Smoke — Run the colliding-name compilation and runtime tests in CI.
- Expect — Both private methods omit redundant null checks and each request reaches its own handler.
- `./bin/dev build` passed with zero warnings and zero errors.
- `type-switch-tests.cs` compiled. No `#if !JARIBU_MULTI` guard, so CI runs the xUnit tests.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Review disposition

- Clean after two rounds at effort 1 with the `general` reviewer.
- Final counts: three suggestions (M1, M2, M3) fixed, none open, none wontfix. No bugs or nits were raised.
- Records: `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
