# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 2eb12efd260d7212d769fc1fbd0b23322980236c..e1d10c52d56d052423255fb46523265f8f52b355
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:76

Violation, now fixed. TWM014 was reported on a request that already had a TWM error (TWM013 for an invalid pattern, TWM002 for conflicting patterns). RequestPatternAnalysis.Check now records the requests that patterns name and whether any pattern failed. DispatchCoverage.Check skips a member request in either case, and requests from unmarked assemblies are still reported. The request is recorded before the interface and handler checks, so those TWM013 cases are covered too. TypedSend_InvalidPattern_ReportsOnlyTwm013 and TypedSend_ConflictingPatterns_ReportsOnlyTwm002 each expect exactly one error.

### M2 — Severity: bug — Status: fixed

- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:76

Violation, now fixed. TWM014 stayed on a send after the author declared the pattern, while the editor still held the older dispatcher. The check now reads patterns from the current compilation, so a request named by a pattern is skipped whatever the old dispatcher contains. The Design region explains this. TypedSend_PatternAddedBeforeDispatcherRefresh_ClearsTwm014 first sees TWM014, then adds the pattern over the old dispatcher and expects no analyzer diagnostics.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-analyzers/dispatch-coverage.cs:9

Violation, constructed. A closed generic request declared in the host can be sent with no diagnostic and then throw, because the graph walks skip generic types. Trigger (constructed; round 1 found generic requests only in analyzer and generator tests across the org repos): the host declares Ping<T> : IRequest<int> with a handler only for Ping<int>, and sends new Ping<string>(). Fix, if ever needed: also report a generic member request that has no overload, while guarding against a stale dispatcher. Recurrence: a compilation test with a closed generic request that has no handler. Rationale for wontfix: constructed trigger, recorded once; does not block.

### M4 — Severity: suggestion — Status: fixed

- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity (documentation drift), now fixed. The beta.14 release note describes TWM014 and its two fixes, the wider TWM004 check in libraries, and the new NoHandlerException message. The outdated sentence saying Generators is unchanged is gone. skills/tw-mediator/SKILL.md:237-241 and documentation/architecture.md:127-131 now say that a typed send reports TWM014 and that Send(object) can still throw. The remaining lists of diagnostic ids belong to task 070, which moves them to diagnostics.md.

### M5 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/065-report-a-typed-send-that-no-dispatcher-handles/work.md:53

Opportunity, now fixed. The recorded test runs did not cover the generator output change. Fix pass 2 records passing runs of GeneratedRequestPatternTests, HostDispatchTests, GeneratedMediatorTests, GeneratorDiagnosticsTests, GeneratedHandlerTests, SendScopeAnalyzerTests, ScopedPipelineTests and verify-samples. After the merge with master, the record adds the full compilation suite (117 passed) and the analyzer suite (54 passed). ScopedPipelineTests and the samples were not recorded again after the merge; CI covers them.

## Reviewer notes

Reviewed the changes from 2eb12efd to e1d10c52: the fix for M1 and M2, the documentation edits, the merge of origin/master at 51570deb, and the updated validation record. Also reread the full product diff against master.

Correctness: the pattern data is written and read in the same compilation-end action, after all sends and generated types have been recorded, so there is no ordering problem. Every request a pattern names either gets a Send arm on the next generator run or has its own TWM error, so skipping it is safe. While any pattern is broken, TWM014 is held back for all of the host's generated requests. The Design region states this, and the TWM013 error is visible during that time. A pattern whose request name is misspelled still gives TWM013 on the pattern and TWM014 on the send of the real request. That is acceptable, because the real request is undeclared and has no TWM error of its own.

Merge: the only text conflict was in host-compiler.cs, and it was resolved to master's one-argument options provider. Task 068 removed the CompilationAssembly property, so the host assembly now comes from the compilation, which is equivalent. A trial merge with the local copy of origin/master had no conflicts.

Tests: no assertion was weakened. The new tests expect exactly one error, or none, and the stale-dispatcher test first confirms that TWM014 appears.

Task fit: the implementer's goal restatement matches the task, so there is no misread to record. Conclusion: no open findings.
