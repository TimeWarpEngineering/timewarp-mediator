# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a6d45e7483ad2ef00b62c79779abd76d8dbe2497..3334c7738c45e5fa4faf89dde3f2cd5a38bf4a1a
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:66

Opportunity. The comparison did not cover referenced member assemblies or handlers inherited from a concrete base, two rules each graph implements separately, so drift in either would have passed. Fixed: CompareGraphs takes extra references. AnalyzerAndGeneratorIncludeOnlyMarkedReferences covers a marked library (request, handler, scoped notification) and an unmarked one that must stay out. The ConcreteBaseHandler shape expects one binding and no diagnostics. AnalyzerAndGeneratorCountADifferentResponseOnADerivedHandlerAsADuplicate expects TWM002 on both sides. Checked by reading the tests against IsBoundByBaseHandler, BoundByBase and Membership.TryCreate.

### M2 — Severity: nit — Status: fixed

- Location: tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs:1

Opportunity. The file's context regions did not describe the graph comparison, and its rationale sat in a loose comment. Fixed: Purpose names the analyzer and generator comparison. Design says why both graphs are kept, that a change to a shared rule needs a fixture here, and why the symbol walk is run directly. The loose comment is removed.

## Reviewer notes

Reviewed the delta a6d45e74..3334c773: shape-matrix-tests.cs, the new shape-matrix-tests.sources.cs, and the kitchen record. Read the new cases against the analyzer's IsBoundByBaseHandler and Membership.TryCreate and the generator's BoundByBase call site.

The new fixtures reach the rules M1 named. If either graph took in the unmarked library, the membership comparison would fail, and its unhandled request would add a TWM001. If either graph stopped treating a concrete base as already bound, ConcreteBaseHandler would report a duplicate on that side only. Expected diagnostic ids are now asserted inside CompareGraphs, so every caller states them.

Compared the moved fixtures with the old file: the only differences are the added ConcreteBaseHandler shape and one comment that moved into Design. No assertion was loosened. The recorded count is consistent: 11 shapes in two theories plus 3 facts is 25.

The context regions now record the decision to keep both graphs. The goal restatement matches the task. No new findings.
