# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d88ba46fad3b179d15bd65413653b3f77efca0df..2ce4860f033b43b201b42362ba5aa7a4a02608b3
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-mediator-generators/candidate-graph.cs:6

Opportunity. Four generator comments described analyzer behavior that this task deleted. Fixed in 9fa559e7: candidate-graph.cs limits the shared decisions to assembly order, request handler order, inherited interfaces and one binding per request, and says only the generator closes behaviors. candidate-extractor.cs gives the type-parameter constraint reason without the symbol walk, which matches CanConstruct in candidate-graph.behaviors.cs, and says the attribute index preserves source order. emission-graph.cs no longer claims the same shape as MessageGraph.

### M2 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/message-graph-builder.symbols.cs:5

Opportunity. The Design text for two rules still in force had been deleted. Fixed in 9fa559e7: message-graph-builder.symbols.cs has a Design region saying diagnostic locations must belong to this compilation's syntax trees, and the Design region of candidate-graph.cs says only IRequestHandler<T> uses void dispatch and why an explicit IRequestHandler<T, Unit> does not.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/message-graph-builder.cs:107

Opportunity. The trimmed walk still computed values nothing reads. Fixed in 9fa559e7: UnitTypeName, the unit lookup and the unitType parameter are gone, and a void match has a null ResponseType that skips the response access check. The notification handler sort and the OrderBy before requestBindings are deleted. The handlersByRequest list sort stays because TWM002 reads handlerList[1] and prints the names.

## Reviewer notes

Reviewed the fix delta 9fa559e7 against M1, M2 and M3, and scanned it for new defects. All three are fixed.

Void matches: ResponseType is now nullable, and its only reader checks for null first. The old check tested the public Unit type or the request type, which is already checked, so no handler is newly accepted or dropped.

Order: GetConcreteMismatch looks up by symbol equality and requests are unique dictionary keys. GetAbstractMismatch and AnalyzePublish collect scope names in a SortedSet and return early on any match. Removing the two sorts therefore changes neither the result nor the message text. Only the order in which TWM003 diagnostics are reported can change.

Comments: the new Design text matches the code in CanConstruct, ReadParameters and the location helpers.

The restated goal still matches the task, so there is no misread to record. The Results section covers the fix pass with a clean build and a passing audit, and says plainly that the project tests are CI-only.
