# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 30f790f46ca8196d7d21b53c2d419d50d3ae955b..41b9687988883c5e64b4fdea310881689c076db0
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/release-notes/15.0.0-beta.14.md:5

Opportunity. The notes for the unreleased 15.0.0-beta.14 did not mention TWM015 or TWM016, which are build errors by default. Fixed: a new paragraph says what each rule reports, that TWM016 runs only in generator hosts, and how to resolve each one (implement the message interface or cast to object; publish through a pipeline that has a matching handler).

### M2 — Severity: nit — Status: fixed

- Location: documentation/diagnostics.md:66

Opportunity, drift. The TWM004 section said Send(object) is never reported, which contradicted TWM015, and the Purpose region in diagnostic-descriptors.cs listed ids only up to TWM014. Fixed: the section now says TWM004 does not check Send(object) and links to TWM015, and the Purpose region describes the descriptors without the full id list.

### M3 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-mediator-analyzers-tests/send-scope-analyzer-tests.cs:109

Opportunity. The TWM016 rule for abstract and interface arguments, and an unscoped handler published through a scoped publisher, had no test. Fixed: Twm016_InterfaceArgument_ReportsUnscopedHandlerUntilClientHasAMatch checks that an INotification argument and a concrete Note are both reported with 'unscoped' in the message, and that only the concrete call is reported once the client pipeline handles another implementation. The assertions match the logic in AnalyzePublish.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:191

Violation, constructed. TWM016 can reject a valid Publish when the static type is an unsealed concrete base notification. Trigger (constructed): Note is non-abstract and unsealed and is handled only in ServerPipeline, Derived : Note is handled in ClientPipeline, and code calls client.Publish(note) with a Note variable that holds a Derived. Impact: a false build error; a cast to object is the workaround. Fix: before reporting, also accept a binding in the current pipeline whose notification type derives from an unsealed static type. Recurrence: an analyzer test with that shape. Rationale for wontfix: constructed trigger, recorded once; round 1 found no org repo with a notification that derives from another concrete notification.

## Reviewer notes

Reviewed the delta since round 1 (30f790f4..41b96879): the diagnostics guide, the beta.14 release notes, the Purpose region in diagnostic-descriptors.cs, the new TWM016 test, and the updated results in work.md. Read AnalyzePublish and its caller again to check the new test against the code. An INotification argument matches a binding through the second assignability test, a binding in the publisher's own pipeline ends the check without a report, and an unscoped handler is named 'unscoped' in the message, so the test's expectations follow from the code. The new prose agrees with the analyzer's behavior. The delta changes no analyzer logic and weakens no existing test. The recorded results cover the fix pass with 21 passing tests in the changed class. M1, M2 and M3 are fixed, M4 stays wontfix as a constructed trigger, and there are no new findings.
