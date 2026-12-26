# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3988f8f83e3c734705d3c3fe12c423c5bdb68286..99231e379616044f948ed175686c4c768dceee35
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/architecture.md:67

Opportunity (documentation drift). The Send failure rules were wrongly limited to requests without behaviors, here and in documentation/migration.md. Fixed in 4cd16734: both pages now state that ArgumentNullException and NoHandlerException are synchronous for every typed Send, and that a handler throw escapes unless a behavior captures it. The release note no longer names the private Dispatch_* method, and the overlong architecture line is wrapped. The text matches the emitted Send switches and chain.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:258

Opportunity (deletion). The private Dispatch_* methods carried scope and request null guards that could not fire. Fixed in 4cd16734: Dispatch_* is an instance method that reads the ServiceProvider field checked by the constructor, both guards and the scope parameter are gone, and AppendDispatchCall is folded into its only caller. Every caller is an instance Send that has already rejected a null request. The null guard in EmitMonomorphicSend is kept. CollidingSanitizedNames_Compile now asserts that the dispatch bodies contain no ArgumentNullException.

### M3 — Severity: suggestion — Status: fixed

- Location: source/timewarp-mediator-generators/mediator-emitter.registration.cs:6

Opportunity. Design rules removed from mediator-emitter.cs had not been moved to the files that own them. Fixed in 4cd16734: the registration emitter now records that AddGeneratedMediator takes no ServiceLifetime, that the dispatcher stays transient (citing task 020), and that handler and behavior interfaces are not registered because MediatorManifest carries the graph. The chain emitter records concurrent sends from two scopes and that a skipped step never constructs its service.

## Reviewer notes

Reviewed the fix delta 3988f8f8..99231e37 against M1, M2 and M3, the task spec, the goal restatement and the recorded Results. I read the main, publish, chain and registration emitters, the changed compilation test and the three documentation pages.

Correctness: Dispatch_* changed from a static method with a scope parameter to an instance method. Its call sites are the typed, monomorphic and object Send methods, all instance methods on the same class, so the call resolves in both Mediator and the scoped senders. The request is always a matched pattern local or already null-checked, so removing the guards changes no behavior. EmitRequestNullGuard still has a caller. No live source, test, tool or sample refers to the old signature or the removed benchmark row.

Tests: the new assertion is added to the existing private and distinct-name checks, and nothing was loosened.

Documentation: the failure rules agree with the emitted code, including that a chain forwards the first behavior's ValueTask without capturing a throw.

Merge with master: master changed mediator-emitter.cs (the MissingHandler helper) and architecture.md. A read-only git merge-tree reported no conflicts. I read the merged Design region and Send documentation, and both are consistent.

Recorded gates: the fix pass records a clean build and a passing audit, and says the xUnit tests are left to CI. I ran no gates and no targeted build or test command.

Conclusion: all three findings are fixed and there are no new ones.
