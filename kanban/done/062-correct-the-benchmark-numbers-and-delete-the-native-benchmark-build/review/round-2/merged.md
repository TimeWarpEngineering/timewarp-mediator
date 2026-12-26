# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b7ce1593d3e411f526be48c22e18e6f384e903e7..b596be09ccc780b4e3dd9f7591d49243f1517351
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:50

Violation, fixed in 57c2444e. The stability check rejected ordinary samples, and one rejection aborted the whole `dev benchmark run`. The host now times up to eight batches, reports the mean of the first consecutive pair within the 1.20 ratio, and exits 1 only when no pair agrees. The Design region and the Benchmarks section of documentation/architecture.md describe this. Targeted command, run to check whether ordinary samples are still rejected: `dotnet bin/Release/net11.0/timewarp-mediator-benchmarks-comparison.dll --metric <row>`, 15 times each for interface-publish, interface-send-unit, object-send and scoped-publish. 0 of 60 samples were rejected at load average about 20. work.md records a complete default `./bin/dev benchmark run interface-publish --base HEAD` that ended with a verdict, and an unstable-sample smoke that exits 1 after eight batches.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13

Opportunity, fixed in the round 2 delta. The Design region allowed `--base` commits that use the old harness, which gives a false verdict. It now says to use the commit that raised the metric host to 5,000,000 calls (task 062) or a later one, and why. documentation/architecture.md states the same rule.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-mediator-benchmarks-comparison/global-usings.cs:15

Opportunity (deletion), fixed in the round 2 delta. The unused `global using System.Text;` is deleted. A search of the project finds no StringBuilder, Encoding or Rune use, and the recorded build of the revised tree passed.

## Reviewer summary

Round 2 review of task 062 at b596be09, covering the changes since b7ce1593. All three round 1 findings are fixed, and I found no new ones. The disposition is clean.

M1: the metric host now times up to eight batches and reports the mean of the first consecutive pair within 20%. It exits 1 only when no pair agrees. I ran one targeted check to see whether ordinary samples are still rejected: the existing Release comparison executable with `--metric`, 15 times for each of the four rows that failed in round 1. All 60 samples passed at a load average of about 20, which is higher than in round 1. The implementer also recorded a complete default `dev benchmark run interface-publish --base HEAD` that ended with a verdict.

M2: the `--base` guidance in the dev CLI and in architecture.md now names the task 062 commit or a later one. M3: the unused `System.Text` import is gone.

I did not run the build, the tests or the audit. The implementer recorded a clean build, the smoke checks and a passing audit on the revised tree. I added the review disposition to `## Results` in work.md, left it unstaged, and edited no product files.

Follow-up: benchmark numbers from before this change cannot be compared with numbers after it.
