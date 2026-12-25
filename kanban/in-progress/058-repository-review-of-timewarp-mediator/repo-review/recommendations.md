# Recommendations

- Session: claude-opus-5-6 / b9ebc058-9b38-401c-bb88-4b45424915b3
- Snapshot: 202c76e8. The only later change on `master` is the host's own `task.md`.
- Input: the 43 `Accept` and 20 `Revise` rows of `disposition.md`. Each of the 63 findings is in exactly one task.
- This is a proposal. No task was filed, and no build, test, or audit was run.

## Summary

- **28 candidate tasks.** Twelve have no dependency and can start at any time.
- **Start with T1 to T5.** They hold the four Violations that can happen in the org today, and one failure that an org caller can miss:
  - Some `master` commits get no CI run (T1).
  - A wrong-pipeline `Send` in a generated file gets no error (T2). No such send is live today.
  - `dev benchmark run` understates changes to fast rows (T3).
  - `dev build --clean` leaves the Release output in place (T4).
  - TimeWarp.State does not log a `Publish` that throws before it returns a task (T5).
- **T16, T17, and T20 fix input that no org repository has.** They can wait.
- **Eight questions need an answer from the owner.** They affect T5, T7, T11, T14, T21, T24, and T27, and are listed under "Questions for the owner".
- **RR-tooling-07 has no task.** It needs one CI run that a person starts. See "Not in the list".

## Candidate tasks (proposal only)

"Degraded" means the task uses a `Revise` finding whose last challenge ran on the same model as the one before it (`same model, fresh context`). The finding is named in the task's details.

| # | Task | Depends on | Finding | Degraded | Owner question |
|---|------|------------|---------|----------|----------------|
| T1 | Give every `master` commit a CI run, and drop Dependabot NuGet updates | none | RR-tooling-01, RR-tooling-03 | | |
| T2 | Report TWM004 in generated files, which includes `.razor` code | none | RR-analyzer-01 | | |
| T3 | Correct the benchmark numbers and delete the native benchmark build | none | RR-hosts-01, RR-hosts-02, RR-hosts-03, RR-hosts-07 | | |
| T4 | Make `dev build --clean` clean Release, and share the root lookup | none | RR-tooling-02, RR-tooling-09, RR-tooling-10 | yes | |
| T5 | Make `Publish` fail the same way in every host | none | RR-emission-10 | yes | yes |
| T6 | Report a typed `Send` that no dispatcher handles, and explain `NoHandlerException` | T2 | RR-contracts-01, RR-contracts-03, RR-x-02 | yes | |
| T7 | Report messages that are published or sent and silently lost | none | RR-analyzer-12, RR-contracts-02 | | yes |
| T8 | Delete the parts of the symbol walk that nothing reads | T7 | RR-analyzer-04, RR-analyzer-08, RR-discovery-06 | yes | |
| T9 | Delete unused membership values and copied test helpers | none | RR-analyzer-07, RR-discovery-12 | yes | |
| T10 | Correct the documentation and delete the analyzer's leftover package files | none | RR-contracts-08, RR-contracts-09, RR-contracts-10, RR-contracts-11, RR-analyzer-09, RR-analyzer-10 | | |
| T11 | Let one property turn the generator off, and write down the version rule | none | RR-discovery-04, RR-contracts-06 | | yes |
| T12 | Keep one record per package in the dev CLI | none | RR-tooling-06 | yes | |
| T13 | Publish the packages that CI tested | T1, T12 | RR-tooling-04 | | |
| T14 | Prove the packed analyzer works, and delete emitted code no host reads | T12 | RR-contracts-05, RR-contracts-04, RR-emission-05 | | yes |
| T15 | Publish every sample as a native binary, and simplify the sample checks | T3, T4 | RR-hosts-04, RR-hosts-05, RR-hosts-06 | yes | |
| T16 | Test behaviors and rejected input in the shape test, and fix three emission bugs | T9 | RR-x-01, RR-emission-01, RR-emission-02, RR-emission-03 | yes | |
| T17 | Match behaviors by their exact type arguments | T8, T16 | RR-discovery-01, RR-discovery-02 | yes | |
| T18 | Share the declared-handler helpers and fix the handler lookup | T8 | RR-analyzer-03, RR-analyzer-05, RR-analyzer-06 | yes | |
| T19 | Decide between one message graph and a test that compares two | T6, T8, T17, T18 | RR-discovery-05 | | |
| T20 | Check behaviors on requests that another generator emits | T17, T19 | RR-discovery-03 | | |
| T21 | Emit `Dispatch_*` only where it is used, and tidy the main emitter | T3 | RR-emission-04, RR-emission-07, RR-emission-09, RR-emission-12 | yes | yes |
| T22 | Add benchmark rows for many requests and for one send per scope | T3 | RR-emission-11 | | |
| T23 | Emit the chain step logic once | T16, T22 | RR-emission-06 | | |
| T24 | Simplify the generator's model | T17 | RR-discovery-07, RR-discovery-09, RR-discovery-10, RR-discovery-11, RR-contracts-07 | yes | yes |
| T25 | Measure what an edit above a handler costs | T24 | RR-discovery-08 | | |
| T26 | Delete build settings and files with no effect | none | RR-tooling-08 | yes | |
| T27 | Find out what the dev CLI's hidden trim and AOT warnings say | none | RR-tooling-11 | | yes |
| T28 | Read `TRACEPARENT` in Nuru, then delete the copy here | a Nuru release | RR-tooling-05 | | |

## Questions for the owner

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

The questions and suggestions come from `disposition.md`. The last column was added here. Neither the suggestions nor that column was challenged.

| Task | Question | Suggestion | If the answer is the other one |
|------|----------|------------|--------------------------------|
| T5 | Should `Publish` always return a faulted task? | Yes. The State caller expects it. | Write the difference into the Design region as a rule, and test all three host shapes. State then has to catch a direct throw. |
| T7 | Should a `Publish` through the wrong pipeline be silent? | No. Report it in a generator host. | Write "silent" into the analyzer's Design region. T7 then does RR-contracts-02 only. |
| T11 | May `TimeWarpMediatorGenerator=false` stop emission? | Yes. Org repositories already expect it. | T11 only writes the version rule, and the org's copied targets stay. |
| T11 | Must both packages have the same version? | Write the rule down first. Add a check only if a mismatch happens. | Write that versions may differ, and correct the two documents that say otherwise. |
| T14 | Delete the typed manifest members? | Yes. No host reads them. | Name a consumer in the Design region. The rest of T14 is unchanged. |
| T21 | Drop the interceptor prototype? | Yes. Nothing uses it. | Keep the methods, the benchmark row, and the Design sentence. The rest of T21 is unchanged. |
| T24 | Drop support for hosts that declare their own runtime types? | Yes. No host does. | T24 leaves out RR-discovery-11. |
| T27 | May the dev CLI hide trim and AOT warnings? | Remove IL2026 and IL3050 first and see what is reported. | Replace the comment with the real reason. |

## Task details

### T1: CI on every commit

- Give each push run its own concurrency group by adding `github.run_id` (`.github/workflows/workflow.yml:59-61`).
- Delete the `nuget` entry in `.github/dependabot.yml`. Keep `github-actions`. PR #151 may have to be closed by hand.
- **Done when:** two quick pushes to `master` both get a finished run.
- **Proposed for ganda, not part of this task:** an audit check that a push concurrency group contains the run id or the commit.

### T2: TWM004 in generated files

- Pass `Analyze | ReportDiagnostics` at `request-handler-analyzer.cs:51`.
- This also turns on TWM001 to TWM003, TWM012, and TWM013 in generated files. Check a library whose requests come from another generator for unwanted reports.
- **Done when:** a test reports TWM004 in a file that starts with `// <auto-generated/>`, and a real `.razor` file was checked. The review did not check a real one.

### T3: Benchmarks

- Raise `Iterations` to 5,000,000 and correct the Design region (`metric-benchmark.cs:14-30`).
- Add the check from RR-hosts-01: time the loop twice in one process, and fail when the results differ too much.
- Return the `ValueTask<object?>` from the `object-send` row, without `.AsTask()`.
- Delete `aot-benchmark-runner.cs`, its project settings, every `BENCHMARK_AOT` condition, and the sentence at `agent.md:71`.
- Correct the MediatR version, the martinothamar lifetime, and the sample list at `agent.md:77`.
- **Watch for:** numbers from before and after this change cannot be compared. The harness itself changes.

### T4: Dev CLI

- Add `.WithConfiguration("Release")` to the clean step (`build-command.cs:81-84`). Keep the flag.
- Add one `TryFindRoot` for the five commands. Add no shared helper for the quiet run or the timeout.
- Correct the three comments in RR-tooling-10. The one at `workflow.yml:79` should name the pull request classifier, which needs the full history.
- **Done when:** `dev build --clean` removes the Release output before it builds.
- **Challenge:** degraded for RR-tooling-02, RR-tooling-09, and RR-tooling-10. The final wording of RR-tooling-10 was not challenged. Neither was the classifier reason, which `disposition.md` added.

### T5: One failure shape for `Publish`

- Catch the throw on the single-handler path and return a faulted task (`mediator-emitter.publish.cs:40-48`, `:210-238`). Update the Design region at `:7-9`.
- This fixes the case in `timewarp-state` `store.cs:164-176`, which logs only the task's exception.
- **Done when:** one test runs a throwing handler in all three host shapes and gets a faulted task each time.
- **Challenge:** degraded for RR-emission-10.

### T6: Typed `Send` with no handler

- In a generator host, report a typed send when the generated dispatcher has no `Send` overload for that request. Stay silent when no dispatcher was generated, or when the request already has a TWM error.
- In a library, use `ResolveScope` when the request is not in the graph.
- Put the pipeline and the three likely causes in the `NoHandlerException` message, and correct its Design region.
- End the TWM004 description at "Use the matching sender." (`diagnostic-descriptors.cs:64`).
- **Done when:** compilation tests cover an unmarked request assembly, a scoped request sent from a library, and an undeclared request from another generator. A test covers the message from a scoped sender.
- **Watch for:** an editor may hold an older copy of the generated dispatcher. Check that no false error appears there.
- **Depends on T2** because the new report should also work in generated files.
- **Challenge:** degraded for RR-contracts-01.

### T7: Lost messages

- Report an argument to `Publish(object)` or `Send(object)` whose static type is a class or struct with no message interface. An argument typed `object`, or cast to it, stays allowed.
- If the owner agrees, also report a `Publish` in a generator host when the notification has handlers only in other pipelines.
- **Done when:** the rule for a wrong-pipeline `Publish` is written in the analyzer's Design region, and tests cover both reports.

### T8: Unread symbol walk

- Delete the members listed in RR-analyzer-04, `Sanitize`, and behavior closing from the analyzer. This includes the merged RR-emission-08.
- Keep the notification loop, request binding, the access test, TWM012, and `MembershipOptions.GeneratedNamespace`. T6 needs that last one.
- Delete `HostDeclaresPattern` and call `Check` directly. Keep `HostDeclaresGeneratedHandler`.
- Move `ResolveScope` and `GetScopeFromAttributes` to one small shared file. Then remove the four graph links from `timewarp-mediator-generators.csproj:37-40`.
- **Depends on T7** because a check on `Publish` needs the notification list.
- **Effect on T20:** this deletes the analyzer's constraint check. See T20.
- **Challenge:** degraded for all three findings.

### T9: Unused membership values and test helpers

- Delete the five members listed in RR-analyzer-07, and `MembershipOptions.HostAssemblyName`.
- Move the copied test helpers onto `HostCompilation`. Delete the unused `Load`, the test for the removed property, and its parameters in `HostCompiler`.
- `agent.md:114` is then correct as written.
- **Challenge:** degraded for RR-analyzer-07.

### T10: Documentation

- Delete the three finished migration sections. This also removes the wrong advice to Nuru at `migration.md:279-281`.
- Use `--prerelease` in every install command and write no version number.
- List diagnostic ids only in `documentation/diagnostics.md` and `SupportedDiagnostics`. Add the missing TWM013 row.
- Correct the statements in RR-contracts-11, and define "pipeline", "member assembly", and "host" in the glossary.
- Move the four shipped rows out of `AnalyzerReleases.Unshipped.md`.
- Delete the analyzer project's pack settings, readme, and unused workspace reference. Then run `dev pack`.
- **Done when:** a test checks that every descriptor id has a row in the `diagnostics.md` table. T6, T7, and T16 may add ids, and each then needs a row.
- **Optional, from RR-analyzer-09:** `dev release` fails when the Unshipped file still has rule rows.
- Includes the merged RR-discovery-13 and RR-analyzer-11.

### T11: Generator switch and version rule

- Make `TimeWarpMediatorGenerator=false` stop emission and the generator's diagnostics. Add the missing condition to the props file.
- Correct `documentation/migration.md:192`, which says `false` does not stop emission. `TimeWarpMediatorAssembly` keeps its meaning.
- Write the version rule in the Design region of `mediator-generator.cs`.
- **Done when:** a compilation test sets the property to `false` and gets no generated source and no TWM008.
- **After the next release, in other repositories:** about 16 build files in timewarp-ganda and timewarp-nuru can delete their copied target. One line of Nuru's Design region changes.

### T12: Package record

- Replace the package lists with one record per package, with an empty `lib/` list for Generators. Delete the `checkVersionConfig.packages` override.
- Keep the missing-package branch at `pack-command.cs:133-138`.
- **Done when:** `dev pack` fails if the Generators package has a `lib/` folder.
- **Challenge:** degraded for RR-tooling-06.

### T13: Release the tested packages

- In release mode, download the `Packages-*` artifact of the green push run, check the package set and the version, and push. Remove clean, build, and pack from release mode.
- Give the publishing key only to the push step. Update `documentation/overview.md:79-80`.
- **Depends on T1** because a cancelled run has no artifact to publish.
- **Depends on T12** because the package check reads the package record.

### T14: Package smoke and unused emitted code

- Add a second smoke build that sends a request through the wrong pipeline and must fail with TWM004. Correct the Design region in the smoke `program.cs`.
- Delete `GeneratedMediatorAttribute`, the line that emits it, its assertions, and its text in the documents. Record the two MSBuild properties that Nuru reads as the detection contract.
- If the owner agrees, delete the typed manifest members and point the smoke program and the two tests at the JSON.
- These are one task because all three edit the smoke program.

### T15: Samples

- Do these in order:
  1. Set `PublishAot` in each executable sample project, publish all three in `verify-samples`, and add one notification to a sample. Do not set the property on the command line, because it breaks the `netstandard2.0` sample generator.
  2. Make the two silent samples print what they got, then delete the expected-output list.
  3. Delete the settings listed in RR-hosts-06. Keep the unconditional `Optimize` in the comparison project.
- **Done when:** `dev build` and `dev verify-samples` pass.
- **Depends on T3 and T4** because they edit the benchmark project file and `verify-samples-command.cs` first.
- **Watch for:** CI gets two more native publishes. Their time was not measured.
- **Challenge:** degraded for RR-hosts-06. `disposition.md` added five more deletions after reading the SDK files. Those were not challenged.

### T16: Shape test and emission bugs

- Give a shape row an optional namespace and an optional list of expected TWM ids. `HostCompiler.CompileWithReferences` already takes a namespace.
- Add rows that register behaviors, then one row for each bug:
  - **RR-emission-01:** reject a behavior or handler that is not a class, with a new diagnostic. TWM010 does not fit. Then delete the value-type chain branch.
  - **RR-emission-02:** keep the nullable annotation on a response type, except inside `typeof`.
  - **RR-emission-03:** add `global::` at the eight places in `mediator-emitter.registration.cs`.
- No org repository has input that triggers these three bugs.
- **Depends on T9** because both change `HostCompiler`.
- **Challenge:** degraded for RR-emission-01 and RR-emission-03. Their final wording was not challenged.

### T17: Behavior matching

- Compare constraints with `SlotMatches`, and reject `int?` for a `struct` constraint. Keep a constraint such as `IRequest<TResponse>` working.
- Weave a behavior registered as a closed generic only into the request and response it names.
- **Done when:** shape rows cover a constraint that is met, one that is not, and a closed registration beside a second request.
- No org repository has such a constraint or registration.
- **Depends on T8** so that each fix is made once. If T17 goes first, the analyzer's copy needs both fixes too.
- **Depends on T16** for the new shape rows.
- **Challenge:** degraded for RR-discovery-02.

### T18: Declared handlers

- Look the handler up in the request's own assembly (`message-graph-builder.handlers.cs:87`). The generator has the same lookup in `candidate-extractor.declared-handlers.cs`.
- Move the four repeated comparisons to one shared file. The generator project has to link it.
- Optional: delete the getter reader and move the tests to the constructor parameter. Add no `const` field reader for handler names.
- **Done when:** a compilation test covers two references that define the same names.
- **Depends on T8** because both edit the same handler file.
- **Challenge:** degraded for RR-analyzer-06.

### T19: One graph or two

- Compare what is left of the symbol walk with the cost of running the generator's graph in the analyzer. Then do one of these:
  - Run the generator's graph in the analyzer, and delete the symbol walk.
  - Keep both, and add a test that runs both over the same sources and compares the results.
- T20 needs behavior constraint rules in the analyzer. That is an argument for the first option.
- If the choice is still contested then, it suits a `tw-consensus-debate` in that task.

### T20: Behaviors on emitted requests

- After all generators have run, check each registered behavior against the real request type. Report one that would apply there but was not woven, and one that was woven but does not apply.
- Correct the Design sentence at `candidate-extractor.request-patterns.cs:11-12`.
- **Done when:** there is one test per kind of constraint.
- No org repository has such a request.
- **Why it depends on T19:** this order was set here and was not challenged. The check needs the constraint rules that T8 deletes from the analyzer. T19 decides where those rules live, so T20 does not have to bring a second copy back.

### T21: Main emitter

- Call `OrderedRequests` from `EmitObjectSend`, and state the one-entry-per-request rule on `EmissionGraph`.
- Correct lines 9-10 of `mediator-emitter.cs`, and leave each emitter's own rules in its own file.
- Delete `ValueTask_ErgonomicsMatchTheMigrationPage`.
- If the owner agrees, emit `Dispatch_*` only for requests with behaviors and make it private. Delete the benchmark row and the Design sentence.
- **Depends on T3** because the native benchmark runner calls the row that this deletes.
- **Challenge:** degraded for RR-emission-04 and RR-emission-07.

### T22: Benchmark rows

- Add two rows: a send of the last of about 100 requests, and one send in a new scope through a chain.
- Change the emission only if the numbers justify it, and in a separate task.
- **Depends on T3** because the current harness understates fast rows.

### T23: Chain step

- Emit one private generic type that resolves a service and applies the reuse rule. Each step then calls it.
- **Decided by** `dev benchmark run state-pipeline`, `architecture-send`, and the one-send-per-scope row from T22. If they get slower, keep the current code and record why.
- **Depends on T16**, which deletes a branch in the same file.
- Waiting for T22 is a choice made here. The findings only require T3.

### T24: Generator model

- Use one entry type per request. Removing the unread parameter of `RequestModel` is the small first step.
- Give `EquatableArray` an indexer and a struct enumerator, and delete three helpers.
- Delete `Path`, rename `SpanStart`, and store the message model with its handlers. Add no new feature for a missing `Unit`.
- Correct the two attribute Design regions in RR-contracts-07. With `Path` gone, leave it out of the text.
- If the owner agrees, delete the syntax provider for hosts that declare their own runtime types.
- **Depends on T17** because both edit `candidate-graph.behaviors.cs`.
- **Challenge:** degraded for RR-discovery-07 and RR-contracts-07.

### T25: Cost of an edit

- Time the `Model` step in the architecture host (91 requests) for a one-line edit above a handler.
- Move locations out of the compared facts only if the time matters.
- **Done when:** the time is recorded, and an incrementality test states what an edit above a handler re-runs.

### T26: Build settings

- Delete the unread properties in `msbuild/repository.props`, `.agents/collaboration/readme.md`, and the unused `.gitignore` entries. Keep `RepositoryRoot` and the entries the audit requires.
- Delete `Deterministic`, the CS1701 and CS1702 entries in `NoWarn`, and the Source Link package.
- **Done when:** a pack from before and one from after carry the same repository commit and source mapping.
- **Challenge:** degraded for RR-tooling-08. The second bullet rests on SDK files that `disposition.md` read, and was not challenged.

### T27: Hidden dev CLI warnings

- Remove IL2026 and IL3050 from `NoWarn` in `tools/dev-cli/Directory.Build.props`, run `self-install`, and record what is reported.
- Fix what is real. For anything still hidden, give the reason in the comment. The current comment says the codes do not apply, and they do.
- Eight of the nine org repositories checked hide these two codes, so the result belongs in the fleet template too.

### T28: Trace context

- The first step belongs to timewarp-nuru: read `TRACEPARENT` and pass the parsed parent to `StartActivity`.
- After that release, delete `incoming-trace-context.cs`, its call in `dev.cs`, and the last paragraph of `telemetry.md`.
- The other org copies can go at the same time. The review counted nine in total.

## Tasks that edit the same files

These have no required order beyond the table above. Running two from one row at the same time will cause merge conflicts.

| Files | Tasks |
|-------|-------|
| `request-handler-analyzer.cs` | T2, T6, T7, T8 |
| `mediator-emitter*.cs` | T5, T14, T16, T21, T23 |
| `candidate-graph*.cs`, `candidate-extractor*.cs` | T8, T16, T17, T18, T24 |
| `mediator-generator.cs` | T10, T11, T24 |
| `repo-layout.cs`, `pack-command.cs`, `verify-samples-command.cs` | T4, T10, T12, T14, T15 |
| `workflow.yml`, `workflow-command.cs` | T1, T4, T13 |
| `dispatch-benchmarks.cs` | T3, T21, T22 |
| `agent.md` | T3, T10, T14 |

## Not in the list

- **RR-tooling-07 (escalated, reason `fact`).** Whether CI still needs `UseSharedCompilation` turned off is not known. To settle it, run `dev workflow` once in CI with the variable unset and a clean cache. If it is green, delete the variable and its comment. If it is red, rewrite the comment with the current cause.
- **Merged findings.** RR-emission-08 is covered by T8, RR-discovery-13 and RR-analyzer-11 by T10, and RR-analyzer-02 by T6.
- **Checks for rules that hold today.** `architecture.md` proposes a check for rule I1, that the contracts library must not take the analyzer as a compile reference. No finding supports it, so it is not a task.

Status: complete
