# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 70585954440fa2087bd70e50f33d175f2334d232..a6d45e7483ad2ef00b62c79779abd76d8dbe2497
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
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:67

Opportunity. The comparison test does not cover two rules that each graph implements separately, so drift in them would still pass. (1) Referenced member assemblies: CompareGraphs builds every compilation from GetBaseReferences() only, and no fixture references a [assembly: MediatorAssembly] library. The membership assertion therefore only compares the host name with itself. The generator reads references through its own path (ReferencedAssemblyCandidates.Read, with a scratch compilation), while the analyzer uses Membership.TryCreate and walks the host compilation. (2) Handlers inherited from a concrete base: IsBoundByBaseHandler (message-graph-builder.handlers.cs) and BoundByBase (candidate-graph.handlers.cs) are separate copies. The only derived-handler shape, DerivedHandler, has an abstract base, which both copies skip. The kitchen Notes name inheritance as part of the remaining overlap. Trigger (produced): someone edits one copy of either rule; hosts with referenced member libraries are a supported setup that this test project already compiles elsewhere. Impact: the analyzer and the emitted dispatcher can disagree while this test stays green, which is the gap the task set out to close. Fix: let CompareGraphs take extra MetadataReferences. Add one case with a HostCompiler.CompileLibrary member assembly that holds a request, a handler and a scoped notification, plus an unmarked library that must stay out of both graphs. Add one case where a concrete handler derives from another concrete handler for the same request, expecting one binding and no TWM002. A derived handler with a different response, expecting TWM002 on both sides, is a cheap third case. Found by reading; no command was run. Recurrence: these fixtures are the check.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:59

Opportunity. The file's context regions do not describe the new job. Purpose still says only that each shape compiles and binds the manifest's handlers, and Design does not say that two message graphs are kept on purpose and compared here. The reason for calling the builder directly is in a loose comment above CompareGraphs, and the tw-agent-context-regions rule allows comments only in Purpose, Design and Open Questions. Trigger (produced): a reader opens this file to learn why two graphs exist or what guards them. Impact: the decision this task made is recorded only in the kitchen. Fix: extend Purpose to cover the analyzer and generator comparison. Move the comment at lines 59-60 into Design, and add one sentence there saying both graphs are kept and a rule change in either needs a fixture here. Recurrence: TWA0053 reports loose comments once the repository turns it on.

## Reviewer summary

Round 1 review of task 077 at a6d45e74. The change keeps both message graphs and adds a test that runs the analyzer's symbol walk and the generator on one compilation, then compares members, request scopes, notification scopes, and TWM001 to TWM003. That is the second option the task allows. The kitchen Notes compare it with sharing the generator's graph, and the goal restatement matches the task, so there is no misread to record.

The comparison code is sound: both sides get the same input compilation, and diagnostics are compared by id, location and message. I found no actual drift between the two builders.

Two findings are open. M1 (suggestion): the fixtures skip two rules that are written separately in each builder, referenced member assemblies and handlers inherited from a concrete base. With only one assembly in every fixture, the membership assertion can only ever compare the host with itself. M2 (nit): the test file's Purpose and Design regions do not describe the new comparison, and its rationale sits in a loose comment.

I ran no build, tests or audit, and no targeted command. I relied on the recorded results: build clean, ShapeMatrixTests 21/21, audit 46 checks passed. The record covers the ShapeMatrixTests class only, not the full suite, which is left to CI.

Follow-up: task 087 expects this task to decide where the behavior constraint rules live. The Notes leave that to 087, which is reasonable because the analyzer no longer holds a copy of those rules.

## Reviewer detail

fix pass needed for open findings M1, M2
