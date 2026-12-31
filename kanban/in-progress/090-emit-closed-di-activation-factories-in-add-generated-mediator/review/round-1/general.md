# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7ec8767ce144a7b17c8e4b66e3e6e18c861ab247..f7fbfc545d37adf79ab0c767706e789ea3d62361
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/readme.md:60

Opportunity. The factory registrations change two things consumers can see, and no document says so. (1) ServiceProviderOptions.ValidateOnBuild cannot look inside a factory, so a missing handler or behavior dependency no longer fails at BuildServiceProvider; it fails when the handler is first resolved. A scratch check confirmed the difference for a handler with an unregistered dependency: the stock registration throws AggregateException on build, the generated one passes. (2) ServiceDescriptor.ImplementationType is null for these services. Trigger (produced): 13 org test files combine ValidateOnBuild = true with AddGeneratedMediator. In timewarp-state, tests/timewarp-state-tests/architecture/add-timewarp-state-blazor-tests.cs:11 states 'A handler whose services are missing fails ValidateOnBuild', which stops being true for factory-registered handlers. tests/timewarp-state-plus-tests/features/persistence/plus-host-tests.cs:34 asserts ImplementationType == typeof(LoadPersistentStateRequestHandler), which should fail on upgrade. Impact: a startup check silently weakens and a downstream test breaks without explanation. Fix: the factories are what the task asks for, so keep them. State both effects in this readme section and in the Registration section of documentation/architecture.md, and add an entry to documentation/release-notes/15.0.0-beta.14.md, which does not mention this change at all. Tell consumers to resolve each handler from a scope in a test instead of relying on ValidateOnBuild. Recurrence: a test in activation-factory-tests.cs that pins the ValidateOnBuild behavior.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-mediator-generators/mediator-emitter.activation.cs:47

Opportunity. The ambiguous-constructor branch has no test. The readme promises that conflicting resolvable overloads throw on resolution, and lines 47-63 emit that check, but Overloads_UseTheLongestResolvableConstructor covers only Handler() against Handler(string), where the shorter parameter list is a subset. Trigger: a handler with constructors (A) and (B), both services registered. Impact: a regression in the emitted 'selected is ...' condition would silently pick one constructor where stock DI throws. Fix: add a case with two disjoint single-parameter constructors. With both services registered, expect InvalidOperationException; with only one registered, expect that constructor to be used. Recurrence: that test.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:74

Violation, constructed. An unresolved type nested in a generic or array parameter does not fall back to stock DI, although the readme says unresolved parameters do. Read rejects TypeKind.Error only at the top level, and CanName accepts an error type as a type argument or array element. Trigger (constructed): a handler constructor taking IEnumerable<GenOptions>, where another source generator emits GenOptions; a text scan of 1,093 org handler and behavior constructors found none. Impact: the host build fails with CS0246 and CS1503 in MediatorServiceCollectionExtensions.g.cs, reproduced in a scratch check. The top-level GenOptions case falls back correctly. Fix: return false from CanName when type.TypeKind is TypeKind.Error. Recurrence: a compilation test using the additionalGenerator overload of HostCompiler. Constructed trigger, recorded once; does not block.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:56

Violation, constructed. The type of a keyed-service key is not checked for accessibility. Trigger (constructed): a public handler in a member assembly with [FromKeyedServices(K.X)], where K is an internal enum; a search found no FromKeyedServices use on an org handler constructor. Impact: the emitted (global::Lib.K)(1) fails the host build with CS0122, reproduced in a scratch check. A typeof(InternalType) key takes the same unchecked path. Fix: call CanName on argument.Type and on a typeof key symbol, and return default when either fails, so the handler falls back to stock DI. Recurrence: a compilation test with an internal enum key in a member assembly. Constructed trigger, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:64

Violation, constructed. A nullable parameter with no default value is treated as optional. Stock DI ignores nullable annotations and throws when the service is missing. The task asks for standard DI rules and GetRequiredService when a parameter has no default value, though its wording on nullable parameters is loose, and the readme documents the choice made here. Trigger (constructed): Handler(List<string>? log) with no registration; a text scan of 1,093 org handler and behavior constructors found no nullable parameter without a default. Impact: the handler receives null where stock DI throws InvalidOperationException, reproduced in a scratch check. With overloads, a constructor whose nullable service is unregistered also counts as resolvable, so a different constructor can win than under stock DI. Fix: set the fallback only when HasExplicitDefaultValue is true, and drop 'Nullable and' from the readme sentence. Recurrence: a test that a missing nullable dependency without a default throws. Constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full product and test diff at f7fbfc54 against the task, the implementer restatement and the recorded Results. The restatement repeats the task's requirements, so there is no misread.

What holds: dispatcher, chain and HandlerCache registrations are direct factories with unchanged lifetimes. Constructor data is value-equatable, so it fits the incremental pipeline. Closed behaviors substitute type arguments by ordinal from the closed model. Overload selection follows the stock container's order: longest first, with a conflict only against the constructor already selected. Unsupported shapes fall back to the type registration, and the readme lists them. The BannedSymbols.txt additions match the audit --fix baseline and were not treated as a finding.

What does not: consumer-visible effects of factory registration are undocumented (M1), and the ambiguity branch is untested (M2). Three edge cases misbehave but have no org trigger (M3, M4, M5).

Targeted check: one 'dotnet run' of a scratch project in /tmp against the built generator DLL, to test the suspected nested unresolved type, internal key type, nullable parameter and ValidateOnBuild behavior. All four reproduced. The scratch folder was deleted. Org usage was checked with a text scan of the org's master worktrees.

Recorded gates: the build, 10 filtered tests, NativeAOT samples and audit are recorded as passing. The full test suite is left to CI, and its checklist item is honestly left unticked.
