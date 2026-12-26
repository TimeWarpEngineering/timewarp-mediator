# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 9471c37e7c87a455decb62d3bc471577ff5d2eee..880baa54fbc48f7f27ebc3daaf41f9570bb96b17
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-mediator-generators/type-model.cs:5

Opportunity. The task's outcome is a design decision (keep Location in TypeModel equality because the measured cost is small), but no Design region records it. Trigger (produced): the next reader or repository review sees Location at type-model.cs:46, as RR-discovery-08 did, and raises the same question. type-model.cs is not touched by this branch, so its history does not lead to task 081. The Design region of incremental-generator-tests.cs (lines 5-9) also explains only Cached and Modified, not the new case where Model runs and returns Unchanged. Impact: the reason for the tradeoff can be found only in the kanban folder, and the measurement may be repeated. Fix: add one or two lines to the type-model.cs Design region saying that Location is part of equality on purpose, so an edit above a handler re-runs Model, which took a few milliseconds (median) in the 91-request host (task 081), and Sources stays Cached. Add one line to the test's Design region saying that a line above a handler shifts its span, so HostCandidates is Modified, Model runs and compares equal (Unchanged), and Sources stays Cached. Comments only; no behavior change. Recurrence: the new test already pins the behavior.

## Reviewer summary

Round 1 review of task 081 at 880baa54. The change adds one incrementality test and records a measurement; no generator code changed. The test is correct by reading: it inserts a line above PingHandler in the same tree and checks that HostCandidates is Modified, ReferencedAssemblies is Cached, Model is Unchanged, Sources is Cached, and the generated text is identical. The recorded Model time for the 91-request architecture host is 2.13 ms median with tiered compilation off and 7.23 ms median in the default runtime, which supports leaving locations in equality. The implementer's restatement matches the task, so there is no misread.

One suggestion is open (M1): the decision to keep locations in equality, and the reason, are recorded only in the kanban folder and not in the code that raised the question. The fix is a few comment lines.

I ran no build, tests or audit. I relied on the recorded results: build clean, six of six incremental tests passed, audit 46 of 46. The timing probe was not committed, so I could not check the numbers independently; the method is described in work.md. I added a short Review note to Results in work.md, with the disposition pending the fix pass.

## Reviewer detail

fix pass needed for open findings M1
