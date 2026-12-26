# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b7ce1593d3e411f526be48c22e18e6f384e903e7..b596be09ccc780b4e3dd9f7591d49243f1517351
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:50

Violation, fixed in 57c2444e. The stability check rejected ordinary samples, and one rejection aborted the whole `dev benchmark run`. The host now times up to eight batches, reports the mean of the first consecutive pair within the 1.20 ratio, and exits 1 only when no pair agrees. The Design region and the Benchmarks section of documentation/architecture.md describe this. Targeted command, run to check whether ordinary samples are still rejected: `dotnet bin/Release/net11.0/timewarp-mediator-benchmarks-comparison.dll --metric <row>`, 15 times each for interface-publish, interface-send-unit, object-send and scoped-publish. 0 of 60 samples were rejected at load average about 20. work.md records a complete default `./bin/dev benchmark run interface-publish --base HEAD` that ended with a verdict, and an unstable-sample smoke that exits 1 after eight batches.

### M2 — Severity: suggestion — Status: fixed

- Location: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13

Opportunity, fixed in the round 2 delta. The Design region allowed `--base` commits that use the old harness, which gives a false verdict. It now says to use the commit that raised the metric host to 5,000,000 calls (task 062) or a later one, and why. documentation/architecture.md states the same rule.

### M3 — Severity: nit — Status: fixed

- Location: tests/timewarp-mediator-benchmarks-comparison/global-usings.cs:15

Opportunity (deletion), fixed in the round 2 delta. The unused `global using System.Text;` is deleted. A search of the project finds no StringBuilder, Encoding or Rune use, and the recorded build of the revised tree passed.

## Reviewer notes

Reviewed the changes from b7ce1593 to b596be09 in metric-benchmark.cs, global-usings.cs, mediator-benchmarks.cs and architecture.md, plus the updated Results record.

The retry loop is correct. It makes at most eight measurements and compares each new batch with the one before it. It prints exactly one `ns=` line on success, and on failure it prints none and exits 1 with a diagnostic that names the last pair. The same rule applies to the base side and the working-tree side, so it does not favour either one. The Design region and architecture.md match the code.

The corrected `--base` guidance agrees with the task's constraint that numbers from before and after cannot be compared. The import deletion leaves no user behind.

The implementer restatement matches the task, so there is no misread to record. The recorded validation covers the revised tree, including the complete default benchmark run that round 1 asked for. No new findings.
