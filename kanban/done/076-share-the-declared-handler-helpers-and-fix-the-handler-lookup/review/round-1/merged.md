# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c0a8de2d2895749726d13c760ac63acb7d556417..168d8b60e0d5e49551be6fc3681afd3b774f756f
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/handler-type-name.cs:143

Violation of a stated contract. TryResolve looks only in request.ContainingAssembly, so a handler that the host generates for a library's request is reported missing. Trigger: a [MediatorAssembly] library declares App.Ping with a GeneratedHandlerAttribute naming PingHandler, and another generator emits App.PingHandler into the host. Impact: the host build fails with a false TWM012 ('does not exist after generation'), although the generated mediator compiles against that handler. Intent source: the Design region of tests/timewarp-mediator-analyzers-tests/generated-handler-analyzer-tests.cs says a library does not report a missing type 'because the host is where that type is generated'. The IsHost guard at message-graph-builder.handlers.cs:85 exists for that case, and documentation/diagnostics.md:124 and the beta.5 release notes say the same. Check: one targeted command, a scratch host compile through HostCompiler using the already built DLLs, run because I suspected this regression. This build gives TWM012 for both a generated and a hand-written host handler. Builds without the change (worktrees for tasks 070, 082 and 083) give no diagnostics. No org repo was found with this setup (timewarp-state emits the handler in the request's own assembly), so severity is suggestion; it stays open because the code now contradicts the contract stated in this tree. Fix: keep the request's assembly first, then fall back to the host: request.ContainingAssembly.GetTypeByMetadataName(name) ?? compilation.Assembly.GetTypeByMetadataName(name), passing the compilation into TryResolve. Do not go back to the compilation-wide lookup. If own-assembly-only is the intended contract instead, correct diagnostics.md and the test Design region, and revisit the library silence rule. Recurrence: a compilation test with the request in a referenced library and the handler emitted into the host by a second generator, asserting no TWM012 and no errors.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/request-pattern.templates.cs:7

Opportunity. The Design sentence 'The interface's IRequest<T> argument is the response; IRequest alone is void.' describes TryReadResponse, which this change removed from the file. The rule now lives in RequestSymbols.TryGetResponse. Trigger: reading this file's Design region today. Impact: the region explains code that is not in the file, and request-symbols.cs has no Design region stating the rule. Fix: move the sentence to a Design region in request-symbols.cs and delete it here. Recurrence: none needed once the rule sits beside its one implementation.

## Reviewer summary

Round 1 review of task 076 at 168d8b60: two findings are open, so it needs a fix pass.

The change does what the task asked. Declared handlers now resolve in the request's own assembly, in both the analyzer and the generator. The four repeated comparisons live in one linked file, request-symbols.cs. The new two-reference test runs the analyzer as well as the generator, so the old lookup would have failed it with TWM012. The goal restatement matches the task, so there is no misread to record. Leaving the optional getter reader in place is explained in the notes.

M1 (suggestion): the new lookup never checks the host. When a library declares the request and the host generates its handler in the same namespace, the build now fails with a false TWM012. The diagnostics documentation and the analyzer test's Design region both describe that setup as supported. I compiled that host once in a scratch project outside the repo, using the already built DLLs. This build reported TWM012. Three sibling worktree builds without the change (tasks 070, 082 and 083) reported nothing. I found no org repo that uses this setup today; timewarp-state emits its handler in the request's own assembly. The task's source review assumed the handler is always in the request's assembly, which is why the spec led here.

M2 (nit): one Design sentence describes code that moved to another file.

I did not run the build, the test suite or the audit. The implementer recorded a clean build, 34 passing handler and pattern compilation tests, and a passing audit. The record does not list a run of timewarp-mediator-analyzers-tests, so CI has to cover that project. I added a review note to work.md and deleted the scratch project.

## Reviewer detail

fix pass needed for open findings M1, M2
