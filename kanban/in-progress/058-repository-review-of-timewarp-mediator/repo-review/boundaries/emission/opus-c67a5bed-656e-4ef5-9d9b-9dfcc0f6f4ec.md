# Boundary review: `emission`

- Reviewer: claude-opus-5-6 / c67a5bed-656e-4ef5-9d9b-9dfcc0f6f4ec. The inventory unit ran on the same model in another session.
- Snapshot: 202c76e8, read in the source checkout. No build, test run, or scratch compile was made for this unit.
- Owned files: 38 of 38 read (9 emitter files, 29 files in `tests/timewarp-mediator-generators-tests/`).
- Paths below are relative to `source/timewarp-mediator-generators/` unless they start with `source/`, `tests/`, or a repository name.

## Real emitted output used as evidence

No generated file is checked in here, so two org consumers' build output was read:

- **Architecture host:** `timewarp-architecture/master/artifacts/generated/web-application/.../Mediator.g.cs`. It has 91 requests, all with a chain. `Directory.Packages.props:222` pins the generator at 15.0.0-beta.13.
- **Ganda host:** `timewarp-ganda/master/artifacts/generated/ganda-repo/.../Mediator.g.cs`. It has 36 requests, none with a chain. `Directory.Packages.props:41` pins the generator at 15.0.0-beta.12.

Both come from published versions, not from this snapshot (15.0.0-beta.14). The parts cited below (chain steps, static `Dispatch_*`, typed `Send`) have the form the snapshot's emitters print. Sizes are counts from those files.

## Findings

No Violation with a produced trigger was found. The three Violations need input that no org repository has today, and each says so.

### RR-emission-01

**Violation, constructed. A struct behavior is accepted and woven, and the emitted registration cannot compile.**

- Location: `mediator-emitter.chain.cs:38-41`, `:94-104`; `mediator-emitter.registration.cs:199`
- Trigger (constructed): `[assembly: MediatorBehavior(typeof(StampBehavior<,>))]` where `StampBehavior` is a struct. A search of the org's `master` checkouts found no struct behavior or handler.
- Evidence:
  - `candidate-graph.cs:230` rejects a behavior only when it implements no pipeline interface. The extractor does not look at its type kind (`candidate-extractor.cs:132-183`), so a struct is woven.
  - The registration prints `ServiceCollectionServiceExtensions.AddScoped<TService>(services)`. That method has `where TService : class` (read from the DI abstractions 10.0.9 assembly), so a struct argument is CS0452.
  - A struct handler never reaches the emitter: `candidate-extractor.cs:222` requires `TypeKind.Class`.
- Impact: the user sees a constraint error inside a `.g.cs` file instead of a TWM diagnostic. The value-type branch of the chain has no input that compiles, so it is dead code. The Design regions still describe it (`mediator-emitter.cs:22`, `mediator-emitter.chain.cs:8`).
- Fix: delete the value-type branch in `EmitChain` and `EmitChainStep` and its Design sentences. Report a struct behavior where TWM010 is reported today.
- Recurrence: a struct-behavior test in the compilation tests that expects the diagnostic.

### RR-emission-02

**Violation, constructed. A nullable reference response loses its annotation in the emitted code.**

- Location: `mediator-emitter.cs:138`, `:264-268`, `:389`; `mediator-emitter.publish.cs:260`; the type string comes from `type-model.cs:187`
- Trigger (constructed): `IRequest<string?>` with `IRequestHandler<T, string?>`. A search of ten org repositories that use the mediator found no such request.
- Evidence: the emitters print `TypeModel.FullyQualified`, made with `SymbolDisplayFormat.FullyQualifiedFormat`. That format has no nullable reference modifier, so `string?` prints as `string`. The file starts with `#nullable enable`, so the assignment `ValueTask<string> pending = handler.Handle(...)` converts from `ValueTask<string?>`.
- Impact:
  - The compiler should report CS8619 in generated code, which is a build error in a host with `TreatWarningsAsErrors`. This is read from the emitter and the language rules; it was not compiled.
  - The typed `Mediator.Send(T)` declares a non-null result, so a caller gets no warning when it dereferences a null.
- Fix: keep the nullable modifier in the printed response type, and leave it out inside `typeof(...)`, where an annotated reference type is not legal. The type key does not change.
- Recurrence: a `NullableResponse` row in `ShapeMatrixTests`. That test already fails on any warning and compiles with nullable enabled.

### RR-emission-03

**Violation, constructed. The registration names the dispatcher types without `global::`.**

- Location: `mediator-emitter.registration.cs:119-122`, `:156-157` (used at `:161-164`)
- Trigger (constructed): a host whose generated namespace is `Acme.Generated` and which has a type or namespace `Acme.Acme`. The name `Acme.Generated.Mediator` then binds to the inner `Acme`. No org host has that shape.
- Evidence: these eight uses print `ns + ".Mediator"`, `".Sender_"`, or `".Publisher_"` with no `global::`. The chain and `HandlerCache` registrations in the same file add it (`:211`, `:217`), and every type printed through `Fq` has it.
- Impact: the host does not compile, and the error points into a `.g.cs` file.
- Fix: build the qualified dispatcher name once, with `global::`, and use it at all of these sites. The literal `...ServiceProviderServiceExtensions.GetRequiredService<` is also written 12 times across three emitter files, while `EmitHandlerResolve` (`mediator-emitter.publish.cs:297`) has one caller. One small set of name constants would cover both.
- Recurrence: a compilation test with a generated namespace whose first segment is also a nested name.

### RR-emission-04

**Opportunity (deletion). Every request without behaviors gets a public static `Dispatch_*` that nothing calls.**

- Location: `mediator-emitter.publish.cs:279-293`; intent at `mediator-emitter.cs:8`, `:29-30`
- Trigger: any request with no behavior. All 36 requests in the ganda host are like this.
- Evidence:
  - `AppendInstanceCall` (`mediator-emitter.cs:316-336`) goes through `HandlerCache` for these requests. Only a chained request calls its `Dispatch_*`.
  - The Design region calls the method the prototype that interceptors target. No interceptor exists in this repository or in the org's checkouts.
  - Callers found: the benchmark row `call-site-inlining` (`tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:137`). `type-switch-tests.cs:72` checks the names. The `timewarp-state` test that checks a `Dispatch_*` name does so for a chained request.
  - The recorded numbers do not favor the prototype: 22.965 ns against 12.218 ns for interface `Send` and 9.919 ns for typed `Send` (`kanban/done/023-.../task.md:148-153`).
- Impact: 576 of 1,624 lines in the ganda host's `Mediator.g.cs` are these methods. They are also a second dispatch path with different lifetime behavior: it resolves a transient handler on every call, and the cached path resolves it once per scope.
- Fix: emit `Dispatch_*` only for chained requests, and make it private there. Delete the benchmark row and the prototype sentence. Move the collision test to the chained form.
- Recurrence: none needed once the branch is gone.

### RR-emission-05

**Opportunity (deletion). The manifest is emitted twice, and the typed copy has no consumer.**

- Location: `manifest-emitter.cs:33-37`, `:129-222`; intent at `:5-13`
- Trigger: every host.
- Evidence:
  - `MediatorManifest.Json` has one org consumer, `timewarp-state` (`pipeline-behavior-registry.cs`). It takes the JSON because the generated type is internal to the host, which its Design region says.
  - The typed `Requests`, `Request(string)`, `RequestEntry`, and `Kind*` members are used only by this repository's tests and package smoke program.
  - The typed copy is a subset: it has no handler, notification, or membership data.
- Impact: about half of the manifest file is the typed copy (55,672 of 113,399 characters in the architecture host). Two serializers in one file must stay in step.
- Fix: delete the typed members and keep `Version` and `Json`. Point the smoke program and the two tests at the JSON.
- Note: the Design region says the typed entries are wanted, so this is a choice for the owner. If they stay, the region should name a consumer.
- Recurrence: none needed after deletion.

### RR-emission-06

**Opportunity (one definition). The resolve-and-reuse logic of a chain step is printed again for every step.**

- Location: `mediator-emitter.chain.cs:81-131`
- Trigger: any host with behaviors.
- Evidence: each step prints two methods, two volatile fields, and the same three-way comparison. In the architecture host, 91 chains take 6,734 of 10,297 lines and 560,151 of 852,055 characters. It has 182 steps, and only the type names differ between them.
- Impact: the hardest part of the emission, a lock-free swap that depends on service lifetime, is reviewed as string building. Whether its size costs build time or download size is a hypothesis. To settle it, compare the published size of one WebAssembly host before and after.
- Fix: emit one private generic type that holds a service, resolves it, and applies the reuse rule. Each step then becomes one call through it.
- Risk: the current design swaps a delegate so the reused path has no check (task 035-002). A shared type adds a check, so `dev benchmark run state-pipeline` and `architecture-send` must decide.
- Recurrence: the single definition is the prevention.

### RR-emission-07

**Opportunity (deletion). The emitters remove duplicate requests that cannot occur, and one does it with copied code.**

- Location: `mediator-emitter.cs:348-366`, `:412-424`
- Trigger: none at run time; this is extra code on every emission.
- Evidence: `candidate-graph.cs:290-322` makes one `EmissionRequest` per key of `handlersByRequest`, so request types are already unique. `TypeOrder.MostDerivedFirst` also removes duplicates (`type-order.cs:18-26`). `EmitObjectSend` repeats the body of `OrderedRequests` instead of calling it. If a duplicate did occur, `EmitMonomorphicSend` and `EmitDispatchMethods` would still print it twice.
- Impact: the code suggests an invariant is unsure when it is not. The order is also computed again for `Send<TResponse>`, `Send(object)`, and each publish path.
- Fix: order the requests once per dispatcher and pass the ordered list to the `Send` emitters. Delete both dictionaries.
- Recurrence: state the uniqueness rule in the `EmissionGraph` Design region, its owner.

### RR-emission-08

**Opportunity (deletion). `MessageGraphBuilder.Sanitize` has no caller, and the emitter comment points at it.**

- Location: `member-names.cs:93`; `source/timewarp-mediator-analyzers/message-graph-builder.constraints.cs:313`
- Evidence: a search of `source/`, `tests/`, `tools/`, and `samples/` finds the definition and this comment, and no call. The file is compiled into both the analyzer and the generator.
- Impact: a reader is told that two copies must agree when only `MemberNames.Sanitize` is used.
- Fix: delete the analyzer method and the comment.
- Recurrence: none proposed. The method is public, so the compiler does not report it as unused.

### RR-emission-09

**Opportunity (drift inside a Design region). The main emitter's Design region contradicts the emitted code and repeats four other regions.**

- Location: `mediator-emitter.cs:5-61`, chiefly `:9-10`
- Evidence:
  - Lines 9-10 say each `Send` arm returns the `Dispatch_*` `ValueTask`. An arm for a request without behaviors calls the handler through `LiveCache()` (`:316-335`). Lines 24-30 of the same region describe that cache path.
  - The chain, publish, cache, and registration rules are also written in the regions of `mediator-emitter.chain.cs`, `.publish.cs`, `.cache.cs`, and `.registration.cs`.
- Impact: Design regions are intent sources for reviews in this org, so a wrong line misleads the next reviewer. Five regions must change together.
- Fix: correct lines 9-10. Keep in this file only the rules that span files (the lifetime of the dispatcher, internal types, exception behavior of `Send`), and leave the rest to the file that emits it.
- Recurrence: none that a tool can check.

### RR-emission-10

**Opportunity (one contract). Whether `Publish` throws or returns a faulted task depends on how many notification types the host has.**

- Location: `mediator-emitter.publish.cs:40-49`, `:72-82`, `:105-160`, `:210-243`; intent at `mediator-emitter.cs:31-35`
- Trigger: a handler that throws before it returns a task.
- Evidence:

  | Host has | Result of the throw |
  |----------|---------------------|
  | one notification type with one handler | leaves `Publish` as a thrown exception |
  | one notification type with several handlers | faulted task, because the method is `async` |
  | several notification types | faulted task, caught in `PublishTyped` or `PublishCore` |

  `publish-resume-tests.cs` covers the last row. No test covers the first two.
- Impact: adding an unrelated notification type changes how an existing `Publish` call fails. A caller that awaits at once sees no difference, and the search found no org caller that does anything else.
- Fix: choose one rule. The smaller change is to catch the throw on the single-type path as well. The Design region records the current split, so the owner should confirm it.
- Recurrence: a test that runs one throwing handler in all three host shapes.

### RR-emission-11

**Opportunity (hypothesis). The benchmarks do not measure the shape of the org's largest host.**

- Location: `mediator-emitter.cs:250-285`; `mediator-emitter.chain.cs:44-58`; `tests/timewarp-mediator-benchmarks-comparison/dispatch-benchmarks.cs:60-71`
- Evidence, from the code:
  - `Send<TResponse>` tests request types one after another. In the architecture host the last of 91 requests is reached after 90 failed tests. The comparison host has five TimeWarp requests, split across its dispatchers.
  - The benchmark keeps one DI scope for the whole run, so it times a chain after its steps have switched to the reused instance. A step switches on its second call and is reused from the third. A web request that sends once in its own scope pays for the chain object, one delegate per step, and every resolve, and never reaches the reused path.
- Hypothesis: position in the switch and first-send cost matter more to the architecture host than the paths timed today. The request types checked there are sealed, so each failed test should be cheap, and the effect may be small.
- Fix: add two rows to the comparison host: a send of the last of about 100 requests, and one send in a new scope through a chain. Change the emission only if those rows justify it.
- Recurrence: the two rows.

### RR-emission-12

**Opportunity (deletion). One test exercises only the .NET base library.**

- Location: `tests/timewarp-mediator-generators-tests/unit-value-task-tests.cs`, `ValueTask_ErgonomicsMatchTheMigrationPage`
- Evidence: the test wraps, continues, and joins `ValueTask<string>` and `Task<string>` values. It uses no type from this repository.
- Impact: it cannot fail because of a change here. Its name says it guards a documentation page, and it does not read that page.
- Fix: delete it. The other three tests in the class use product types and stay.
- Recurrence: none proposed.

## Checked and not raised

- **Reinterpreting `ValueTask` with `Unsafe.As`** (`mediator-emitter.cs:270-274`): guarded by an exact `typeof` equality test. Other cases await and cast. `DispatchSoundnessTests` covers both.
- **Name collisions:** sanitized names that clash get a hash suffix, and the cache property and field names avoid each other. Covered by `type-switch-tests.cs`.
- **Chain races:** two concurrent first calls can each resolve, and a step switches only after it sees the same instance twice. Scoped, singleton, and transient registrations keep their meaning (`chain-lifetime-tests.cs`).
- **Disposed scope:** both the cache path and the chain path throw `ObjectDisposedException`, and both are tested.
- **Case order:** a base type never precedes its derived type. Generic variance is not modeled, which the Design region states. No failing request shape was found, because request types are not variant interfaces in any org host.
- **Rule I8 (every emitted type is internal):** holds for all five emitted files.
- **Rule I10 (scoped pipelines are disjoint):** holds in the emitters. `RequestsFor` and `NotificationsFor` select on the exact scope, and `scoped-pipeline-tests.cs` checks both directions.

## Files

- Examined, owned: all 38.
- Read in neighbours to follow an edge: `type-model.cs`, `mediator-model.cs`, `mediator-generator.cs`, `candidate-graph.cs`, and `candidate-graph.handlers.cs` in full. `candidate-graph.behaviors.cs` and `candidate-extractor.cs` in part. In the compilation tests: `shape-matrix-tests.cs`, `type-switch-tests.cs`, `host-dispatch-tests.cs`, `host-visibility-tests.cs`, and `host-compiler.cs` in full, and most of `chain-lifetime-tests.cs` and `publish-resume-tests.cs`.
- Skipped: none.

Status: complete
