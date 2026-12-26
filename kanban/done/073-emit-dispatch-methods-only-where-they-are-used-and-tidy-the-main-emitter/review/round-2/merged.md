# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3988f8f83e3c734705d3c3fe12c423c5bdb68286..99231e379616044f948ed175686c4c768dceee35
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/architecture.md:67

Opportunity (documentation drift). The Send failure rules were wrongly limited to requests without behaviors, here and in documentation/migration.md. Fixed in 4cd16734: both pages now state that ArgumentNullException and NoHandlerException are synchronous for every typed Send, and that a handler throw escapes unless a behavior captures it. The release note no longer names the private Dispatch_* method, and the overlong architecture line is wrapped. The text matches the emitted Send switches and chain.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:258

Opportunity (deletion). The private Dispatch_* methods carried scope and request null guards that could not fire. Fixed in 4cd16734: Dispatch_* is an instance method that reads the ServiceProvider field checked by the constructor, both guards and the scope parameter are gone, and AppendDispatchCall is folded into its only caller. Every caller is an instance Send that has already rejected a null request. The null guard in EmitMonomorphicSend is kept. CollidingSanitizedNames_Compile now asserts that the dispatch bodies contain no ArgumentNullException.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.registration.cs:6

Opportunity. Design rules removed from mediator-emitter.cs had not been moved to the files that own them. Fixed in 4cd16734: the registration emitter now records that AddGeneratedMediator takes no ServiceLifetime, that the dispatcher stays transient (citing task 020), and that handler and behavior interfaces are not registered because MediatorManifest carries the graph. The chain emitter records concurrent sends from two scopes and that a skipped step never constructs its service.

## Reviewer summary

Round 2 review of task 073 at 99231e37. The fix pass (commit 4cd16734) resolves all three open suggestions, and I found no new issues, so the review is clean.

M1: architecture.md, migration.md and the 15.0.0 release notes now say that a null request and a missing handler throw synchronously from every typed Send, with or without behaviors. They also say a handler throw escapes unless a behavior captures it. That matches the emitted code. M2: the private Dispatch_* methods are now instance methods that read the already-checked ServiceProvider field. Both unreachable null guards are gone, and a compilation test checks they stay gone. M3: the lifetime, unregistered-interface and chain rules are now in the Design regions of the registration and chain emitters.

The implementer's goal restatement matches the task, so there is no misread to record.

Gates: I ran no build, tests or audit. The recorded Results for the fix pass show a clean build and a passing audit. The xUnit tests were compiled but not run by the implementer, so CI has to confirm them. The branch is 23 commits behind master, and master also changed mediator-emitter.cs and architecture.md. A read-only trial merge had no conflicts, and the merged Design region and Send documentation I read are consistent. The merged tree has not been built.

I added the review disposition to the Results section of work.md and left it unstaged for the host.
