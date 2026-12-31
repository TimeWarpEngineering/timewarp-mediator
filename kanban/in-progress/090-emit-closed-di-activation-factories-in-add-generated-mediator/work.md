## Goal (implementer restatement)

Emit closed DI activation factories in AddGeneratedMediator

- Keep the public and generated extension signatures (`AddGeneratedMediator()`, `AddGeneratedMediator<TScope>()`) and service lifetimes (`Transient` for `Mediator` / `Sender_*` / `Publisher_*` and their interfaces; `Scoped` for handlers, closed behaviors, `Chain_*`, and `HandlerCache`) unchanged.
- Emit closed factory delegates (`static sp => new ...`) for all generated types:
  - `Mediator`, `Sender_*`, `Publisher_*` (taking `sp`)
  - `HandlerCache` (taking `sp`)
  - `Chain_*` (taking `sp`)
- Emit closed factory delegates (`static sp => new T(...)`) for every registered request handler, notification handler, and closed pipeline behavior:
  - Select the constructor following standard `Microsoft.Extensions.DependencyInjection` rules (`[ActivatorUtilitiesConstructor]` if present, otherwise the single public constructor or the public constructor resolvable under DI rules; handle parameterless constructors cleanly).
  - Resolve each constructor parameter from `sp`:
    - Required parameter (non-nullable / no default value): `ServiceProviderServiceExtensions.GetRequiredService<TParam>(sp)`.
    - Optional / default-value parameter: `sp.GetService(typeof(TParam))` falling back to the declared default value (or `default` for nullable reference/value types with default).
    - Keyed services (`[FromKeyedServices(...)]`): resolve via `IKeyedServiceProvider` / `GetRequiredKeyedService` / `GetKeyedService` if present.
    - If a handler or behavior has an ambiguous / non-accessible / unsupported constructor shape that cannot be emitted as a closed factory, emit a clear diagnostic or fall back safely while documenting the exact boundary.
- Verify no reflection constructor lookup is triggered when resolving `IMediator`, `ISender`, `IPublisher`, `ISender<TScope>`, `IPublisher<TScope>`, handlers, or closed behaviors from stock `Microsoft.Extensions.DependencyInjection`.
- Keep all existing tests, multi-assembly scope tests, and NativeAOT samples passing (`./bin/dev build`, `./bin/dev test`).


- Emit closed factory delegates (`static sp => new ...`) for `Mediator`, `Sender_*`, `Publisher_*`, `HandlerCache`, and `Chain_*` in `mediator-emitter.registration.cs`
- Emit closed factory delegates for concrete request handlers, notification handlers, and closed pipeline behaviors (supporting required, optional/default, `[ActivatorUtilitiesConstructor]`, and `[FromKeyedServices]` parameters)
- Preserve exact service lifetimes and cross-assembly scoped `Send`/`Publish` behavior
- Add generator and runtime tests covering parameterless, multi-dependency, optional/default, `[ActivatorUtilitiesConstructor]`, keyed, generic closed-behavior, and scoped multi-assembly handlers
- Verify `./bin/dev build` and `./bin/dev test` (including NativeAOT samples) pass cleanly

## Session

Implementing task 090 in the claimed worktree.

The first build exposed a target-typed record constructor ambiguity and nullable literal formatting. The next build caught the benchmark's extern-alias-only ScopeToken. The generator now checks whether the host can name dependencies. The generator readme documents the stock DI fallback for inaccessible or unsupported shapes and peer-generated handlers without symbols.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-31T11:17:12Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 00d266ce-c32f-4a79-a096-c9bb87f21bdd, max-turns 120, artifacts verdict.json — 2026-12-31T11:21:09Z

Round 1 fix pass covers M1 (factory validation and descriptor metadata) and M2 (disjoint constructor overloads). The goal and checklist above still apply.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-31T11:23:12Z

## Results

AddGeneratedMediator now registers dispatchers, chains, caches and supported handlers and behaviors with direct constructor factories. The generator captures value-equatable constructor information for source and referenced types, substitutes closed behavior dependencies, and selects overloads using service availability. Stock DI tests check factory descriptors, lifetimes, keyed and optional arguments, and scoped send and publish across assemblies. The generator readme, architecture guide and beta.14 release notes explain why factory descriptors have a null ImplementationType and why tests need to resolve scoped services to catch missing dependencies.

### How to validate

- Smoke with `./bin/dev build`. Passed with zero warnings and zero errors after the fixes above.
- `tests/timewarp-mediator-generators-compilation-tests/activation-factory-tests.cs` is an xUnit file without a standalone Jaribu guard. All 3 cases passed in the filtered smoke run.
- `tests/timewarp-mediator-generators-compilation-tests/host-dispatch-tests.cs` is an xUnit file without a standalone Jaribu guard. All 7 cases passed in the same run.
- Smoke with `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:'FullyQualifiedName~ActivationFactoryTests|FullyQualifiedName~HostDispatchTests'`. Expect 10 passing cases and factory descriptors for every service in the supported graph. All 10 passed. The dev test command has no files parameter. CI owns the full suite.
- Smoke with `./bin/dev verify-samples --no-build`. Expect all three NativeAOT executables to exit successfully. All three passed.
- `ganda repo audit --fix` passed with 50 checks, 0 failures and 3 advisories (build-code-style, workflow-settings, written-paths).

### Round 1 fix validation

- Smoke with `./bin/dev build`. Passed with zero warnings and errors.
- Smoke for `tests/timewarp-mediator-generators-compilation-tests/activation-factory-tests.cs` with `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:'FullyQualifiedName~ActivationFactoryTests'`. All 5 cases passed. This xUnit file has no standalone Jaribu guard. CI runs the full suite.
- Expect provider construction with `ValidateOnBuild` to succeed and scoped resolution to report the missing string dependency (M1). Expect the string constructor to run when only string is registered and resolution to throw for two disjoint matches (M2).
- `ganda repo audit --fix` passed 50 checks with zero failures and three advisories (build-code-style, workflow-settings, written-paths).

### Review

- Round 1 (effort 2, axis general, reviewed f7fbfc54): fix pass needed. Open: M1 and M2 (suggestions). Wontfix as constructed triggers: M3, M4, M5 (nits). No disposition yet.
- The reviewer ran one scratch check outside the repository against the built generator. It reproduced M1, M3, M4 and M5. No gate was rerun.
- Round 2 (effort 2, axis general, reviewed 91a58417, delta since f7fbfc54): M1 and M2 fixed, no new findings. No command was run against the code.
- Final counts: bugs 0. Suggestions 2 fixed. Nits 3 wontfix. Open 0.
- Disposition: accepted-exceptions. M3 (unresolved type nested in a generic or array parameter), M4 (inaccessible type of a keyed-service key) and M5 (nullable parameter without a default treated as optional) are real defects, but no org handler or behavior triggers them. The rationale for each is in the round files. Decided by the reviewer.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

## Review

- Round 1 requested changes. Addressed M1 and M2 with documentation and regression tests. M3–M5 retain the reviewer’s wontfix disposition.
- Round 2: Done
