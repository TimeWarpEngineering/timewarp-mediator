## Goal (implementer restatement)

- Emit the chain step logic once.
- The generator repeats the same step code for every behavior chain.
- Emit one private generic type that resolves a service and applies the reuse rule. Each step then calls it.
- Decided by `dev benchmark run state-pipeline`, `architecture-send`, and the one-send-per-scope row from task 078.
- If they get slower, keep the current code and record why.
- It waits for task 074 because they edit the same files.
- Task 085 in the backlog deletes a branch in the same file. Do not run the two at the same time.
- Read task 058 repo-review/recommendations.md and repo-review/decisions.md and RR-emission-06 in repo-review/disposition.md first. Check each place against snapshot 202c76e8.

## Session

Tasks 074 and 078 are done and 085 is in the backlog. T23 and RR-emission-06 still apply at cc7a1d45. EmitChainStep repeats the identity check for each reference service.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T03:04:03Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 24ff91a5-e91b-4a6b-85c8-8d6769e2c3ea, max-turns 80, artifacts verdict.json, disposition.md — 2026-12-26T03:05:58Z

## Results

Each dispatcher with behavior chains now emits one private ChainStep<T> struct. Reference steps keep a typed field and switch the volatile delegate to the cached method only after resolving the same instance twice. Value steps call the static resolver on every invocation. The compilation test checks that the behavior and handler share one identity check.

### Review disposition

- Rounds: 1. Effort 1, roster `general`, reviewer claude-opus-5-6, reviewed commit 5c0606c1.
- Final counts: bug 0, suggestion 0, nit 1 (wontfix). Open 0.
- Disposition: `accepted-exceptions`. M1: the Design region of `mediator-emitter.chain.cs` does not say why `ChainStep<T>.Cached` needs no `volatile` or why it stores `T` directly. Comment only; the reasons are in Notes below.
- The reviewer ran no gate, test or benchmark. `chain-lifetime-tests.cs` was compiled but not run before review, so CI is its first run.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

- Smoke with `./bin/dev build`. Expect a clean build. Passed with zero warnings and errors.
- `tests/timewarp-mediator-generators-compilation-tests/chain-lifetime-tests.cs` compiled. This xUnit file has no `#if !JARIBU_MULTI` guard, so CI runs it. Expect one reuse check for two steps, lazy construction and independent scope lifetimes.
- Smoke with `./bin/dev benchmark run state-pipeline --base HEAD` on the candidate against cc7a1d45. Expect no regression. Median 104.693 to 103.551 ns, noise (±5.1%).
- `./bin/dev benchmark run architecture-send --base HEAD` measured 86.240 to 85.747 ns, noise (±6.4%).
- `./bin/dev benchmark run one-send-per-scope --base HEAD` measured 642.851 to 646.641 ns, noise (+0.59% within ±11.6%).
- For a committed checkout use `--base cc7a1d45` on all three rows. Each comparison used 30 samples per side after three warmups.

- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Notes

The first implementation used a volatile object field and cast on cached calls. State-pipeline regressed from 96.414 to 101.952 ns (+5.74% outside ±3.5%). The retained implementation stores T directly. Only reference services use that field. The volatile Next delegate publishes the cached path.

## Review

- Round 1: Done
