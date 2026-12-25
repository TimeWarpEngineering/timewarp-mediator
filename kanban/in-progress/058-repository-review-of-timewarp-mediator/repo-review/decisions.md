# Decisions

Steven's answers and decisions on this review, from 2026-12-25. A recommendation without a row is not decided yet. An accepted answer files no task and approves no paid review run.

## Answers to the owner questions

The questions are in `recommendations.md`, "Questions for the owner". Steven accepted every suggestion:

1. **T5:** `Publish` always returns a faulted task.
2. **T7:** a `Publish` through the wrong pipeline is not silent. Report it in a generator host.
3. **T11:** `TimeWarpMediatorGenerator=false` may stop emission.
4. **T11:** write down the rule that both packages have the same version. Add a check only if a mismatch happens.
5. **T14:** delete the typed manifest members.
6. **T21:** drop the interceptor prototype.
7. **T24:** drop support for hosts that declare their own runtime types.
8. **T27:** remove IL2026 and IL3050 from the hidden warnings first and see what is reported.

`RR-tooling-07` is still open. It needs a CI run that a person starts.

## Recommendations

| Recommendation | Decision | Date |
|----------------|----------|------|
| T1 | `RR-tooling-01` filed as task 060. `RR-tooling-03` is settled: task 059 switched off Dependabot's NuGet updates | 2026-12-25 |
