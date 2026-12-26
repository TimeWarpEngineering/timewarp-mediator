# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 51570deba19f6cec01645a72fb75312e15ea76c6..3988f8f83e3c734705d3c3fe12c423c5bdb68286
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 3 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/architecture.md:67

Opportunity (documentation drift). The lead-in to the Send failure rules now reads 'Without behaviors, typed Send returns the handler ValueTask directly', here and at documentation/migration.md:125. The bullets below it are not limited to requests without behaviors. Trigger (produced): a reader whose host has behaviors, such as the State or Architecture pipelines, checks how Send(null) or a missing handler fails. The emitted null check and the NoHandlerException default arm sit in Send itself, before any chain, so both still throw synchronously with behaviors. A chain also forwards the first behavior's ValueTask without capturing a throw. Impact: the pages imply that a request with behaviors captures these failures in the task, which is the wrong assumption the migration page warns about. Fix: state the null-argument and NoHandlerException rule for every typed Send. Then say that without behaviors Send returns the handler ValueTask directly, and that with behaviors it returns the first behavior's ValueTask, so a handler throw is captured only if a behavior captures it, for example an async one. In the same edit, drop the Dispatch_* mention from documentation/release-notes/15.0.0.md:28, since that method is now private, and re-wrap the overlong line at documentation/architecture.md:61. Recurrence: none proposed; this is prose.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:273

Opportunity (deletion this change makes possible). The emitted Dispatch_* is now private, but it still emits the 'scope is null' guard and the request null guard (EmitRequestNullGuard, line 280) that served outside callers of the public method. Trigger (produced): every host with behaviors emits both guards for each such request and runs them on each send. Neither can fire: the only caller is AppendDispatchCall, which passes the ServiceProvider field that the constructor already checked, and a request that is either a matched type-pattern local or was null-checked by the monomorphic Send. Impact: dead generated code on the send path, left over from the dropped interceptor prototype. Fix: remove both guards from EmitDispatchMethods. The scope parameter can go too if the method becomes an instance method that reads ServiceProvider, or the one-line chain resolve can be emitted directly in AppendDispatchCall. If the method is removed entirely, update the checks in type-switch-tests.cs that look for it. Keep the null guard in EmitMonomorphicSend. Recurrence: a compilation test can assert that the emitted Dispatch_* body has no ArgumentNullException.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.registration.cs:6

Opportunity. The task says to leave each emitter's own rules in its own file, but some rules removed from the mediator-emitter.cs Design region were not carried to the file that owns them. Missing from every source Design region: AddGeneratedMediator takes no ServiceLifetime, and the dispatcher stays transient because task 020 measured a singleton inside the noise; handler and behavior interfaces are deliberately not registered because MediatorManifest carries that graph; and two scopes may send the same request together, with a chain step that does not run not constructing its service. Trigger (produced): the next agent editing registration or the chain reads that file's Design region and does not find these decisions. Impact: the lifetime decision now survives only in documentation/architecture.md and the task 020 kitchen, and documentation does not count as intent evidence under the review standards, so a settled choice can be reopened or undone. Fix: add one short line each to the Design region of mediator-emitter.registration.cs for the lifetime decision (citing task 020) and the unregistered interfaces, and one to mediator-emitter.chain.cs for the chain rules. The benchmark figures need not be repeated. Recurrence: none proposed; this is recorded intent.

## Reviewer summary

Round 1 review of task 073 at 3988f8f8. The code change is correct and all four checklist items are done, but I left three suggestions open, so this round asks for a fix pass.

What holds up: Dispatch_* is emitted only for requests with behaviors and is private. Requests without behaviors already used the handler cache on every Send path, so their dispatch is unchanged. EmitObjectSend now shares OrderedRequests with typed Send. The new Dictionary.Add in OrderedRequests cannot throw, because CandidateGraph builds one binding per request key. The interceptor benchmark row is gone from both lists, and the ten remaining names match. No live source, test or tool still uses the removed method, row or helper. The implementer's goal restatement matches the task, so there is no misread to record.

Open: M1, two documentation pages now wrongly limit the Send failure rules to requests without behaviors. M2, the now-private Dispatch_* methods still carry null guards that can never fire. M3, some design reasons were deleted from the main emitter instead of being moved to the file that owns them.

Gates: I ran no build, tests or audit. The recorded Results show a clean build, a passing audit and the ten-metric benchmark list. The xUnit tests were compiled but not run by the implementer, so CI has to confirm them. The branch is 11 commits behind master; a read-only trial merge reported no conflicts. I wrote no files in this round, and the review disposition in work.md waits for the round that closes these findings.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
