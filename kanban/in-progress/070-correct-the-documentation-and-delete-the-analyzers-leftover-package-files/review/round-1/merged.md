# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b1fb458434431a0b3040dc04e1f43586d41fb3d3..645ac3c2c33f2a5f1a9ec1e55c10dc5021efed46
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
| nit | 3 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: readme.md:119

Opportunity (documentation drift made by this change). The branch deletes the TimeWarp.State, TimeWarp.Architecture and TimeWarp.Nuru sections from documentation/migration.md, but three current pages still say they are there: readme.md:119-121 ("the three consumer sections ... are in migration.md"), skills/tw-mediator/SKILL.md:223-225 ("has the package table and the TimeWarp.State, TimeWarp.Architecture, and TimeWarp.Nuru sections"), and documentation/release-notes/15.0.0.md:8-9 ("Migration steps for TimeWarp.State, TimeWarp.Architecture, and TimeWarp.Nuru are in migration.md"). Trigger (produced): a reader or agent follows any of the three pointers. Impact: they look for content that no longer exists, and the task's goal was to remove wrong statements. Fix: drop the consumer-section wording from all three and describe what migration.md still holds (package ids, ValueTask signatures, Unit.ValueTask, removed types). Recurrence: none needed beyond searching for references when a section is deleted.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: agent.md:86

Opportunity (documentation drift made by this change). agent.md:86 says "`TimeWarp.Nuru` 4.0.0-beta.28 ships `lib/net11.0` only", but this branch moves the pin in Directory.Packages.props:26 to 4.0.0-beta.31. Trigger (produced): any reader of agent.md after this merge. Impact: the page names a version the repo does not use, which is the stale-version problem this task exists to remove. Fix: delete the version number and say `TimeWarp.Nuru` ships `lib/net11.0` only. Recurrence: with no number written there, the next pin bump cannot make it stale.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:71

Opportunity. The comment "The generator already reports graph errors in its own host." now sits above the `DispatchCoverage? coverage = ...` line, which it does not explain. On origin/master the equivalent comment sat directly above RegisterCompilationEndAction, followed by the line "TWM012 still belongs to this analyzer there". The conflict resolution separated the two. Impact: the comment reads as the reason for creating DispatchCoverage, and the "still belongs ... there" line below lost its antecedent. Fix: move the comment back below the coverage declaration, directly above the TWM012 comment line.

### M4 — Severity: nit — Status: open

- Axis: general
- Location: skills/tw-mediator/SKILL.md:41

Opportunity. The change replaced the Directory.Packages.props sample, which also pinned Microsoft.Extensions.DependencyInjection, with two `dotnet add package` commands for the mediator packages only. The host .csproj sample just below still has a versionless `<PackageReference Include="Microsoft.Extensions.DependencyInjection" />`. Trigger (produced): an agent follows the skill in a new repo with central package management. It runs the two commands, copies the project file, and has no PackageVersion for the DI package. Impact: restore should fail with NU1010, and the skill no longer says how to supply that version (read from the text, not run). Fix: add `dotnet add package Microsoft.Extensions.DependencyInjection` to the command block. That still writes no version number.

## Reviewer summary

I reviewed task 070 at 645ac3c2 against origin/master, the task spec, and the accepted findings from the task 058 repository review. The required checklist items are in the diff:
- The three migration sections are gone, and every current install command uses `--prerelease`.
- The TWM013 row is added, and the duplicate diagnostic id lists are removed.
- The RR-contracts-11 statements now match the code, and the glossary defines the three terms.
- The four shipped rule rows moved to the Shipped file, and the analyzer's pack leftovers are deleted.
- The new xUnit test reads every shared descriptor, including the generator-only ones, so it meets the "Done when" condition.

Four findings are open, and none is a runtime defect:
- **M1 (suggestion):** three current pages still send readers to the migration sections this branch deleted.
- **M2 (nit):** `agent.md` still names Nuru beta.28, but this branch pins beta.31.
- **M3 (nit):** the merge left a code comment above the wrong statement.
- **M4 (nit):** the skill's install steps no longer supply a version for the dependency injection package its project file references.

I ran no gates and no targeted command; I relied on reading the diff and the recorded results. Those record passing results for build, pack, 55 analyzer tests, six dispatch tests, and the 46-check audit. `dev pack` is recorded only before the origin/master merge, so CI has to confirm it on the merged tree. The optional `dev release` guard is deferred with a reason. The implementer's restatement matches the task, so there is no misread to record.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
