# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7f17ba26661f4f51e93f15a171ddf069850adba0..b7ce1593d3e411f526be48c22e18e6f384e903e7
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:49

Violation. The stability check rejects ordinary samples, and one rejection aborts the whole `dev benchmark run`. Trigger (produced): a default run of a fast row on the dev machine. Targeted command, run to check whether the 20% limit rejects normal samples: `dotnet bin/Release/net11.0/timewarp-mediator-benchmarks-comparison.dll --metric <row>`, 12 times for each of the 11 rows, at load average 10 to 13 on 24 cores. 7 of 132 samples exited 1: interface-publish 3 of 12, interface-send-unit 2, object-send 1, scoped-publish 1. Examples: 9.690 and 12.380 ns, 20.367 and 16.026 ns. The slower batch is sometimes the first and sometimes the second, so these are not only cold starts. Impact: ReportedMetricBenchmark.MeasureAsync in TimeWarp.Nuru.DevCli throws on a non-zero exit, and DevBenchmarkRunner has no retry. A default run takes 66 samples (30 plus 3 warmup, two sides). At the pooled 5% rate about 3% of such runs would finish, and interface-publish would almost never finish. All samples taken so far are lost. The weekly smoke job can fail the same way. The recorded validation ran single `--metric` samples and no complete `dev benchmark run`, so it did not show this. Fix: keep the check, but retry inside the process. Time further batches up to a small fixed limit until two consecutive batches agree within the ratio, report the mean of that pair, and exit 1 only when no pair agrees within the limit. Describe the retry in the Design region, and say in the Benchmarks section of documentation/architecture.md that a sample that never settles stops the run. Recurrence: record in `### How to validate` one complete default `./bin/dev benchmark run interface-publish --base HEAD` that ends with a verdict, plus the existing unstable-sample smoke adapted to the retry.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13

Opportunity. The Design region still says `--base` must be the commit that added `--metric`, or a later commit. After this change that range includes commits with the old harness (100,000 calls, and `.AsTask()` in object-send). Trigger (produced): `dev benchmark run interface-send --base <any commit before this change>`, such as an earlier release tag. The runner builds each side's own harness, so the base side carries the old start cost. Impact: the run reports a false `win`. Task 058 measured 44.1 ns with the old loop and 21.7 ns with 5,000,000 calls for the same dispatch code. The task's own constraint says numbers from before and after cannot be compared, but the place that states the `--base` rule contradicts it. Fix: change the sentence to say that `--base` must be the commit that raised the metric host to 5,000,000 calls (task 062) or a later one, because an earlier tree runs a different harness and gives a false verdict. Recurrence: none needed beyond the corrected Design rule.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-mediator-benchmarks-comparison/global-usings.cs:15

Opportunity (deletion). `global using System.Text;` has no user left. Its only user in this project was the StringBuilder in the deleted aot-benchmark-runner.cs. A search of the project's .cs files for StringBuilder, Encoding and Rune finds nothing. Trigger (produced): this change's deletion. Impact: a leftover of the native build that the task asked to remove. Fix: delete the line. Recurrence: none needed.

## Reviewer summary

Round 1 review of task 062 at b7ce1593, effort 2, general axis. Every checklist item is present in the diff. That covers 5,000,000 iterations, the two-batch check, `object-send` without `.AsTask()`, the deleted native build with all its conditions, and the corrected MediatR, martinothamar and sample text. The implementer restatement copies the task checklist, so I found no misread.

Three findings are open.

M1 (bug): the new 20% check rejects ordinary samples, and one rejected sample aborts the whole `dev benchmark run`. I ran one targeted command to check this: the existing Release comparison executable with `--metric`, 12 times for each of the 11 rows. It rejected 7 of 132 samples, 3 of them among the 12 `interface-publish` samples. The machine load was about 10 to 13 on 24 cores. A default run takes 66 samples and the shared runner stops at the first failed one, so most default runs of the affected rows would end without a verdict.

M2 (suggestion): the comment on `--base` in the dev CLI still allows base commits from the old harness, which would give a false verdict.

M3 (nit): the `System.Text` global using has no user left after the deletion.

I did not run the build, the test suite or the audit. The implementer recorded a clean build, direct `--metric` smokes and a passing audit. No complete `dev benchmark run` is recorded, and that is the path M1 breaks. I edited no product or kitchen files. There is no final disposition yet because findings are open.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
