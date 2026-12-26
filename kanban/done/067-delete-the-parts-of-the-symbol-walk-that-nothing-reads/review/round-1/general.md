# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c02efbe0c370762e1137de39053d5ad159c972b9..d88ba46fad3b179d15bd65413653b3f77efca0df
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/candidate-graph.cs:6

Opportunity. Four generator comments describe analyzer behavior that this change deleted. Trigger (produced): read these regions at HEAD. (1) candidate-graph.cs:6-8 says "Same decisions as MessageGraphBuilder: ... behaviors closed by constraint", but the builder no longer closes behaviors. (2) candidate-extractor.cs:15-16 justifies the unsatisfiable type-parameter constraint with "the symbol walk compares the concrete argument to that type parameter and rejects the close", and that code is gone. (3) candidate-extractor.cs:120 says the attribute index is "the source order the symbol walk uses", but the walk no longer reads behavior attributes. (4) emission-graph.cs:2 says "Same shape as the analyzer's MessageGraph", but MessageGraph no longer has response, handler, unit or behavior members. Impact: Design regions count as intent evidence. Tasks 077, 086 and 087 work on exactly these rules and would look for a second copy that does not exist. Fix: state each rule as the generator's own. In (1), limit the shared decisions to assembly order, handler order, one binding per request and inherited interfaces, and say behavior closing lives only here. In (2), give the reason without the symbol walk. In (3), say it is source order. In (4), drop the second sentence. Recurrence: when deleting a type or method, search the linked project for comments that name it; this diff already did that for Sanitize in member-names.cs.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-mediator-analyzers/message-graph-builder.symbols.cs:1

Opportunity. The Design text for two rules still in force was deleted along with the obsolete text. Trigger (produced): compare the old Design regions of message-graph-builder.cs and message-graph-builder.constraints.cs with HEAD. (1) Diagnostic locations are limited to this compilation's syntax trees, because an analyzer may not report into another project's source. GetSourceLocation and GetAttributeLocation still depend on this, but symbols.cs has no Design region and no other file states the rule. (2) Void dispatch comes from matching IRequestHandler<T>, never from TResponse == Unit, because an explicit IRequestHandler<T, Unit> returns ValueTask<Unit> and must be registered as the two-arity interface. The generator still follows this through HandlerMatch.IsVoid, and a search of the generator and analyzer sources finds no other statement of it. Impact: the ContainsSyntaxTree guards look removable, and the reason for the void rule survives only in git history. Fix: add a short Design region to message-graph-builder.symbols.cs with rule 1, and one sentence for rule 2 in the Design region of candidate-facts.cs or candidate-graph.cs. Recurrence: judgment only; no mechanical check fits.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-mediator-analyzers/message-graph-builder.cs:65

Opportunity. The trimmed walk still computes a few things nothing reads, which is what this task removes. Trigger (produced): every graph build. (1) UnitTypeName (line 23), unitType (line 65) and the unitType parameter of GetRequestHandlers (message-graph-builder.handlers.cs:264, :298) now only feed access.Allows(match.ResponseType). Unit is a public type, so that check always passes, and the fallback request1 is already checked as RequestType. (2) The SortByDisplayName pass over handlersByNotification existed for emitted handler order. The graph now keeps only distinct scopes, and AnalyzePublish puts them in a SortedSet, so the sort affects only the order in which TWM003 is reported. (3) The OrderBy on handlersByRequest before building requestBindings is the same: GetConcreteMismatch looks up by equality and GetAbstractMismatch uses a SortedSet. Impact: small unneeded work, and a reader assumes the order matters. Fix: delete the unit lookup and parameter and pass request1 as the void match's response (or make ResponseType nullable and skip the check), then delete the notification sort and the OrderBy. Keep the sort of handlersByRequest lists, because TWM002 reads handlerList[1] and prints the names. Recurrence: none needed.

## Reviewer notes

Reviewed the whole source diff against the merge base, the task spec, the restated goal, findings RR-analyzer-04, RR-analyzer-08 and RR-discovery-06 from task 058, and the recorded results.

Correctness:
- Declared handlers: the removed TryReadResponse always succeeded, because the method's opening guard already requires IRequest or IRequest<T>. Adding the handler unconditionally is therefore equivalent.
- AccessGuard gives the same answers for arrays, type arguments, definitions and type parameters. It no longer builds TWM007, which only the generator reports.
- Notification scopes are still filtered by marker access and deduplicated per notification, so TWM016 sees the same pairs. The TWM003 loop is intact.
- RequestPatternAnalysis.Check returns an empty list when the attribute type is missing and leaves the coverage defaults unchanged when no type carries a pattern. Calling it directly is safe for TWM013 and TWM014.
- PipelineScope is a verbatim move, and every caller in the analyzer and generator was updated.
- The generator has its own behavior matching, so losing the analyzer copy does not change emission.

Scope: HostDeclaresGeneratedHandler, MembershipOptions.GeneratedNamespace, TWM012 and request binding are kept as required. Task 087 already records that the constraint check is gone.

Conclusion: no violation. Three open clean-up findings cover stale generator comments, lost Design rationale and a small amount of leftover unread code. Tests were not run by the implementer or by this review, so CI is the first test run of this change.
