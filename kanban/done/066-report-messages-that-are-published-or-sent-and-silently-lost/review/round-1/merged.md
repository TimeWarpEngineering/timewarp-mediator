# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: ab4b803445584f47acf55735843adc2af1da5cbb..30f790f46ca8196d7d21b53c2d419d50d3ae955b
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity. The notes for the unreleased 15.0.0-beta.14 do not mention TWM015 or TWM016. Trigger (produced): the source version is 15.0.0-beta.14, that release is not tagged, and its notes already describe TWM014 and the wider TWM004. Both new rules are errors by default, so a host that upgrades can fail to build with no upgrade note. Impact: a consumer such as timewarp-architecture, which publishes through IPublisher<ClientPipeline>, meets an unexplained build error. Fix: add a short paragraph saying what TWM015 and TWM016 report, that TWM016 runs only in a generator host, and how to resolve each one (add the message interface or cast to object; publish through the pipeline that has the handlers). Recurrence: none proposed; this is a judgment per release.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: documentation/diagnostics.md:66

Opportunity, drift. The TWM004 section still says `Send(object)` is never reported and throws NoHandlerException at runtime. TWM015 now reports `Send(object)` when the argument is a class or struct with no message interface. Trigger (produced): a reader follows the TWM004 help link. Impact: the page contradicts its own TWM015 section. Fix: say that TWM004 does not check `Send(object)`, and point to TWM015 for non-message arguments. In the same pass, add TWM015 and TWM016 to the id list in the Purpose region at source/timewarp-mediator-analyzers/diagnostic-descriptors.cs:2, which stops at TWM014, or replace that list with wording that names no ids. Recurrence: task 070 keeps the id list in one place and adds a test for the table; it does not check this prose.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-mediator-analyzers-tests/send-scope-analyzer-tests.cs:65

Opportunity. The only TWM016 test publishes concrete classes. The Design region also states a rule for abstract and interface arguments (consider possible implementations), implemented by the second assignability test at request-handler-analyzer.cs:190-191, and nothing exercises it. A handler in the unscoped pipeline published through a scoped publisher is also untested. Trigger (produced): any later edit to that condition, such as the planned task 067 work on the symbol walk. Impact: `client.Publish(notification)` with an INotification or abstract parameter could stop being reported, or be reported wrongly, with every test green. TWM004 already has the matching interface tests. Fix: in a generator host, add an interface or abstract argument whose only bound implementation is in another pipeline (reported), the same argument with a bound implementation in the current pipeline (not reported), and an unscoped handler published through IPublisher<ClientPipeline> (reported, message names 'unscoped'). Recurrence: those tests.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:191

Violation, constructed. TWM016 can reject a valid Publish when the static type is an unsealed concrete base notification. Trigger (constructed): Note is a non-abstract, unsealed notification handled only in ServerPipeline, Derived : Note is handled in ClientPipeline, and code calls client.Publish(note) with a Note variable that holds a Derived. The IsConcrete test skips the Derived binding, so the analyzer reports an error, although the generated Publish matches on the runtime type and runs the Derived handler. A text search of the org repos found no notification type that derives from another concrete notification. Impact: a false build error; a cast to object is the workaround. Fix: before reporting, also accept a binding in the current pipeline whose notification type derives from an unsealed static type. Recurrence: an analyzer test with that shape. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

Reviewed task 066 (TWM015 for non-message arguments, TWM016 for a Publish whose handlers are all in other pipelines) at 30f790f4. The code does what the task asks, and the goal restatement matches the task, so there is no misread to record. I found no bug that an org repo hits.

Three small findings are open and need a fix pass:
- M1: the notes for the unreleased 15.0.0-beta.14 do not mention the two new build errors.
- M2: diagnostics.md still says `Send(object)` is never reported, and the Purpose region in diagnostic-descriptors.cs omits the new ids.
- M3: the Design rule for abstract and interface arguments, and the case of an unscoped handler with a scoped publisher, have no TWM016 test.

M4 is a false positive on a constructed setup: an unsealed concrete base notification with a derived handler in the current pipeline. It is recorded once as wontfix. No org repo declares a derived notification type.

I ran no build, test, audit or targeted command. This was a read of the diff, the analyzer and generator binding code, the recorded results, the task 058 findings, and Publish use in the org's repos. The record shows a clean build, 20 of 20 SendScopeAnalyzerTests and a passing audit. It shows no full test run, so CI is the check for the other test projects.

Follow-ups:
- `Publish` of a request type that is not a notification still does nothing and gets no report. The task limits TWM015 to types with no message interface, so this is not a finding.
- Task 070 edits the same diagnostics table, descriptors and Unshipped file, so expect a merge conflict.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
