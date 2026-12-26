# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 30f790f46ca8196d7d21b53c2d419d50d3ae955b..41b9687988883c5e64b4fdea310881689c076db0
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:5

Opportunity. The notes for the unreleased 15.0.0-beta.14 did not mention TWM015 or TWM016, which are build errors by default. Fixed: a new paragraph says what each rule reports, that TWM016 runs only in generator hosts, and how to resolve each one (implement the message interface or cast to object; publish through a pipeline that has a matching handler).

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: documentation/diagnostics.md:66

Opportunity, drift. The TWM004 section said Send(object) is never reported, which contradicted TWM015, and the Purpose region in diagnostic-descriptors.cs listed ids only up to TWM014. Fixed: the section now says TWM004 does not check Send(object) and links to TWM015, and the Purpose region describes the descriptors without the full id list.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-mediator-analyzers-tests/send-scope-analyzer-tests.cs:109

Opportunity. The TWM016 rule for abstract and interface arguments, and an unscoped handler published through a scoped publisher, had no test. Fixed: Twm016_InterfaceArgument_ReportsUnscopedHandlerUntilClientHasAMatch checks that an INotification argument and a concrete Note are both reported with 'unscoped' in the message, and that only the concrete call is reported once the client pipeline handles another implementation. The assertions match the logic in AnalyzePublish.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:191

Violation, constructed. TWM016 can reject a valid Publish when the static type is an unsealed concrete base notification. Trigger (constructed): Note is non-abstract and unsealed and is handled only in ServerPipeline, Derived : Note is handled in ClientPipeline, and code calls client.Publish(note) with a Note variable that holds a Derived. Impact: a false build error; a cast to object is the workaround. Fix: before reporting, also accept a binding in the current pipeline whose notification type derives from an unsealed static type. Recurrence: an analyzer test with that shape. Rationale for wontfix: constructed trigger, recorded once; round 1 found no org repo with a notification that derives from another concrete notification.

## Reviewer summary

Round 2 reviewed the fix pass for M1, M2 and M3 at 41b96879. All three are fixed and I found no new defects, so nothing is open. M4 stays wontfix as a constructed trigger, which makes the disposition accepted-exceptions.

- M1: the 15.0.0-beta.14 notes now describe TWM015 and TWM016, say TWM016 runs only in generator hosts, and tell the reader how to resolve each one.
- M2: the TWM004 section of diagnostics.md now says TWM004 does not check `Send(object)` and links to TWM015. The Purpose region in diagnostic-descriptors.cs no longer keeps the stale id list.
- M3: a new generator-host test covers an INotification argument with an unscoped handler, and the same call once the client pipeline has a matching handler.

The goal restatement matches the task, so there is no misread to record. The fix pass changed no analyzer logic.

I ran no build, test, audit or targeted command; this was a read of the delta, the analyzer code and the recorded results. The record shows a clean build, 21 of 21 SendScopeAnalyzerTests and a passing audit. It shows no full test run, so CI is the check for the other test projects.

I added a Review disposition section under Results in work.md and left it unstaged for the host.

Risk: the branch is behind master, where tasks 070, 072 and 073 have landed kanban or code commits. Round 1 expected task 070 to touch the same diagnostics files, so a merge conflict is possible there. I did not test the merge.
