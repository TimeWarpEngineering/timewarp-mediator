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
| T2 | Filed as task 061 | 2026-12-25 |
| T3 | Filed as task 062 | 2026-12-25 |
| T4 | Filed as task 063 | 2026-12-25 |
| T5 | Filed as task 064 | 2026-12-25 |
| T6 | Filed as task 065 | 2026-12-25 |
| T7 | Filed as task 066 | 2026-12-25 |
| T8 | Filed as task 067 | 2026-12-25 |
| T9 | Filed as task 068 | 2026-12-25 |
| T10 | Filed as task 070 | 2026-12-25 |
| T11 | Filed as task 071 | 2026-12-25 |
| T12 | Filed as task 069 | 2026-12-25 |
| T13 | Filed as task 072 | 2026-12-25 |
| T14 | Filed as task 074 | 2026-12-25 |
| T15 | Filed as task 075 | 2026-12-25 |
| T16 | Filed as task 085 in the backlog | 2026-12-25 |
| T17 | Filed as task 086 in the backlog | 2026-12-25 |
| T18 | Filed as task 076 | 2026-12-25 |
| T19 | Filed as task 077 | 2026-12-25 |
| T20 | Filed as task 087 in the backlog | 2026-12-25 |
| T21 | Filed as task 073 | 2026-12-25 |
| T22 | Filed as task 078 | 2026-12-25 |
| T23 | Filed as task 079 | 2026-12-25 |
| T24 | Filed as task 080 | 2026-12-25 |
| T25 | Filed as task 081 | 2026-12-25 |
| T26 | Filed as task 082 | 2026-12-25 |
| T27 | Filed as task 083 | 2026-12-25 |
| T28 | Filed as task 084. The Nuru part is timewarp-nuru task 644 | 2026-12-25 |

Every recommendation is filed. T16, T17 and T20 are in the backlog because no repository of ours has code that hits those bugs. The dependencies follow the review, with more added for tasks that edit the same files. Two were left out: T19 and T24 do not wait for T17, and T23 does not wait for T16.
