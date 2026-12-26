# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b1fb458434431a0b3040dc04e1f43586d41fb3d3..645ac3c2c33f2a5f1a9ec1e55c10dc5021efed46
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: readme.md:119

Opportunity (documentation drift made by this change). The branch deletes the TimeWarp.State, TimeWarp.Architecture and TimeWarp.Nuru sections from documentation/migration.md, but three current pages still say they are there: readme.md:119-121 ("the three consumer sections ... are in migration.md"), skills/tw-mediator/SKILL.md:223-225 ("has the package table and the TimeWarp.State, TimeWarp.Architecture, and TimeWarp.Nuru sections"), and documentation/release-notes/15.0.0.md:8-9 ("Migration steps for TimeWarp.State, TimeWarp.Architecture, and TimeWarp.Nuru are in migration.md"). Trigger (produced): a reader or agent follows any of the three pointers. Impact: they look for content that no longer exists, and the task's goal was to remove wrong statements. Fix: drop the consumer-section wording from all three and describe what migration.md still holds (package ids, ValueTask signatures, Unit.ValueTask, removed types). Recurrence: none needed beyond searching for references when a section is deleted.

### M2 — Severity: nit — Status: open

- Location: agent.md:86

Opportunity (documentation drift made by this change). agent.md:86 says "`TimeWarp.Nuru` 4.0.0-beta.28 ships `lib/net11.0` only", but this branch moves the pin in Directory.Packages.props:26 to 4.0.0-beta.31. Trigger (produced): any reader of agent.md after this merge. Impact: the page names a version the repo does not use, which is the stale-version problem this task exists to remove. Fix: delete the version number and say `TimeWarp.Nuru` ships `lib/net11.0` only. Recurrence: with no number written there, the next pin bump cannot make it stale.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:71

Opportunity. The comment "The generator already reports graph errors in its own host." now sits above the `DispatchCoverage? coverage = ...` line, which it does not explain. On origin/master the equivalent comment sat directly above RegisterCompilationEndAction, followed by the line "TWM012 still belongs to this analyzer there". The conflict resolution separated the two. Impact: the comment reads as the reason for creating DispatchCoverage, and the "still belongs ... there" line below lost its antecedent. Fix: move the comment back below the coverage declaration, directly above the TWM012 comment line.

### M4 — Severity: nit — Status: open

- Location: skills/tw-mediator/SKILL.md:41

Opportunity. The change replaced the Directory.Packages.props sample, which also pinned Microsoft.Extensions.DependencyInjection, with two `dotnet add package` commands for the mediator packages only. The host .csproj sample just below still has a versionless `<PackageReference Include="Microsoft.Extensions.DependencyInjection" />`. Trigger (produced): an agent follows the skill in a new repo with central package management. It runs the two commands, copies the project file, and has no PackageVersion for the DI package. Impact: restore should fail with NU1010, and the skill no longer says how to supply that version (read from the text, not run). Fix: add `dotnet add package Microsoft.Extensions.DependencyInjection` to the command block. That still writes no version number.

## Reviewer notes

Scope: the full diff origin/master...645ac3c2, the task spec, the implementer restatement and Results, and the task 058 records for RR-contracts-08 to 11, RR-analyzer-09 to 11 and RR-discovery-13.

Corrected statements: I checked these against source or the task 058 record. unit.cs confirms Unit.ValueTask is an uncached getter. Only the generator project declares InternalsVisibleTo. The direct cached-handler send arm, the Send(object) wording, and the verify-samples step match the task 058 record.

Diagnostics: TWM013 is absent at tag v15.0.0-beta.9 and present at v15.0.0-beta.10, so the Shipped row is right, and only TWM014 stays unshipped. The generator compiles the same linked diagnostic-descriptors.cs and declares no descriptors of its own, so the reflection test covers every id. The test needs a real table row, not just a mention of the id.

Packaging: the analyzer project stays IsPackable=false, so removing its pack settings, NU5128 suppression and readme leaves nothing dependent on them. I found no remaining live reference to the deleted readme or to the Workspaces package.

Recorded gates cover the change. The pack run predates the origin/master merge, and CI repeats it.

Conclusion: the implementation matches the goal and there is no misread. Four small documentation and comment leftovers remain open (M1 to M4). The unticked optional release guard is explained in work.md and is not a finding.
