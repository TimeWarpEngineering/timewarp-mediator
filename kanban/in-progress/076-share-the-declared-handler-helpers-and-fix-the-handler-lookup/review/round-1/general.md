# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c0a8de2d2895749726d13c760ac63acb7d556417..168d8b60e0d5e49551be6fc3681afd3b774f756f
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-analyzers/handler-type-name.cs:143

Violation of a stated contract. TryResolve looks only in request.ContainingAssembly, so a handler that the host generates for a library's request is reported missing. Trigger: a [MediatorAssembly] library declares App.Ping with a GeneratedHandlerAttribute naming PingHandler, and another generator emits App.PingHandler into the host. Impact: the host build fails with a false TWM012 ('does not exist after generation'), although the generated mediator compiles against that handler. Intent source: the Design region of tests/timewarp-mediator-analyzers-tests/generated-handler-analyzer-tests.cs says a library does not report a missing type 'because the host is where that type is generated'. The IsHost guard at message-graph-builder.handlers.cs:85 exists for that case, and documentation/diagnostics.md:124 and the beta.5 release notes say the same. Check: one targeted command, a scratch host compile through HostCompiler using the already built DLLs, run because I suspected this regression. This build gives TWM012 for both a generated and a hand-written host handler. Builds without the change (worktrees for tasks 070, 082 and 083) give no diagnostics. No org repo was found with this setup (timewarp-state emits the handler in the request's own assembly), so severity is suggestion; it stays open because the code now contradicts the contract stated in this tree. Fix: keep the request's assembly first, then fall back to the host: request.ContainingAssembly.GetTypeByMetadataName(name) ?? compilation.Assembly.GetTypeByMetadataName(name), passing the compilation into TryResolve. Do not go back to the compilation-wide lookup. If own-assembly-only is the intended contract instead, correct diagnostics.md and the test Design region, and revisit the library silence rule. Recurrence: a compilation test with the request in a referenced library and the handler emitted into the host by a second generator, asserting no TWM012 and no errors.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-mediator-analyzers/request-pattern.templates.cs:7

Opportunity. The Design sentence 'The interface's IRequest<T> argument is the response; IRequest alone is void.' describes TryReadResponse, which this change removed from the file. The rule now lives in RequestSymbols.TryGetResponse. Trigger: reading this file's Design region today. Impact: the region explains code that is not in the file, and request-symbols.cs has no Design region stating the rule. Fix: move the sentence to a Design region in request-symbols.cs and delete it here. Recurrence: none needed once the rule sits beside its one implementation.

## Reviewer notes

Reviewed the full source and test diff against the task, the goal restatement, and findings RR-analyzer-03, -05 and -06 from task 058. Read the callers in the analyzer graph builder, the pattern reader and analysis, the generator's candidate extractor, the scratch compilation for referenced assemblies, and the HostCompiler test helper. The shared helpers keep the old behavior: attribute ancestry, named constructor arguments (including present-but-invalid values), typed response before void, and handler interface matching. The generator project links the new file. The interface-includes-itself branch in TryGetResponse affects only patterns, because the other callers exclude interfaces. The new collision test covers the reported defect and runs the analyzer. The one behavior problem is M1: own-assembly-only lookup rejects a handler generated in the host for a library's request, which the documentation and a test Design region describe as supported. M2 is a Design sentence left behind by the move. The org's only real derived attribute, ReducerAttribute in timewarp-state, is unaffected because its handler is emitted in the request's own assembly. The recorded results cover the build, the handler and pattern compilation tests and the audit; no analyzer test project run is recorded, which CI has to cover.
