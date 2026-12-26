# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a822fee5097d8f3c855452fef2d135a5121d4a46..6e0efebfd07478ab3d89403a72c8e3c7ae502cfc
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/candidate-graph.cs:100

Opportunity. The change deleted the comment saying that two-arity matches are listed first and that BoundByBase runs before the per-request dedupe. The Design region still covers the BoundByBase half, but nothing in the generator now says that the boundRequests dedupe depends on ReadMatches listing IRequestHandler<T, TResponse> before IRequestHandler<T>. Trigger: a later edit reorders the loops in CandidateExtractor.ReadMatches; I found no test with one class implementing both interfaces for the same request. Impact: such a class would silently switch to void dispatch. Behavior today is unchanged. Fix: add one sentence to the candidate-graph.cs Design region. Recurrence: a compilation test with one class implementing both interfaces. Wontfix rationale: the rule is still written in documentation/architecture.md (Handler discovery) and in the analyzer's message-graph-builder.handlers.cs:286, which the Design region points to through MessageGraphBuilder, so it should not hold the walk.

## Reviewer notes

I reviewed the full source and test diff against the task checklist, the goal restatement, and findings RR-discovery-07, -09, -10, -11 and RR-contracts-07 from task 058.

RequestEntry replaces the parallel request collections. I traced each old collection to its new field. Entries are keyed and inserted in an equivalent order. Dropped entries produce no TWM001 or TWM002, as before. Response and IsVoid follow the same precedence between real matches and declared handlers. Scope still prefers the type fact, then the message's own scope, then the pattern's scope. Handler lists are sorted before either diagnostics or emission reads them.

NotificationGroup now carries its message model, which removes the lookup that could fall back to a handler type.

The EquatableArray indexer is safe at its call sites: the key lists are built in pairs, and generic slots are checked for equal length first. TryArgument, TryTypeArgument and KeyAt are gone. Path is gone and SpanStart is now AttributeIndex, with no leftover references in source, tests or documentation.

The host-declared runtime syntax provider and its test are removed as Steven agreed. The two remaining TWM008 tests cover missing references. Both attribute Design regions match the code: Order is the main sort key, and only the analyzer reads TimeWarpMediatorAssembly.

The validation record covers the build and audit and leaves the xUnit suites to CI, with no test result recorded. I ran no targeted command because the trace left no suspected bug.

Conclusion: no violations, and one documentation nit recorded as wontfix.
