# Review round 5 — general

Written by the host from review/round-5/verdict.json.

- Scope reviewed: c63890e6370a08be2dd8983e53830856b99f4619..1fbeae8a2ce4b4c77b833f68156e4465dcbda51d
- Round: 5
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: readme.md:119

Opportunity (documentation drift). Three current pages sent readers to the TimeWarp.State, TimeWarp.Architecture and TimeWarp.Nuru sections this branch deleted from documentation/migration.md. Fixed in 4a8ced30: readme.md, skills/tw-mediator/SKILL.md and documentation/release-notes/15.0.0.md describe what migration.md holds. The round 5 delta does not touch these pages.

### M2 — Severity: nit — Status: fixed

- Location: agent.md:86

Opportunity (documentation drift). agent.md named TimeWarp.Nuru 4.0.0-beta.28 while the branch pins beta.31. Fixed in 4a8ced30: the version number is removed. The merge that resolved agent.md (71fef71a) did not bring it back.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:79

Opportunity. The comment about the generator reporting graph errors in its own host sat above the DispatchCoverage declaration, which it does not explain. Fixed in 4a8ced30: it is directly above RegisterCompilationEndAction, and it is still there after the merge with task 067.

### M4 — Severity: nit — Status: fixed

- Location: skills/tw-mediator/SKILL.md:44

Opportunity. The skill's install commands omitted Microsoft.Extensions.DependencyInjection, which the host project sample references. Fixed in 4a8ced30: the command block adds that package with --prerelease, and it is present at the reviewed commit.

### M5 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:24

Opportunity (wrong Design statement made by this branch). The comment said a declared request pattern makes a generator host build the graph at compilation end, which the code does not do. Fixed in 2572bfa3. It is still correct after task 067 removed the HostDeclaresPattern check: RequestPatternAnalysis.Check runs first, and the action returns at !HostDeclaresGeneratedHandler before it reads graph.Value.

### M6 — Severity: nit — Status: fixed

- Location: documentation/release-notes/15.0.0-beta.14.md:13

Opportunity (documentation drift made by this branch). The Build section named old dev-tool versions. Fixed in 2572bfa3: all seven versions match Directory.Packages.props. The round 5 delta does not touch the notes or the pins.

### M7 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:24

Opportunity (imprecise Design wording from the M5 fix). The comment says a generator host builds the graph at compilation end only "when the host declares a generated handler". Trigger: a host that references a member assembly whose type carries a GeneratedHandlerAttribute-derived attribute. HasGeneratedHandlerAttribute scans every assembly in membership.MemberAssemblies, so the graph is built there too. Impact: a reader could think only the host project is scanned. Behavior is correct. Fix at the next edit of this file: "when the host or a member assembly declares a generated handler". Wontfix rationale: the code is right, and one imprecise word in a comment does not justify another fix pass. Decided by the reviewer in round 4 and recorded in review/disposition.md. The merge did not change this comment.

## Reviewer notes

Scope: the delta since round 4, ee227cca to 1fbeae8a. It holds the merges 71fef71a and ef31359c plus kanban commits. I read both merge resolutions with git show --remerge-diff, and read the branch diff against the merged master for the code files, agent.md, architecture.md, overview.md and the glossary.

71fef71a conflicted in agent.md and documentation/overview.md. The resolved pack row combines task 072's symbol package with this card's id-free analyzer wording. The resolved workflow rows combine this card's verify-samples step with task 072's release mode. Both match RunPrAsync and RunReleaseAsync in workflow-command.cs, the expected set in package-set-check.cs, and the publish job in workflow.yml.

ef31359c conflicted only in the Design region of message-graph-builder.cs. The result is identical to master at c63890e6, so nothing task 067 deleted came back. This card's change there was to a comment paragraph that no longer exists.

request-handler-analyzer.cs merged automatically. It takes task 067's code changes and keeps this card's comments, which still describe the code. The generator project links only files that still exist. documentation/diagnostics.md has a row for each id, TWM014 to TWM016 included, and the catalog test is present.

The work follows the three resume notes and the task, so I recorded no misread. work.md covers the last merge with a build, 59 analyzer tests and an audit. dev pack is not recorded after the merges, so the pending CI run on PR #168 has to confirm it. I ran no targeted command. Conclusion: no new findings, M1 to M6 fixed, M7 wontfix.
