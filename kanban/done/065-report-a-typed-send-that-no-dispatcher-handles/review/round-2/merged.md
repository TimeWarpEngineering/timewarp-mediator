# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 2eb12efd260d7212d769fc1fbd0b23322980236c..e1d10c52d56d052423255fb46523265f8f52b355
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:76

Violation, now fixed. TWM014 was reported on a request that already had a TWM error (TWM013 for an invalid pattern, TWM002 for conflicting patterns). RequestPatternAnalysis.Check now records the requests that patterns name and whether any pattern failed. DispatchCoverage.Check skips a member request in either case, and requests from unmarked assemblies are still reported. The request is recorded before the interface and handler checks, so those TWM013 cases are covered too. TypedSend_InvalidPattern_ReportsOnlyTwm013 and TypedSend_ConflictingPatterns_ReportsOnlyTwm002 each expect exactly one error.

### M2 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:76

Violation, now fixed. TWM014 stayed on a send after the author declared the pattern, while the editor still held the older dispatcher. The check now reads patterns from the current compilation, so a request named by a pattern is skipped whatever the old dispatcher contains. The Design region explains this. TypedSend_PatternAddedBeforeDispatcherRefresh_ClearsTwm014 first sees TWM014, then adds the pattern over the old dispatcher and expects no analyzer diagnostics.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:9

Violation, constructed. A closed generic request declared in the host can be sent with no diagnostic and then throw, because the graph walks skip generic types. Trigger (constructed; round 1 found generic requests only in analyzer and generator tests across the org repos): the host declares Ping<T> : IRequest<int> with a handler only for Ping<int>, and sends new Ping<string>(). Fix, if ever needed: also report a generic member request that has no overload, while guarding against a stale dispatcher. Recurrence: a compilation test with a closed generic request that has no handler. Rationale for wontfix: constructed trigger, recorded once; does not block.

### M4 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity (documentation drift), now fixed. The beta.14 release note describes TWM014 and its two fixes, the wider TWM004 check in libraries, and the new NoHandlerException message. The outdated sentence saying Generators is unchanged is gone. skills/tw-mediator/SKILL.md:237-241 and documentation/architecture.md:127-131 now say that a typed send reports TWM014 and that Send(object) can still throw. The remaining lists of diagnostic ids belong to task 070, which moves them to diagnostics.md.

### M5 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/065-report-a-typed-send-that-no-dispatcher-handles/work.md:53

Opportunity, now fixed. The recorded test runs did not cover the generator output change. Fix pass 2 records passing runs of GeneratedRequestPatternTests, HostDispatchTests, GeneratedMediatorTests, GeneratorDiagnosticsTests, GeneratedHandlerTests, SendScopeAnalyzerTests, ScopedPipelineTests and verify-samples. After the merge with master, the record adds the full compilation suite (117 passed) and the analyzer suite (54 passed). ScopedPipelineTests and the samples were not recorded again after the merge; CI covers them.

## Reviewer summary

Round 2 review of task 065 at e1d10c52, covering the changes since round 1 (2eb12efd). No finding is open. M1, M2, M4 and M5 are fixed, M3 stays wontfix, and there are no new findings. The disposition is accepted-exceptions because of M3.

M1 and M2: the check for missing dispatchers now uses the host's current request patterns. It stays silent on a generated request that a pattern names, and on all of the host's generated requests while any pattern cannot be read or expanded. Three new compilation tests cover the invalid pattern, the conflicting patterns, and a pattern added while the old dispatcher is still present.

M4: the beta.14 release note, the skill paragraph and the architecture paragraph now describe TWM014. Some lists of diagnostic ids still omit it. Task 070 is already filed to keep those ids only in diagnostics.md.

M5: the implementer recorded passing runs of the full compilation suite (117 tests) and the analyzer suite (54 tests) after the merge with master. ScopedPipelineTests and verify-samples passed before that merge and were not recorded again after it, so CI is the check on the merged code there.

The merge resolution is correct: it keeps master's one-argument options provider and takes the host assembly from Roslyn. The branch is 9 commits behind the local copy of origin/master, and a trial merge had no conflicts.

I reviewed by reading the code and the recorded results. I ran no build, tests or audit. I added the round 2 result and disposition to work.md and left it unstaged for the host.
