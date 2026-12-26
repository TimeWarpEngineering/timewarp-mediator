## Goal (implementer restatement)

Correct the benchmark numbers and delete the native benchmark build
- Raise `Iterations` to 5,000,000 and correct the Design region (`metric-benchmark.cs:14-30`).
- Add the check from RR-hosts-01: time the loop twice in one process, and fail when the results differ too much.
- Return the `ValueTask<object?>` from the `object-send` row, without `.AsTask()`.
- Delete `aot-benchmark-runner.cs`, its project settings, every `BENCHMARK_AOT` condition, and the sentence at `agent.md:71`.
- Correct the MediatR version, the martinothamar lifetime, and the sample list at `agent.md:77`.
- **Watch for:** numbers from before and after this change cannot be compared. The harness itself changes.

## Session

2026-12-26. Checked task 058’s T3 findings against the claimed benchmark host.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T00:49:15Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 54aae147-fb9c-424b-bacf-f82efc761d59, max-turns 120, artifacts verdict.json — 2026-12-26T00:54:47Z
- Fix pass 2 addressed M1 by allowing eight batches, enough for four disjoint pairs while checking all seven adjacent pairs. M2 corrected the CLI base guidance and M3 removed the unused System.Text import.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:00:06Z

## Results

The metric host times five million calls per batch and averages the first consecutive pair within 20% of each other. A transient interruption can now pass without losing the run. If no pair agrees within eight batches, the host stops the run without a verdict. Object send now returns its ValueTask directly. Removed the separate native benchmark build and corrected the comparison and sample documentation. Establish a fresh baseline before comparing results because the harness changed.

### How to validate

- `./bin/dev build` passed with zero warnings and errors on both the initial and revised builds.
- No standalone Jaribu tests changed. The benchmark sources have no `#if !JARIBU_MULTI` guard. The following smoke checks used the Release comparison executable.
- Smoke with `--metric interface-send` and `--metric object-send`. Expect one positive `ns=` line each and exit 0. Both passed (22.34 and 31.32 ns per call in these samples).
- Smoke with `--metric unknown`. Expect exit 1 and an unknown-row diagnostic. Passed.
- Smoke with `--metric state-pipeline`. Send SIGSTOP 1.65 seconds after launch and SIGCONT two seconds later. Expect recovery after a single interruption. Passed with exit 0 and 100.259 ns per call.
- Repeat on the same row with four 0.6-second stops starting at 1.55 seconds, allowing one second of execution between stops. Adjust for local batch duration to interrupt alternating batches. Expect exit 1 after eight batches and no metric. Passed with the final pair at 217.450 and 95.437 ns per call.
- Smoke with `./bin/dev benchmark run interface-publish --base HEAD` at 57c2444e. Expect a verdict after three warmup and 30 measured rounds per side. Passed with `noise`, medians 10.2106 and 10.2954 ns per call and ratio 1.0083.
- Smoke with `--list flat`. Expect BenchmarkDotNet to list object send, both martinothamar rows and MediatR. Passed.
- `ganda repo audit --fix` passed all 46 checks with zero warnings on the revised product tree. The initial pass had 45 passes and one warning about task 060.

### Review disposition

Clean after two rounds with one general reviewer (effort 2, then effort 1). Final counts: 0 open, 3 fixed (1 bug, 1 suggestion, 1 nit), 0 wontfix. Round 2 sampled the four rows that round 1 had rejected, 15 times each, and all 60 samples passed. See `review/review-framework.md`, `review/round-1/`, and `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
