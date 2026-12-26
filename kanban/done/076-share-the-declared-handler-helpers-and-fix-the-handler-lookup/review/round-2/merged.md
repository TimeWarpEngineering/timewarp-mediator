# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 168d8b60e0d5e49551be6fc3681afd3b774f756f..e40c5a391bf6acee76aefcaec048f3fd7b3873d5
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-analyzers/handler-type-name.cs:143

Violation of a stated contract, now fixed. TryResolve looked only in request.ContainingAssembly, so a handler the host generates for a library's request was a false TWM012. Fix in 48a1dda0: TryResolve takes the compilation and looks in request.ContainingAssembly, then compilation.Assembly. Both callers pass the compilation, and unrelated references are still ignored. Recurrence: DeclaredHandler_ForLibraryRequest_CanBeGeneratedInTheHost puts the request in a referenced library, emits the handler from a second generator, and asserts no TWM012 and no errors with the analyzer running. Checked by reading the code and the test, not by running it.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-analyzers/request-symbols.cs:6

Opportunity, now fixed. The Design sentence about the IRequest<T> response described code that had left request-pattern.templates.cs. Fix in 48a1dda0: the sentence is in a new Design region in request-symbols.cs, beside TryGetResponse, and is gone from request-pattern.templates.cs.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: kanban/in-progress/076-share-the-declared-handler-helpers-and-fix-the-handler-lookup/work.md:37

Opportunity. The recorded results did not cover the fix pass. Trigger: work.md still said 34 tests passed, which is the round 1 count; the same filter selects 35 after the new test. The fix pass also replaced the Review heading with a broken '#- M1' line. Impact: a reader could not tell that the fix had been tested. Fix, made by this reviewer in the kitchen: added the results from the implementer's oracle log (clean build, 25 targeted tests passed, audit passed 45 checks), marked the 34-test line as round 1, and restored the Review section with the disposition. Recurrence: none proposed.

## Reviewer summary

Round 2 review of task 076 at e40c5a39: no findings are open, so the disposition is clean.

M1 is fixed. The declared-handler lookup now checks the request's own assembly and then the host, in both the analyzer and the generator. It does not go back to the compilation-wide lookup, so two references that define the same names still resolve correctly. A new compilation test covers a library request whose handler is generated in the host. It runs the analyzer and asserts no TWM012 and no compile errors.

M2 is fixed. The response rule moved to the Design region of request-symbols.cs, next to the code it describes.

M3 (nit) is new and already fixed. The fix pass did not put its own test results in work.md, and it left a broken line where the review heading had been. The 34-test count there was from round 1, before the new test existed. I corrected work.md using the implementer's oracle log, which reports a clean build, 25 passing targeted tests and a passing audit.

The goal restatement matches the task, so there is no misread to record. I ran no build, tests or audit; those results are the implementer's. The log does not name the 25 tests, and no run of timewarp-mediator-analyzers-tests is recorded, so CI has to cover that project. The branch was 13 commits behind master when I checked, with no fetch. My only edit was to work.md, left unstaged for the host.
