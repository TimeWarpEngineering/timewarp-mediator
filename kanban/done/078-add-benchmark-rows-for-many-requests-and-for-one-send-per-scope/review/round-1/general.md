# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c02efbe0c370762e1137de39053d5ad159c972b9..1cca53fb12de402dfd371087b51d2f73cd46e879
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:4

Opportunity. The Purpose region lists the kinds of rows in this file but omits the two new ones, and the Design region does not say why the per-scope row exists. Trigger (produced): this change adds the rows without updating the regions. Impact: a reader has to go to RR-emission-11 in task 058 to learn that a chain step switches to its reused instance on the second call, so state-pipeline times the reused path and one-send-per-scope times the first send plus scope creation and disposal. Fix: add both rows to Purpose and one Design sentence with that reason. Recurrence: none needed. Wontfix rationale: comment only; the row names and the dev benchmark list descriptions already say what each row measures, and task 079 can add the sentence when it uses the row.

## Reviewer notes

Reviewed the full diff against the task, the implementer restatement, recommendation T22 and finding RR-emission-11 from task 058, plus the generated sender, chain and registration code.

Correctness: all 100 request and handler pairs are present and matched. Request100 is the last case in the generated typed switch, and the call goes through ISender<ManyRequests>, so it takes that switch and not the concrete overload. The separate scope keeps the new requests out of the dispatchers used by existing rows. The per-scope row creates a scope, resolves the sender, awaits the send and disposes the scope, so every call builds a new chain. The request objects are reused, so they add no allocation. The metric names match between the dev CLI list and the metric host.

Targeted command: `dotnet tests/timewarp-mediator-benchmarks-comparison/bin/Release/net11.0/timewarp-mediator-benchmarks-comparison.dll --metric <row>`, 8 runs each of many-requests, one-send-per-scope, interface-send and state-pipeline. Reason: a sample that never settles aborts a whole `dev benchmark run`, and the per-scope row allocates much more than the others. All 32 runs exited 0. The shared runner's benchmark class has no per-sample timeout that the slower row could hit.

Record: build, audit, row listing and both smokes are recorded and cover the change. A `dev test` run is not recorded, but no test project covers this host.

Conclusion: no bugs or suggestions. One comment-only nit, M1, is wontfix.
