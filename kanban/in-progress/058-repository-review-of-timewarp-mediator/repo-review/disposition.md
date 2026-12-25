# Disposition

- Session: claude-opus-5-6 / 89488c13-e8ba-42ee-933a-28036658e8b9. This session wrote every row in this file.
- This session did not raise any finding and did not write a challenge file. It runs on the same model as the raisers (claude-opus-5-6) and on a different model from the challengers (grok-4.7).
- Snapshot: 202c76e8. The only later change on `master` is the host's own `task.md`.
- Result: 64 open findings decided. 43 `Accept`, 20 `Revise`, 1 `Escalate`, 0 `Reject`.
- The four merged rows stay merged: RR-emission-08, RR-discovery-13, RR-analyzer-02, RR-analyzer-11.
- No build, test, or audit was run.

**Challenge files**

- **Round 1:** `challenge/round-1/grok-01a2a2ed-fa63-7e80-87b0-304cd6364132.md`. Independence: `different model`.
- **Round 2:** `challenge/round-2/grok-01a2a2ff-3991-7d61-b5c1-1e9b8c930d35.md`. Independence: `same model, fresh context` (degraded).

**What each verdict means here**

- **`Accept`:** round 1 upheld the finding. The claim is the text in the file named in the Evidence column of `findings.md`.
- **`Revise`:** round 1 corrected the finding. The text below is the finding that recommendations use. A candidate task built on it must say that its last challenge was degraded.
- An accepted finding is not an instruction to change code. Some fixes include a choice that belongs to the owner. Those are listed under "Choices for the owner".

**What this session read**

It read the code behind the Violations, the owner choices, and the SDK defaults. For the other rows it relies on the evidence file and the challenge. It also opened four things the challengers had left unread:

| Read | Result | Used in |
|------|--------|---------|
| .NET SDK 11.0.101 targets | The settings called SDK defaults are defaults | RR-tooling-08, RR-hosts-06 |
| ILLink and ILCompiler 11.0.1 targets | Both take their warnings-as-errors default from `TreatWarningsAsErrors` | RR-hosts-06 |
| Published `TimeWarp.Mediator.Generators` packages in the local NuGet cache | None holds an analyzer DLL | RR-tooling-07 |
| `TimeWarp.Nuru.DevCli` 4.0.0-beta.28, pull request classifier | It needs `fetch-depth: 0` | RR-tooling-10 |

## Escalate

### RR-tooling-07

**Escalate, reason `fact`.** Title: the reason for disabling the CI compiler server is obsolete (hypothesis).

- **Raiser** (`boundaries/tooling/opus-30bf4cef-c132-497c-b607-e5e9b26bea64.md`): "Since then the generator compiles the shared sources into itself and has no analyzer DLL to load". "Hypothesis: CI passes without it, and builds faster."
- **Challenger** (round 1, Uncertain): "That does not show what the nupkg Nuru restores still contains. What settles it: open that package, or run one CI build with `UseSharedCompilation` unset. Do not delete the variable on the in-repo csproj alone."
- **Checked here:**
  - Nuru 4.0.0-beta.28 depends on `TimeWarp.Mediator.Generators` 15.0.0-beta.13.
  - That package holds one DLL, `TimeWarp.Mediator.Generators.dll`. The five other 15.0 versions in the cache are the same.
  - The comment at `.github/workflows/workflow.yml:51-57` says the package bundles an older analyzer DLL. That is no longer true.
- **Still open:** whether CI passes with a shared compiler server. The published generator and the one built here have the same assembly name, so a similar clash is possible. Their assembly versions were not compared.
- **What settles it:** one CI run of `dev workflow` with the variable unset and a clean cache. The review may not run builds, so a person has to start it. If it is green, delete the variable and its comment. If it is red, rewrite the comment with the current cause.

## Revise

Each entry is the corrected finding.

### RR-emission-01

**Revise. Violation, constructed: a behavior or handler that is not a class is accepted, and its registration cannot compile.** Round 2 (Revise), recorded as written there. The final wording was not challenged again.

- **Cause:** `AddScoped<T>` is emitted for every handler and behavior (`mediator-emitter.registration.cs:188`, `:199`), and that method requires a class. Three inputs are not checked for it: a behavior (`candidate-extractor.cs:161`), a declared handler (`candidate-graph.cs:164-178`), and a pattern handler (`candidate-graph.request-patterns.cs:62`).
- **Fix:** reject all three with a diagnostic that says the type must be a class. TWM010 does not fit, because its message is about a missing interface. Then delete the value-type chain branch (`mediator-emitter.chain.cs:38-41`, `:94-104`), and only then.

### RR-emission-03

**Revise. Violation, constructed: eight registration sites name dispatcher types without `global::`.** Round 2 (Revise), recorded as written there. The final wording was not challenged again.

- **Location:** `mediator-emitter.registration.cs:119-122`, `:156-164`. The chain and `HandlerCache` lines in the same file already use `global::` (`:211`, `:217`).
- **Trigger:** the generated namespace is `Acme.Generated`, and `Acme` also contains a type or namespace named `Acme`. The result is CS0117 or CS0234. If the inner `Acme` contains `Generated.Mediator`, the wrong type is bound instead.
- **Fix:** add `global::` at those eight places. The repeated `GetRequiredService` text is a separate cleanup.

### RR-emission-04

**Revise. Opportunity: `Send` never calls the static `Dispatch_*` of a request without behaviors, but the Design region still asks for it.** Round 2 (Uphold).

- **Evidence:** `Send` uses the handler cache for these requests (`mediator-emitter.cs:316-335`). The Design region names the public method as the target for interceptors (`:8`). No interceptor exists. The only caller is a benchmark row (`dispatch-benchmarks.cs:137-140`).
- **Fix:** emit `Dispatch_*` only for requests with behaviors, and make it private. Delete the benchmark row and the Design sentence. This drops the prototype, so the owner decides.

### RR-emission-07

**Revise. Opportunity: `EmitObjectSend` repeats the ordering code of `OrderedRequests`.** Round 2 (Uphold).

- **Evidence:** both build the same dictionary and then call `TypeOrder.MostDerivedFirst` (`mediator-emitter.cs:348-366`, `:414-424`). Request types are already unique (`candidate-graph.cs:291-298`).
- **Fix:** call `OrderedRequests` from `EmitObjectSend` and keep that one helper. State the uniqueness rule in the `EmissionGraph` Design region.

### RR-emission-10

**Revise. Opportunity: whether `Publish` throws or returns a faulted task depends on the host's notification and handler counts, and one org caller is affected.** Round 2 (Uphold).

- **Evidence:** with one notification type and one handler, a throw leaves `Publish` directly (`mediator-emitter.publish.cs:40-48`, `:210-238`). In the other shapes it becomes a faulted task (`:142-149`, `:211-214`).
- **Org caller:** `timewarp-state` `store.cs:164-176` logs only the task's exception, so it misses a direct throw. The raiser's statement that no org caller sees a difference is withdrawn.
- **Fix:** use one failure shape. The smaller change is to catch the throw on the single-handler path. Update the Design region (`:7-9`) to match.

### RR-discovery-02

**Revise. Violation, constructed: a behavior registered as a closed generic is treated as its open form.** Round 2 (Uphold).

- **Evidence:** `ReadBehavior` keeps only `OriginalDefinition` (`candidate-extractor.cs:161`), so the type arguments are lost. The behavior is then woven into every request in the same pipeline that meets its constraints. A non-generic behavior is not affected. The TWM010 text allows a closed type (`diagnostic-descriptors.cs:94`).
- **Fix:** weave a closed registration only into the request and response it names. The analyzer has the same rule (`message-graph-builder.constraints.cs:91-111`). RR-analyzer-04 deletes that copy; until then, both need the fix.

### RR-discovery-06

**Revise. Opportunity: the generator compiles the whole symbol walk to use two small methods.** Round 2 (Uphold).

- **Evidence:** the generator uses `ResolveScope` (`candidate-extractor.cs:209`, `:282`). The linked `request-pattern.type-names.cs` uses `ResolveScope` and `GetScopeFromAttributes` (`:98`, `:109`, `:115`). Nothing in the generator calls `Build`.
- **Fix:** move both methods to one small shared file, then remove the four graph links from `timewarp-mediator-generators.csproj:37-40`. Moving `ResolveScope` alone is not enough.

### RR-discovery-07

**Revise. Opportunity: the facts about one request are spread over parallel collections.** Round 2 (Uphold).

- **Evidence:** handlers, responses, void requests, and scopes each have their own collection (`candidate-graph.cs:76-79`). `RequestModel` has a parameter it never reads (`candidate-graph.handlers.cs:13-23`). Its throw is not a live crash, because every path stores the request first.
- **Fix:** one entry type per request. This is a cleanup, not a bug fix. Removing the unread parameter is the small first step.

### RR-analyzer-04

**Revise. Opportunity: the analyzer's symbol walk computes results that nothing reads.** Includes RR-emission-08. Round 2 (Uphold).

- **Nothing reads:** `GeneratorDiagnostics`, `Notifications`, `DeclaredHandlers`, and the `HandlerType`, `ResponseType`, `IsUnitResponse`, and `ClosedBehaviors` members of `RequestBinding`. `MessageGraphBuilder.Sanitize` has no caller.
- **Fix:** delete those members, `Sanitize`, and behavior closing from the analyzer walk.
- **Keep:** the notification loop, because it reports TWM003 (`message-graph-builder.cs:319-364`). Also keep request binding, the access test, TWM012, and `MembershipOptions.GeneratedNamespace`.
- **Size:** less than the "about 400 lines" the raiser gave. It was not counted again.
- **Order:** settle RR-analyzer-12 before deleting the notification list.

### RR-analyzer-06

**Revise. Opportunity: reading a handler name from getter source is used only by this repository's tests.** Round 2 (Uphold).

- **Evidence:** the reader works only inside one compilation, and the Design regions say so (`handler-type-name.cs:6-10`, `generated-handler-attribute.cs:12-17`). That limit is the stated contract, not a defect. The one org attribute passes the constructor parameter.
- **Fix (optional):** delete the getter reader and change the tests to use the constructor parameter. Do not add a `const` field reader. The property is abstract, so a field cannot replace it.

### RR-analyzer-07

**Revise. Opportunity: five membership members have no reader.** Round 2 (Uphold).

- **Delete:** `Membership.ForGenerator`, `Membership.CompilationAssembly`, `Membership.GeneratedNamespace`, `DeclaredHandlerNameProblem.Missing`, and `DeclaredHandlerNameProblem.NotAHandler`.
- **Keep:** `MembershipOptions.GeneratedNamespace`. `candidate-graph.cs:400` reads it.
- **Delete with RR-discovery-12:** `MembershipOptions.HostAssemblyName`. It decides nothing.
- **Optional:** `AssemblySymbolComparer` is used, but `SymbolEqualityComparer.Default` can replace it.

### RR-analyzer-08

**Revise. Opportunity: the first walk for request patterns is redundant.** Round 2 (Uphold).

- **Evidence:** `HostDeclaresPattern` walks the host's types, then `Check` walks them again and already returns nothing when there is no pattern (`request-pattern-analysis.cs:19-59`).
- **Fix:** delete `HostDeclaresPattern` and call `Check` directly. Keep `HostDeclaresGeneratedHandler`, because it avoids building the graph. Sharing one membership result is optional, and its benefit is a hypothesis.

### RR-contracts-01

**Revise. Violation, constructed: a typed `Send` can compile and still throw `NoHandlerException`.** Includes RR-analyzer-02. Round 2 (Uphold).

- **Cause:** `GetConcreteMismatch` returns null when the pipeline matches and also when the request is unknown (`request-handler-analyzer.cs:169-182`). The exception's Design region says a typed request never reaches it (`no-handler-exception.cs:6-7`).
- **Triggers:**
  - The request's assembly has no `[assembly: MediatorAssembly]`. A scoped request sent from a library is a case of this.
  - Another generator emits the request, and nothing declares it.
- **Withdrawn trigger:** a member assembly whose handler is missing. That already fails the build with TWM001.
- **Fix:** in a generator host, report a typed send when the generated dispatcher has no `Send` overload for that request. Stay silent when no dispatcher was generated or the request already has a TWM error. In a library, use `ResolveScope` when the request is not in the graph. Then correct the Design region.

### RR-contracts-07

**Revise. Opportunity (drift in Design regions): two attribute regions describe the behavior wrongly.** Round 2 (Uphold).

- **Behavior order:** `Order` is the main sort key. Equal values follow the assembly name, then the position in `GetAttributes` (`candidate-graph.behaviors.cs:345-370`). The comparer also compares `Path`, which is always empty. The region at `mediator-behavior-attribute.cs:6-7` calls `Order` a tie-breaker.
- **Host opt-in:** the generator always includes its own host (`candidate-graph.cs:61-64`). Only the analyzer reads `TimeWarpMediatorAssembly` (`membership.cs:81`, `:111`). The region at `mediator-assembly-attribute.cs:6-8` says the host opts in through it.
- **Fix:** correct both regions. If RR-discovery-10 deletes `Path` first, leave it out of the text.

### RR-tooling-02

**Revise. Violation: `dev build --clean` cleans Debug and then builds Release.** Round 2 (Uphold).

- **Evidence:** the clean step sets no configuration (`build-command.cs:81-84`), and the build step sets Release (`:93-96`).
- **Fix:** add `.WithConfiguration("Release")` to the clean step and keep the flag.
- **Dissent:** the raiser wanted the flag deleted, because `dev clean` "already deletes the `bin` and `obj` directories". Both challenge rounds kept it, because `agent.md:20` documents it. Past task kitchens also ran it.

### RR-tooling-06

**Revise. Opportunity: package facts are repeated in several lists, and the Generators package is not checked for a `lib/` folder.** Round 2 (Uphold).

- **Evidence:** `PackableProjects`, `PackageLayout`, `LibPackageIds`, and `checkVersionConfig.packages` each name the packages (`repo-layout.cs:26-54`, `dev.jsonc:4`). The `lib/` check covers only `TimeWarp.Mediator`.
- **Fix:** one record per package, with an empty `lib/` list for Generators. Delete the config override; `check-version` then finds the packages through MSBuild.
- **Keep:** the missing-package branch at `pack-command.cs:133-138`. It can run for a file name without a version.

### RR-tooling-08

**Revise. Opportunity: some build settings and files have no effect.** Round 2 (Uphold).

- **Delete:** the nine unread properties in `msbuild/repository.props` (all except `RepositoryRoot`), `.agents/collaboration/readme.md`, and the unused `.gitignore` entries. Keep the entries `ganda repo audit` requires.
- **Conditional items:** round 2 kept three settings "until the SDK defaults are confirmed". This session read SDK 11.0.101 and confirmed all three, so they can be deleted too:
  - `Deterministic` defaults to `true` (`Microsoft.NET.Sdk.props:44`).
  - CS1701 and CS1702 are added to `NoWarn` for every C# compile (`Roslyn/Microsoft.CSharp.Core.targets:74`).
  - Source Link for GitHub is imported by the SDK (`Microsoft.NET.Sdk.SourceLink.props:25`, `.targets:29`).
- **Check:** before deleting the Source Link package, compare one pack before and after, as the raiser asked.

### RR-tooling-09

**Revise. Opportunity: five dev commands repeat the repository root lookup.** Round 2 (Uphold).

- **Location:** `build-command.cs:57-69`, `test-command.cs:56-68`, `pack-command.cs:73-84`, `workflow-command.cs:92-103`, `verify-samples-command.cs:40-46`.
- **Fix:** one `TryFindRoot`. Do not add shared helpers for the quiet run (two commands) or the timeout (one command).

### RR-tooling-10

**Revise. Opportunity (documentation drift): three tooling comments are out of date.** Round 2 (Revise), recorded as written there. The final wording was not challenged again.

- **`workflow-command.cs:19`:** names DevCli 4.0.0-beta.19, and the pin is 4.0.0-beta.28. Correct the number or stop naming it.
- **`dev.cs:7-11`:** the local command list leaves out `verify-samples`. Add it.
- **`workflow.yml:79`:** says full history is for version metadata. The version comes from `source/Directory.Build.props`. Drop that clause.
- **Leave:** the sentence in `pack-command.cs:17-18`. Point to `dev --help` only where a file lists commands.
- **Added here, not challenged:** the raiser said the pull request classifier is the reason for full history, and neither round answered that. The pinned DevCli source confirms it (`pull-request-build-classifier.cs:50`). The corrected comment should name the classifier, so that nobody makes the checkout shallow.

### RR-hosts-06

**Revise. Opportunity: some sample and benchmark project settings have no effect.** Round 2 (Uphold).

- **Delete:** `Nullable` `disable` in `samples/Directory.Build.props:8`, and each `Nullable` `enable` that repeats the repository default.
- **Conditional items:** the challenges kept the next settings until the SDK targets were read. This session read them, and these can be deleted too:
  - `WarningsAsErrors` of IL2026 and IL3050 in the AOT sample. The trimmer and the native compiler both take their default from `TreatWarningsAsErrors`, which the sample sets.
  - `EnableTrimAnalyzer` and `EnableAotAnalyzer` in the AOT sample. `PublishAot` turns both on (`Microsoft.NET.Sdk.Analyzers.targets`).
  - `LangVersion` `latest` in the `net11.0` projects. The SDK picks 15.0, the newest it has (`Roslyn/Microsoft.CSharp.Core.targets:22-32`). The `netstandard2.0` sample generator still needs its line.
  - `ImplicitUsings` `disable`. The SDK adds usings only for `true` or `enable`.
  - `IsAotCompatible` and `IsTrimmable` in the AOT sample. With `PublishAot` set, the analyzers do not depend on them. The trimmable marker they add matters for a library, and this is a program.
- **Keep:** the unconditional `Optimize` in the comparison project. It changes Debug builds.
- **Check:** run `dev build` and `dev verify-samples` after the deletion. RR-hosts-04 changes the same projects, so do it first.

## Accept

Round 1 upheld every row in this section, on a different model. The claim is the Evidence text in `findings.md`.

### Violations

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-emission-02 | Accept | Constructed. The response type is printed without its nullable annotation (`type-model.cs:187`) into a file with `#nullable enable`. Keep the annotation in signatures and leave it out of `typeof`. |
| RR-discovery-01 | Accept | Constructed. A constraint passes when only the generic definitions match (`candidate-graph.behaviors.cs:219-242`). Use `SlotMatches`, and also reject `int?` for a `struct` constraint. Dropping the definition test alone would reject a legitimate `IRequest<TResponse>` constraint. |
| RR-discovery-03 | Accept | Constructed. A type that is not emitted yet is assumed to be a class with no bases and no public constructor (`type-model.cs:69-109`). Only the analyzer can see the real type, so the check belongs there. The reverse case, a `class` constraint on an emitted struct, needs the same check. |
| RR-analyzer-01 | Accept | Trigger exists today. `GeneratedCodeAnalysisFlags.None` is at `request-handler-analyzer.cs:51`. The synthesis scratch test confirmed it for a marked file, not for a real `.razor` file. The fix also turns on the analyzer's other diagnostics in generated files, so check a library that uses another generator. |
| RR-analyzer-03 | Accept | Constructed. `GetTypeByMetadataName` on the whole compilation returns null when two references share a name (`message-graph-builder.handlers.cs:87`). Ask the request's own assembly instead. |
| RR-tooling-01 | Accept | Trigger exists today. The push concurrency group has no run id (`workflow.yml:59-61`), so GitHub cancels a waiting run when a newer push arrives. The rule that every `master` commit gets a run is at `:15-17`. The count of 21 in 200 comes from the raiser and was not repeated. |
| RR-hosts-01 | Accept | Trigger exists today. The timed loop is in `Run`, which is called once (`metric-benchmark.cs:53-57`). The warm-up optimizes only the dispatch code (`:81-88`). The raiser's timings were not repeated. |

### Generator and analyzer

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-emission-05 | Accept | The typed manifest members have no reader outside this repository's tests and smoke program. The Design region asks for them (`manifest-emitter.cs:5-13`), so the owner decides. |
| RR-emission-06 | Accept | Each reference-type step prints the same logic with different type names (`mediator-emitter.chain.cs:81-131`). A shared type may slow the reused path, so benchmarks decide. Fix RR-hosts-01 first. |
| RR-emission-09 | Accept | Lines 9-10 of `mediator-emitter.cs` say each arm returns the `Dispatch_*` task. Lines 24-30 of the same region and the code at `:316-335` say otherwise. |
| RR-emission-11 | Accept | Accepted as a measurement. The cost is a hypothesis. Add the two benchmark rows, and change the emission only if they justify it. |
| RR-emission-12 | Accept | The test uses only .NET library types, so no change here can make it fail. |
| RR-discovery-04 | Accept | The generator never uses the value of `TimeWarpMediatorGenerator` to decide on emission, and the props file sets it to `true` without a condition. About 16 org build files work around this. |
| RR-discovery-05 | Accept | The rules exist twice and no test compares them. The drift claim stays withdrawn (`synthesis.md`). Do RR-analyzer-04 and RR-discovery-06 first, then choose between one graph and a comparison test. No debate is routed, because the size of the remaining copy decides the choice and is not known yet. |
| RR-discovery-08 | Accept | Accepted as a measurement. Locations are part of `TypeModel` equality (`type-model.cs:46`). Whether that costs enough to matter is a hypothesis, so time it before changing the cache key. |
| RR-discovery-09 | Accept | An indexer and a struct enumerator remove three helpers. The time saved is a hypothesis. |
| RR-discovery-10 | Accept | `Path` is always empty, `SpanStart` holds an index, and two fallbacks would hide an error. Round 1 adds a limit: add no new feature for the missing `Unit` case. |
| RR-discovery-11 | Accept | No org host declares these runtime types, and the one test still ends in TWM008. The owner accepts that such a host would get a wrong message. |
| RR-discovery-12 | Accept | The helpers are copied in up to seven test files. One `Load` has no caller, and one test covers a removed property. |
| RR-analyzer-05 | Accept | Four questions each have several copies of the code. Share the comparisons first. Keep the getter reader and the `const` field reader separate, as round 1 says. |
| RR-analyzer-09 | Accept | TWM013 and three removed rules are still in `AnalyzerReleases.Unshipped.md`, although they have shipped. |
| RR-analyzer-10 | Accept | The project sets `IsPackable` to `false` and keeps pack settings and a readme. Run `dev pack` after deleting them. |
| RR-analyzer-12 | Accept | The evidence gap is real. This session also searched the task kitchens by text and found no rule. The answer belongs to the owner. |

### Contracts and documentation

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-contracts-02 | Accept | A class without a message interface binds to `Publish(object)`, which does nothing when no type matches. An analyzer error on such an argument closes the gap and keeps both overloads. |
| RR-contracts-03 | Accept | The message names only the request type (`no-handler-exception.cs:22-29`). |
| RR-contracts-04 | Accept | The Design region says Nuru reads the attribute. Nuru reads two MSBuild properties instead. Only this repository's tests and smoke program use the attribute. |
| RR-contracts-05 | Accept | No gate proves that the packed analyzer reports anything. A second smoke build that must fail with TWM004 is the missing proof. |
| RR-contracts-06 | Accept | The evidence gap is real. This session also searched the task kitchens by text and found no rule about matching versions. |
| RR-contracts-08 | Accept | The three repositories have migrated, and parts of the sections are wrong. |
| RR-contracts-09 | Accept | `<Version>` is 15.0.0-beta.14, and nine lines in five files still name beta.12. Use `--prerelease` and write no number. |
| RR-contracts-10 | Accept | Most lists of diagnostic ids are incomplete. Keep one list in `documentation/diagnostics.md` and one in `SupportedDiagnostics`. |
| RR-contracts-11 | Accept | Small corrections, plus three glossary terms. RR-discovery-12 makes the `agent.md:114` row correct as written. |

### Tooling and hosts

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-tooling-03 | Accept | Dependabot ignores the Roslyn cap that `.editorconfig:104-107` sets for the audit. Delete the `nuget` entry and keep `github-actions`. |
| RR-tooling-04 | Accept | The release job rebuilds without tests and has the publishing key in its environment for every step of the pipeline (`workflow.yml:219-223`). |
| RR-tooling-05 | Accept | The file writes a private .NET field. The fix belongs in Nuru, after which this copy can be deleted. The count of nine copies comes from the raiser. |
| RR-tooling-11 | Accept | The evidence gap is real. The comment says the codes do not apply to CLI tools, and the same file sets `PublishAot` (`tools/dev-cli/Directory.Build.props:11-15`). |
| RR-hosts-02 | Accept | This is the only TimeWarp row that calls `.AsTask()` (`dispatch-benchmarks.cs:111-114`). The byte counts come from the raiser. |
| RR-hosts-03 | Accept | No command or CI job builds the native benchmark. |
| RR-hosts-04 | Accept | CI publishes one of three executable samples as native, and it is the simplest one. |
| RR-hosts-05 | Accept | The samples already return 1 when a result is wrong. Make the two silent samples print what they got before the list is deleted. |
| RR-hosts-07 | Accept | The comments name MediatR 14.2.0 and a Transient lifetime. The pin is 15.0.0, and the lifetime is Singleton. |

### Cross-boundary

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-x-01 | Accept | No row of the shape test can register a behavior, set the namespace, or expect a diagnostic (`shape-matrix-tests.cs:324-338`). Four accepted or revised Violations need such rows. |
| RR-x-02 | Accept | The TWM004 description offers `Send(object)`, which throws for the same call (`diagnostic-descriptors.cs:64`). |

## Choices for the owner

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

These findings are decided, but the fix needs an answer from the owner. Each candidate task should state the choice. The suggestions are this session's own and were not challenged.

| ID | Question | Suggestion |
|----|----------|------------|
| RR-analyzer-12 | Should a `Publish` through the wrong pipeline be silent? | Report it in a generator host, together with RR-contracts-02. Both are lost events that nothing reports. |
| RR-contracts-06 | Must both packages have the same version? | Write the rule down first. Add a check only if a mismatch happens. |
| RR-discovery-04 | May `TimeWarpMediatorGenerator=false` stop emission? | Yes. Org repositories already expect it. |
| RR-emission-04 | Drop the interceptor prototype? | Yes. Nothing uses it. |
| RR-emission-05 | Delete the typed manifest members? | Yes. No host reads them. |
| RR-emission-10 | Should `Publish` always return a faulted task? | Yes. The State caller expects it. |
| RR-discovery-11 | Drop support for hosts that declare their own runtime types? | Yes. No host does. |
| RR-tooling-11 | May the dev CLI hide trim and AOT warnings? | Remove IL2026 and IL3050 first and see what is reported. |

## Order for recommendations

The order and overlap tables in `synthesis.md` still apply, with these changes:

- RR-analyzer-12 comes before the part of RR-analyzer-04 that deletes the notification list.
- RR-analyzer-04 no longer has to come before RR-discovery-01 and RR-discovery-02, but doing it first means one fix instead of two.
- RR-emission-01 needs a new diagnostic id, so its row in RR-x-01 cannot expect TWM010.
- RR-hosts-04 comes before RR-hosts-06.
- RR-tooling-07 is escalated and gets no task.

Status: complete
