# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 210ddf904509bfc6c17c3d38afbfca6153ee3353..2eb12efd260d7212d769fc1fbd0b23322980236c
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 2 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:66

Violation. TWM014 is reported on a request that already has a TWM error. The checklist says to stay silent then. Check() tests only 'no overload' plus 'generated type' and never looks at the other diagnostics. Trigger (produced: any mistake in a GeneratedRequestPattern, which web-spa in timewarp-architecture and the timewarp-state samples use): (a) another generator emits Ping and its handler, and the host declares a pattern with an unknown placeholder. The result is TWM013 on the attribute plus TWM014 on every send, and TWM014 tells the author to declare the pattern they already declared. (b) Two patterns name different handlers for the same request. The result is TWM002 plus TWM014. Impact: one mistake gives an extra error per send with the wrong advice. Confirmed with a scratch program under /tmp, run with `dotnet run` against the built DLLs; reason: to check this suspected duplicate report. Fix: in Check(), read the host's patterns with RequestPatternReader. For generated member requests, skip TWM014 when an expansion names the request, and skip it when any host pattern failed to read or expand, because that failure cannot be tied to one request. Keep TWM014 for requests in unmarked assemblies. The same double report (TWM001 plus TWM014) also appears for a request with no handler in a checked-in auto-generated file or in post-initialization output. No org case of that was found, so fixing it is not required. Recurrence: compilation tests for (a) and (b) that expect only TWM013 and only TWM002.

### M2 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:66

Violation. A stale dispatcher still gives a false TWM014 for a request from another generator that is now declared. The task's constraint says to check that no false error appears with an older dispatcher copy. The stale test (send-scope-analyzer-tests.cs, GeneratorHost_AbsentOrStaleDispatcher_DoesNotRejectNewBinding) covers only a handwritten request. Trigger (produced: an editor that does not rerun generators on each edit): the author sees TWM014, adds the GeneratedRequestPattern it asks for, and the error stays because Mediator.g.cs is still the older copy. Confirmed in the same scratch program: generate without the pattern, replace the source tree with one that declares it, then run only the analyzer; TWM014 is reported. Impact: the recommended fix looks as if it did not work. Fix: the M1 change covers this, because a request named by a readable expansion always gets a Send arm on the next generator run or has its own TWM error. Update the Design region to say so. Recurrence: a test that runs the analyzer over an old dispatcher with a newly declared pattern and expects no diagnostic.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:9

Violation, constructed. A closed generic request declared in the host can still be sent with no diagnostic and throw. Trigger (constructed; a text search of the org repos' master checkouts found generic requests only in analyzer and generator tests): the host declares Ping<T> : IRequest<int> with a handler only for Ping<int>, and sends new Ping<string>(). The scratch program showed a Send overload for Ping<int> only, and neither TWM001 nor TWM014. The Design sentence 'Ordinary member requests belong to the generator's own checks' is not true for generic requests, because both graph walks skip arity above 0. Fix, if ever needed: also report a member request whose type is generic and has no overload, while guarding against a stale dispatcher. Recurrence: a compilation test with a closed generic request that has no handler. Rationale for wontfix: constructed trigger, recorded once; does not block.

### M4 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity (documentation drift). TWM014 is a new build error, and the documents that describe this behavior do not mention it. Version 15.0.0-beta.14 has no tag yet, so this change ships in it. (1) The beta.14 release note does not mention TWM014, the wider TWM004 check in libraries, or the new NoHandlerException message. On this branch it also says TimeWarp.Mediator.Generators is unchanged from beta.13, which is no longer true; master has already replaced that sentence, so merge master before editing. (2) skills/tw-mediator/SKILL.md:237-239 says that without [assembly: MediatorAssembly] a Send throws NoHandlerException; a typed send of that library's request from a generator host is now TWM014. (3) documentation/architecture.md:123-125 says an undeclared request from another generator would throw; a typed send is now TWM014. Impact: someone upgrading gets a new build error that the release note does not explain. Fix: add the release note text and correct the two paragraphs. Leave the lists of diagnostic ids alone, because task 070 moves them to diagnostics.md. Recurrence: none needed beyond the release note review.

### M5 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/065-report-a-typed-send-that-no-dispatcher-handles/work.md:44

Opportunity. The recorded test runs do not cover the change. mediator-emitter.cs changes the code of every generated Mediator and Sender_*, and the new analyzer rule runs in every host compiled by the compilation tests. The record lists four classes: SendScopeAnalyzerTests, GeneratedHandlerTests (including its typed-send part) and ScopedPipelineTests, with the typed-send cases listed separately. It does not list GeneratedRequestPatternTests (requests emitted by another generator, the case nearest to TWM014), HostDispatchTests, GeneratedMediatorTests, GeneratorDiagnosticsTests or the samples. Impact: a false TWM014 or a changed dispatcher in those hosts would first show up in CI. Fix: in the fix pass, run ./bin/dev test and ./bin/dev verify-samples, and record the results under How to validate. Recurrence: CI runs the same suites on the pull request.

## Reviewer summary

Round 1 review of task 065 at 2eb12efd. The main paths work as asked: TWM014 for an unmarked request assembly and for an undeclared request from another generator, TWM004 from a library through ResolveScope, the new NoHandlerException message, and the shortened TWM004 description. The implementer's goal restatement matches the task, so there is no misread to record.

Two bugs are open, both confirmed. M1: TWM014 is reported on top of an existing TWM013 or TWM002 for the same request, which the checklist rules out. M2: TWM014 stays on a send after the pattern declaration is added while the editor still holds the older dispatcher, which is the case the task said to check. One change should fix both: read the host's request patterns before reporting TWM014.

Two suggestions are open. M4: the beta.14 release note, one skill paragraph and one architecture paragraph do not mention the new build error. M5: the recorded test runs do not cover the generator output change. M3, a closed generic request, is a constructed case recorded as wontfix.

I did not run a build, the test suite or an audit in the repository. To check the suspected false and duplicate reports, I ran a small throwaway program under /tmp with `dotnet run`, twice, against the already built analyzer and generator DLLs. I have since deleted it. The branch is 24 commits behind master, and a trial merge reported no conflicts. I added a short round 1 note to work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2, M4, M5
