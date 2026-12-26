# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c02efbe0c370762e1137de39053d5ad159c972b9..1cca53fb12de402dfd371087b51d2f73cd46e879
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:4

Opportunity. The Purpose region lists the kinds of rows in this file but omits the two new ones, and the Design region does not say why the per-scope row exists. Trigger (produced): this change adds the rows without updating the regions. Impact: a reader has to go to RR-emission-11 in task 058 to learn that a chain step switches to its reused instance on the second call, so state-pipeline times the reused path and one-send-per-scope times the first send plus scope creation and disposal. Fix: add both rows to Purpose and one Design sentence with that reason. Recurrence: none needed. Wontfix rationale: comment only; the row names and the dev benchmark list descriptions already say what each row measures, and task 079 can add the sentence when it uses the row.

## Reviewer summary

Round 1 review of task 078 at 1cca53fb: approved, with one nit recorded as wontfix and nothing open.

The change adds the two rows the task asked for and leaves the emission alone. `many-requests` sends the last of 100 requests, and `one-send-per-scope` does one send in a new DI scope through the three-behavior chain. The implementer's restatement matches the task, so there is no misread.

I read the diff and the generated code from the implementer's build. Request100 is the last case (r99) of the `Send<TResponse>` switch. The 100 requests sit in their own scope, so the dispatchers the existing rows use have no extra cases. The per-scope row builds a new chain each time, so it never reaches the cached steps. That is the cost finding RR-emission-11 wanted measured.

I ran one targeted check, because in task 062 the stability limit rejected ordinary samples. I ran the existing Release comparison binary with `--metric <row>`, 8 times per row, at load average 28 to 41. All 16 samples of the new rows settled and exited 0. `many-requests` gave 88 to 119 ns and `one-send-per-scope` gave 786 to 1028 ns. Those numbers come from a busy machine, so do not use them as a baseline.

I did not run the build, tests or audit. The implementer recorded a clean build, a passing audit and smokes of both rows. No `./bin/dev test` run is recorded. No test project covers the benchmark host and no shipped code changed, so I did not raise a finding; CI still needs to be green before merge. No complete `dev benchmark run` of the new rows is recorded either. It needs a base commit that already contains them, so it can only be compared against this commit or a later one.

I wrote the review disposition into `work.md` and `review/disposition.md`, both unstaged.
