# Correct the benchmark numbers and delete the native benchmark build

## Description

`dev benchmark run` understates changes to fast rows, so a slowdown or a gain can go unseen. The separate native benchmark build is not needed.

## Checklist

- [ ] Raise `Iterations` to 5,000,000 and correct the Design region (`metric-benchmark.cs:14-30`).
- [ ] Add the check from RR-hosts-01: time the loop twice in one process, and fail when the results differ too much.
- [ ] Return the `ValueTask<object?>` from the `object-send` row, without `.AsTask()`.
- [ ] Delete `aot-benchmark-runner.cs`, its project settings, every `BENCHMARK_AOT` condition, and the sentence at `agent.md:71`.
- [ ] Correct the MediatR version, the martinothamar lifetime, and the sample list at `agent.md:77`.

## Constraints

- **Watch for:** numbers from before and after this change cannot be compared. The harness itself changes.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T3 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-hosts-01, RR-hosts-02, RR-hosts-03, RR-hosts-07 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
