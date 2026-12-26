# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: d2e8dcc9cf5e3422ab2285f5ea40f70fbd5fcf55..f2073aa37c720672d69e68e3bc48a6a7578b659e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tests/timewarp-mediator-generators-compilation-tests/chain-lifetime-tests.cs:21

Opportunity. A few tests still write a shared helper's body inline. Trigger (produced): chain-lifetime-tests.cs:21 and host-dispatch-tests.cs:25 repeat the exact join that HostCompilation.MediatorSource() now holds. generated-handler-tests.cs:140 and :156 repeat Span, and generator-diagnostics-tests.cs:91, :105 and :149 repeat the Problems() filter. Impact: a change to the generated file name or the severity filter still has to be made in several places; no behavior is wrong. Fix: call host.MediatorSource(), HostCompilation.Span(...) and host.Problems() there. Recurrence: none proposed. Wontfix rationale: RR-discovery-12 lists the copied helper methods, and all of those are gone. These inline expressions predate the change and should not hold the walk.

## Reviewer notes

Reviewed the full diff from d2e8dcc9c to f2073aa37 in source and tests, the task spec, the implementer's restatement and results, and findings RR-analyzer-07 and RR-discovery-12 in task 058.

Deletions: the five members and MembershipOptions.HostAssemblyName have no remaining reference in source, tests, tools or samples. The constructor, Equals and GetHashCode of MembershipOptions are consistent after the removal. Membership.TryCreate still sets MemberAssemblies and IsHost as before. This check against current source also answers the task's 'check first' note about the degraded challenge. The Design regions that described the removed property were updated.

Test helpers: I compared each removed copy with its shared replacement. Files whose local Problems meant errors only now call Errors(), and files that included warnings call Problems(), so no assertion was loosened. The chain lifetime tests asserted no problems inside their local Load, and that assertion is now explicit at each call site. The shared Load puts companion images in the same load context before the host, as the earlier copies did, and adds a name-based resolver that is harmless when there are no companions. Provider applies the configure callback after AddGeneratedMediator, so re-registrations still win. CreateMediator still roots its provider and scope, now in a ConcurrentBag, which is safe now that parallel test classes share it. The merge from master kept the synchronous throw test and its fixture.

Deleted test: EmptyAssemblyNameProperty_StillTreatsTheCompilationAsTheHost covered only the removed property, and the task asks for its deletion, so this is not a weakened check. Other tests still cover host membership and behavior diagnostics.

Record: build and audit are recorded as passing after the merge, along with six PublishResumeTests. The rest of the compilation suite is left to CI, and the record says so. Conclusion: correct and complete, with one wontfix nit.
