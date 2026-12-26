# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 51570deba19f6cec01645a72fb75312e15ea76c6..3988f8f83e3c734705d3c3fe12c423c5bdb68286
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/architecture.md:67

Opportunity (documentation drift). The lead-in to the Send failure rules now reads 'Without behaviors, typed Send returns the handler ValueTask directly', here and at documentation/migration.md:125. The bullets below it are not limited to requests without behaviors. Trigger (produced): a reader whose host has behaviors, such as the State or Architecture pipelines, checks how Send(null) or a missing handler fails. The emitted null check and the NoHandlerException default arm sit in Send itself, before any chain, so both still throw synchronously with behaviors. A chain also forwards the first behavior's ValueTask without capturing a throw. Impact: the pages imply that a request with behaviors captures these failures in the task, which is the wrong assumption the migration page warns about. Fix: state the null-argument and NoHandlerException rule for every typed Send. Then say that without behaviors Send returns the handler ValueTask directly, and that with behaviors it returns the first behavior's ValueTask, so a handler throw is captured only if a behavior captures it, for example an async one. In the same edit, drop the Dispatch_* mention from documentation/release-notes/15.0.0.md:28, since that method is now private, and re-wrap the overlong line at documentation/architecture.md:61. Recurrence: none proposed; this is prose.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:273

Opportunity (deletion this change makes possible). The emitted Dispatch_* is now private, but it still emits the 'scope is null' guard and the request null guard (EmitRequestNullGuard, line 280) that served outside callers of the public method. Trigger (produced): every host with behaviors emits both guards for each such request and runs them on each send. Neither can fire: the only caller is AppendDispatchCall, which passes the ServiceProvider field that the constructor already checked, and a request that is either a matched type-pattern local or was null-checked by the monomorphic Send. Impact: dead generated code on the send path, left over from the dropped interceptor prototype. Fix: remove both guards from EmitDispatchMethods. The scope parameter can go too if the method becomes an instance method that reads ServiceProvider, or the one-line chain resolve can be emitted directly in AppendDispatchCall. If the method is removed entirely, update the checks in type-switch-tests.cs that look for it. Keep the null guard in EmitMonomorphicSend. Recurrence: a compilation test can assert that the emitted Dispatch_* body has no ArgumentNullException.

### M3 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/mediator-emitter.registration.cs:6

Opportunity. The task says to leave each emitter's own rules in its own file, but some rules removed from the mediator-emitter.cs Design region were not carried to the file that owns them. Missing from every source Design region: AddGeneratedMediator takes no ServiceLifetime, and the dispatcher stays transient because task 020 measured a singleton inside the noise; handler and behavior interfaces are deliberately not registered because MediatorManifest carries that graph; and two scopes may send the same request together, with a chain step that does not run not constructing its service. Trigger (produced): the next agent editing registration or the chain reads that file's Design region and does not find these decisions. Impact: the lifetime decision now survives only in documentation/architecture.md and the task 020 kitchen, and documentation does not count as intent evidence under the review standards, so a settled choice can be reopened or undone. Fix: add one short line each to the Design region of mediator-emitter.registration.cs for the lifetime decision (citing task 020) and the unregistered interfaces, and one to mediator-emitter.chain.cs for the chain rules. The benchmark figures need not be repeated. Recurrence: none proposed; this is recorded intent.

## Reviewer notes

Reviewed the full product diff of master...HEAD against the task spec, the implementer's goal restatement, and recommendation T21 with findings RR-emission-04, 07, 09 and 12 from task 058. I read the main, publish, chain, cache and registration emitters, CandidateGraph, TypeOrder, MemberNames, and the changed tests, benchmark host, dev CLI list and documentation.

Correctness: AppendInstanceCall sends requests without behaviors to LiveCache() and requests with behaviors to Dispatch_*, and EmitDispatchMethods skips exactly the first group, so no emitted call lacks its method. Scoped senders emit their own private methods in their own class. Chain classes stay internal and are still emitted for every request with behaviors, so registration still resolves them. OrderedRequests changed from skip-duplicates to Dictionary.Add; handlersByRequest is keyed by the same key the comparer uses, so a duplicate cannot occur. EmitObjectSend keeps the same most-derived-first case order as before.

Tests: the colliding-names source now weaves a behavior, so the assertion that both dispatch methods are private and distinct still tests name collisions, and the existing runtime test sends both requests to their own handlers. The no-behavior host test now asserts that no Dispatch_ text is emitted. The deleted ValueTask test used only framework types and its removal is in the spec. No check was weakened silently.

Benchmarks: the dev CLI list and the metric switch have the same ten names.

Recorded gates: Results covers the build, the audit and the benchmark list, and says plainly that the xUnit tests were compiled and left to CI. I ran no gates and no targeted build or test command.

Conclusion: no bugs found. Three suggestions are open: failure rules narrowed incorrectly in two documentation pages (M1), unreachable null guards in the now-private dispatch methods (M2), and design reasons dropped instead of moved to their owning files (M3).
