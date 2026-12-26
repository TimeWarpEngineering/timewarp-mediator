# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 70585954440fa2087bd70e50f33d175f2334d232..a6d45e7483ad2ef00b62c79779abd76d8dbe2497
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:67

Opportunity. The comparison test does not cover two rules that each graph implements separately, so drift in them would still pass. (1) Referenced member assemblies: CompareGraphs builds every compilation from GetBaseReferences() only, and no fixture references a [assembly: MediatorAssembly] library. The membership assertion therefore only compares the host name with itself. The generator reads references through its own path (ReferencedAssemblyCandidates.Read, with a scratch compilation), while the analyzer uses Membership.TryCreate and walks the host compilation. (2) Handlers inherited from a concrete base: IsBoundByBaseHandler (message-graph-builder.handlers.cs) and BoundByBase (candidate-graph.handlers.cs) are separate copies. The only derived-handler shape, DerivedHandler, has an abstract base, which both copies skip. The kitchen Notes name inheritance as part of the remaining overlap. Trigger (produced): someone edits one copy of either rule; hosts with referenced member libraries are a supported setup that this test project already compiles elsewhere. Impact: the analyzer and the emitted dispatcher can disagree while this test stays green, which is the gap the task set out to close. Fix: let CompareGraphs take extra MetadataReferences. Add one case with a HostCompiler.CompileLibrary member assembly that holds a request, a handler and a scoped notification, plus an unmarked library that must stay out of both graphs. Add one case where a concrete handler derives from another concrete handler for the same request, expecting one binding and no TWM002. A derived handler with a different response, expecting TWM002 on both sides, is a cheap third case. Found by reading; no command was run. Recurrence: these fixtures are the check.

### M2 — Severity: nit — Status: open

- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:59

Opportunity. The file's context regions do not describe the new job. Purpose still says only that each shape compiles and binds the manifest's handlers, and Design does not say that two message graphs are kept on purpose and compared here. The reason for calling the builder directly is in a loose comment above CompareGraphs, and the tw-agent-context-regions rule allows comments only in Purpose, Design and Open Questions. Trigger (produced): a reader opens this file to learn why two graphs exist or what guards them. Impact: the decision this task made is recorded only in the kitchen. Fix: extend Purpose to cover the analyzer and generator comparison. Move the comment at lines 59-60 into Design, and add one sentence there saying both graphs are kept and a rule change in either needs a fixture here. Recurrence: TWA0053 reports loose comments once the repository turns it on.

## Reviewer notes

Reviewed the three-commit diff (shape-matrix-tests.cs, the compilation-tests csproj alias, and the task kitchen) against the task, the goal restatement, and the source review finding RR-discovery-05. Read both graph implementations in full: MessageGraphBuilder and Membership on the analyzer side; CandidateGraph, CandidateExtractor and ReferencedAssemblyCandidates on the generator side.

The choice to keep both graphs is allowed by the task and argued in the Notes. The analyzer needs symbols for its send and publish checks and must run after other generators, while the generator works from cached facts and emits source.

The test is built correctly. The extern alias picks the analyzer's Membership types instead of the copy linked into the generator. Both sides receive the same input compilation. The negative fixture pins TWM001, TWM002 and TWM003, so an empty result on both sides cannot pass there. No existing assertion was weakened.

The gap is fixture coverage (M1): no referenced member assembly and no concrete base handler, although each builder has its own code for both. M2 is about the file's context regions. No behavior defect was found in product code, which this change does not touch. The recorded results cover the build, the ShapeMatrixTests class and the audit.
