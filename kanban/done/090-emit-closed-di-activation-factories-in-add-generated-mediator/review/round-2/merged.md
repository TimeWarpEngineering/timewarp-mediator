# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: f7fbfc545d37adf79ab0c767706e789ea3d62361..91a58417a986dd35e758ba8749b2ecbe3c6cfb9f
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
| nit | 0 | 0 | 3 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-mediator-generators/readme.md:69

Opportunity. The factory registrations hid missing handler and behavior dependencies from ValidateOnBuild and set ServiceDescriptor.ImplementationType to null, and no document said so. Fixed in e624c88a: the generator readme, the Registration section of documentation/architecture.md and documentation/release-notes/15.0.0-beta.14.md state both effects and tell consumers to resolve each concrete handler and closed behavior from a scope in a test. ValidateOnBuild_DefersMissingFactoryDependencyUntilResolution pins the null ImplementationType, the successful provider build and the failure at first resolution.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-mediator-generators-compilation-tests/activation-factory-tests.cs:82

Opportunity. The emitted ambiguous-constructor branch had no test. Fixed in e624c88a: DisjointOverloads_SelectOneServiceAndRejectAmbiguity uses a handler with (List<string>) and (string) constructors. With only the string registered it expects the string constructor to run. With both registered it expects InvalidOperationException containing 'Ambiguous constructors', which only the generated branch produces.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-generators/activation-constructor.cs:74

Violation, constructed. An unresolved type nested in a generic or array parameter does not fall back to stock DI, although the readme says unresolved parameters do. Trigger (constructed): a handler constructor taking IEnumerable<GenOptions>, where another source generator emits GenOptions; the round 1 scan of org handler and behavior constructors found none. Impact: the host build fails with CS0246 and CS1503. Fix: return false from CanName when type.TypeKind is TypeKind.Error. Recurrence: a compilation test using the additionalGenerator overload of HostCompiler. Rationale: constructed trigger, recorded once; does not block.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-generators/activation-constructor.cs:56

Violation, constructed. The type of a keyed-service key is not checked for accessibility. Trigger (constructed): a public handler in a member assembly with [FromKeyedServices(K.X)], where K is an internal enum; the round 1 search found no FromKeyedServices use on an org handler constructor. Impact: the host build fails with CS0122. Fix: call CanName on argument.Type and on a typeof key symbol, and return default when either fails. Recurrence: a compilation test with an internal enum key in a member assembly. Rationale: constructed trigger, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-generators/activation-constructor.cs:64

Violation, constructed. A nullable parameter with no default value is treated as optional, where stock DI throws when the service is missing. The readme documents the choice made here. Trigger (constructed): Handler(List<string>? log) with no registration; the round 1 scan of org handler and behavior constructors found no nullable parameter without a default. Impact: the handler receives null instead of an InvalidOperationException, and overload selection can differ from stock DI. Fix: set the fallback only when HasExplicitDefaultValue is true, and drop 'Nullable and' from the readme sentence. Recurrence: a test that a missing nullable dependency without a default throws. Rationale: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 2 is done with no open findings. The disposition is accepted-exceptions.

M1 is fixed. The generator readme, the Registration section of documentation/architecture.md and the beta.14 release notes now say that factory descriptors have a null ImplementationType and that ValidateOnBuild cannot see a missing dependency inside a factory. They tell consumers to resolve each concrete handler and closed behavior from a scope in a test. A new test pins the behavior.

M2 is fixed. A new test covers a handler with two disjoint single-parameter constructors. With only the string registered, that constructor is used. With both services registered, resolution throws the ambiguity error.

M3, M4 and M5 stay wontfix. They are real defects, but no org handler or behavior triggers them. The fix pass changed no generator code, so they behave as recorded in round 1.

I ran no builds, tests or audits; this was a read of the fix delta and the recorded results. The implementer recorded a clean build, all 5 ActivationFactoryTests cases passing and a passing audit.

Follow-ups:
- CI must confirm the full test suite. It was not run locally, and its checklist item in task.md is still unticked.
- When timewarp-state upgrades to beta.14, the ImplementationType assertion in its plus-host-tests.cs should fail and will need updating. The release notes say what to check instead.

I added the round 2 result, final counts and disposition to work.md and left the file unstaged.
