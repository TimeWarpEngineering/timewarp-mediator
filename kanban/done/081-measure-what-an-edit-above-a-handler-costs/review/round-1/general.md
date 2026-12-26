# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 9471c37e7c87a455decb62d3bc471577ff5d2eee..880baa54fbc48f7f27ebc3daaf41f9570bb96b17
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/type-model.cs:5

Opportunity. The task's outcome is a design decision (keep Location in TypeModel equality because the measured cost is small), but no Design region records it. Trigger (produced): the next reader or repository review sees Location at type-model.cs:46, as RR-discovery-08 did, and raises the same question. type-model.cs is not touched by this branch, so its history does not lead to task 081. The Design region of incremental-generator-tests.cs (lines 5-9) also explains only Cached and Modified, not the new case where Model runs and returns Unchanged. Impact: the reason for the tradeoff can be found only in the kanban folder, and the measurement may be repeated. Fix: add one or two lines to the type-model.cs Design region saying that Location is part of equality on purpose, so an edit above a handler re-runs Model, which took a few milliseconds (median) in the 91-request host (task 081), and Sources stays Cached. Add one line to the test's Design region saying that a line above a handler shifts its span, so HostCandidates is Modified, Model runs and compares equal (Unchanged), and Sources stays Cached. Comments only; no behavior change. Recurrence: the new test already pins the behavior.

## Reviewer notes

Reviewed the full diff (one new test plus the kanban files), the pipeline in mediator-generator.cs, the location types in mediator-model.cs and type-model.cs, and the originating T25 and RR-discovery-08 text from task 058. The test's expected step reasons follow from the pipeline: the shifted span makes the host facts unequal, the model step runs and returns equal sources and diagnostics, and the sources step is then skipped. The assertions are exact (a single output per step), and the insertion point exists in HostSource. If locations were later taken out of the facts, the HostCandidates assertion would fail, so the test does pin the current behavior. The measurement covers what the task asked for: the Model step, the 91-request host, and a one-line edit above a handler. It states its limits, including that it does not measure end-to-end editor latency. Not moving locations is consistent with the task's condition that they move only if the time matters. The recorded build, test and audit results cover the change. The restatement matches the task. No bugs found. One open suggestion (M1): record the decision and its reason in the Design regions.
