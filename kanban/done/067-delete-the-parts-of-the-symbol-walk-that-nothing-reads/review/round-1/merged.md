# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c02efbe0c370762e1137de39053d5ad159c972b9..d88ba46fad3b179d15bd65413653b3f77efca0df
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
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-mediator-generators/candidate-graph.cs:6

Opportunity. Four generator comments describe analyzer behavior that this change deleted. Trigger (produced): read these regions at HEAD. (1) candidate-graph.cs:6-8 says "Same decisions as MessageGraphBuilder: ... behaviors closed by constraint", but the builder no longer closes behaviors. (2) candidate-extractor.cs:15-16 justifies the unsatisfiable type-parameter constraint with "the symbol walk compares the concrete argument to that type parameter and rejects the close", and that code is gone. (3) candidate-extractor.cs:120 says the attribute index is "the source order the symbol walk uses", but the walk no longer reads behavior attributes. (4) emission-graph.cs:2 says "Same shape as the analyzer's MessageGraph", but MessageGraph no longer has response, handler, unit or behavior members. Impact: Design regions count as intent evidence. Tasks 077, 086 and 087 work on exactly these rules and would look for a second copy that does not exist. Fix: state each rule as the generator's own. In (1), limit the shared decisions to assembly order, handler order, one binding per request and inherited interfaces, and say behavior closing lives only here. In (2), give the reason without the symbol walk. In (3), say it is source order. In (4), drop the second sentence. Recurrence: when deleting a type or method, search the linked project for comments that name it; this diff already did that for Sanitize in member-names.cs.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/message-graph-builder.symbols.cs:1

Opportunity. The Design text for two rules still in force was deleted along with the obsolete text. Trigger (produced): compare the old Design regions of message-graph-builder.cs and message-graph-builder.constraints.cs with HEAD. (1) Diagnostic locations are limited to this compilation's syntax trees, because an analyzer may not report into another project's source. GetSourceLocation and GetAttributeLocation still depend on this, but symbols.cs has no Design region and no other file states the rule. (2) Void dispatch comes from matching IRequestHandler<T>, never from TResponse == Unit, because an explicit IRequestHandler<T, Unit> returns ValueTask<Unit> and must be registered as the two-arity interface. The generator still follows this through HandlerMatch.IsVoid, and a search of the generator and analyzer sources finds no other statement of it. Impact: the ContainsSyntaxTree guards look removable, and the reason for the void rule survives only in git history. Fix: add a short Design region to message-graph-builder.symbols.cs with rule 1, and one sentence for rule 2 in the Design region of candidate-facts.cs or candidate-graph.cs. Recurrence: judgment only; no mechanical check fits.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/message-graph-builder.cs:65

Opportunity. The trimmed walk still computes a few things nothing reads, which is what this task removes. Trigger (produced): every graph build. (1) UnitTypeName (line 23), unitType (line 65) and the unitType parameter of GetRequestHandlers (message-graph-builder.handlers.cs:264, :298) now only feed access.Allows(match.ResponseType). Unit is a public type, so that check always passes, and the fallback request1 is already checked as RequestType. (2) The SortByDisplayName pass over handlersByNotification existed for emitted handler order. The graph now keeps only distinct scopes, and AnalyzePublish puts them in a SortedSet, so the sort affects only the order in which TWM003 is reported. (3) The OrderBy on handlersByRequest before building requestBindings is the same: GetConcreteMismatch looks up by equality and GetAbstractMismatch uses a SortedSet. Impact: small unneeded work, and a reader assumes the order matters. Fix: delete the unit lookup and parameter and pass request1 as the void match's response (or make ResponseType nullable and skip the check), then delete the notification sort and the OrderBy. Keep the sort of handlersByRequest lists, because TWM002 reads handlerList[1] and prints the names. Recurrence: none needed.

## Reviewer summary

Round 1 review of task 067 at d88ba46f (effort 3, axis: general). The deletion is correct, and I found no behavior bug.

I compared the old and new symbol walk line by line. Request binding, the access test, TWM001–TWM003, TWM012, TWM013, TWM014 and TWM016 keep their behavior. PipelineScope is a verbatim move. The four graph links are gone from the generator project, and nothing in source, tests, samples or tools still refers to the deleted members. All four checklist items are done.

Three findings are open, and all are small clean-ups:
- M1 (suggestion): four generator comments describe analyzer behavior that this change deleted.
- M2 (nit): the Design text for two rules still in force was deleted along with the old code.
- M3 (nit): a little unread code is left in the walk.

The restated goal matches the task, so there is no misread to record. The work.md correction about Notifications is right: task 066 added a reader for TWM016, so a reduced list has to stay.

I ran no gates and no targeted command. The recorded results show a clean build and a passing audit. They also say the analyzer and generator tests were not run locally and are left to CI. The behavior claim therefore rests on this read of the diff until CI is green. The branch is 4 commits behind master, and none of them touch source or tests.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
