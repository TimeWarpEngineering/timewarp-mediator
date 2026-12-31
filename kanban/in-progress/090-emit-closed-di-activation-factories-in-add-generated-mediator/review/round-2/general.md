# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: f7fbfc545d37adf79ab0c767706e789ea3d62361..91a58417a986dd35e758ba8749b2ecbe3c6cfb9f
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-mediator-generators/readme.md:69

Opportunity. The factory registrations hid missing handler and behavior dependencies from ValidateOnBuild and set ServiceDescriptor.ImplementationType to null, and no document said so. Fixed in e624c88a: the generator readme, the Registration section of documentation/architecture.md and documentation/release-notes/15.0.0-beta.14.md state both effects and tell consumers to resolve each concrete handler and closed behavior from a scope in a test. ValidateOnBuild_DefersMissingFactoryDependencyUntilResolution pins the null ImplementationType, the successful provider build and the failure at first resolution.

### M2 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-mediator-generators-compilation-tests/activation-factory-tests.cs:82

Opportunity. The emitted ambiguous-constructor branch had no test. Fixed in e624c88a: DisjointOverloads_SelectOneServiceAndRejectAmbiguity uses a handler with (List<string>) and (string) constructors. With only the string registered it expects the string constructor to run. With both registered it expects InvalidOperationException containing 'Ambiguous constructors', which only the generated branch produces.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:74

Violation, constructed. An unresolved type nested in a generic or array parameter does not fall back to stock DI, although the readme says unresolved parameters do. Trigger (constructed): a handler constructor taking IEnumerable<GenOptions>, where another source generator emits GenOptions; the round 1 scan of org handler and behavior constructors found none. Impact: the host build fails with CS0246 and CS1503. Fix: return false from CanName when type.TypeKind is TypeKind.Error. Recurrence: a compilation test using the additionalGenerator overload of HostCompiler. Rationale: constructed trigger, recorded once; does not block.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:56

Violation, constructed. The type of a keyed-service key is not checked for accessibility. Trigger (constructed): a public handler in a member assembly with [FromKeyedServices(K.X)], where K is an internal enum; the round 1 search found no FromKeyedServices use on an org handler constructor. Impact: the host build fails with CS0122. Fix: call CanName on argument.Type and on a typeof key symbol, and return default when either fails. Recurrence: a compilation test with an internal enum key in a member assembly. Rationale: constructed trigger, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/activation-constructor.cs:64

Violation, constructed. A nullable parameter with no default value is treated as optional, where stock DI throws when the service is missing. The readme documents the choice made here. Trigger (constructed): Handler(List<string>? log) with no registration; the round 1 scan of org handler and behavior constructors found no nullable parameter without a default. Impact: the handler receives null instead of an InvalidOperationException, and overload selection can differ from stock DI. Fix: set the fallback only when HasExplicitDefaultValue is true, and drop 'Nullable and' from the readme sentence. Recurrence: a test that a missing nullable dependency without a default throws. Rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the delta from f7fbfc54 to 91a58417: three documentation edits, two new tests with their shared source, and the kitchen record. The fix pass changed no generator source.

Documentation: the new text matches the emitted code. Supported shapes register through a factory, so ImplementationType is null, and required parameters go through GetRequiredService at resolution. The advice to resolve concrete handlers and closed behaviors is right, because handler and behavior interfaces are not registered and resolving the dispatcher does not run those factories. The link from architecture.md points to an existing readme heading. The packed readme gained no relative links. The release note belongs in beta.14: the source version is 15.0.0-beta.14 and the latest local tag is beta.13.

Tests: I traced both new tests through the emitter. The two constructors have equal parameter counts and disjoint types, so the second choice emits the conflict check against the first. That gives the string constructor when only string is registered and the ambiguity exception when both are. The ValidateOnBuild test checks the descriptor, the successful provider build and the later failure that names System.String.

Recorded results: they cover the delta with a clean build, 5 passing cases (which matches the cases in the file) and a passing audit. The full suite is left to CI. The restated goal still matches the task, so there is no misread to record. No targeted command was needed, and there are no new findings.
