# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 168d8b60e0d5e49551be6fc3681afd3b774f756f..e40c5a391bf6acee76aefcaec048f3fd7b3873d5
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-mediator-analyzers/handler-type-name.cs:143

Violation of a stated contract, now fixed. TryResolve looked only in request.ContainingAssembly, so a handler the host generates for a library's request was a false TWM012. Fix in 48a1dda0: TryResolve takes the compilation and looks in request.ContainingAssembly, then compilation.Assembly. Both callers pass the compilation, and unrelated references are still ignored. Recurrence: DeclaredHandler_ForLibraryRequest_CanBeGeneratedInTheHost puts the request in a referenced library, emits the handler from a second generator, and asserts no TWM012 and no errors with the analyzer running. Checked by reading the code and the test, not by running it.

### M2 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-symbols.cs:6

Opportunity, now fixed. The Design sentence about the IRequest<T> response described code that had left request-pattern.templates.cs. Fix in 48a1dda0: the sentence is in a new Design region in request-symbols.cs, beside TryGetResponse, and is gone from request-pattern.templates.cs.

### M3 — Severity: nit — Status: fixed

- Location: kanban/in-progress/076-share-the-declared-handler-helpers-and-fix-the-handler-lookup/work.md:37

Opportunity. The recorded results did not cover the fix pass. Trigger: work.md still said 34 tests passed, which is the round 1 count; the same filter selects 35 after the new test. The fix pass also replaced the Review heading with a broken '#- M1' line. Impact: a reader could not tell that the fix had been tested. Fix, made by this reviewer in the kitchen: added the results from the implementer's oracle log (clean build, 25 targeted tests passed, audit passed 45 checks), marked the 34-test line as round 1, and restored the Review section with the disposition. Recurrence: none proposed.

## Reviewer notes

Reviewed the fix delta 168d8b60..e40c5a39 against M1, M2, the task and the goal restatement. Read TryResolve and both callers, the generator's extraction of referenced assemblies, the shared request-symbols.cs, the HostCompiler test helper, the new compilation test and the TWM012 documentation. The fallback order is right: the request's assembly wins, the host is second, and other references are never consulted. When the request is in the host, both lookups hit the same assembly, so behavior does not change. For referenced libraries the generator reads a scratch compilation without host source, so it still emits the declared name, and the analyzer checks the final compilation that contains the generated handler. A same-named host type that does not handle the request still gets the TWM012 'not a handler' report. The new test runs the generator and the analyzer, so it would have caught M1. No new code defects found. The only new finding was the stale results record (M3), corrected in work.md.
