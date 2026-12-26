# Review round 4 — general

Written by the host from review/round-4/verdict.json.

- Scope reviewed: 845e65cd29108a7a4a708617e28f7ca526acf7ed..ee227ccab0ce892bed0db376f8ce592a2aa39e34
- Round: 4
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: readme.md:119

Opportunity (documentation drift). Three current pages sent readers to the TimeWarp.State, TimeWarp.Architecture and TimeWarp.Nuru sections this branch deleted from documentation/migration.md. Fixed in 4a8ced30: readme.md, skills/tw-mediator/SKILL.md and documentation/release-notes/15.0.0.md describe what migration.md holds. The round 4 delta does not touch these pages.

### M2 — Severity: nit — Status: fixed

- Location: agent.md:86

Opportunity (documentation drift). agent.md named TimeWarp.Nuru 4.0.0-beta.28 while the branch pins beta.31. Fixed in 4a8ced30: the version number is removed. The round 4 delta does not touch it.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:79

Opportunity. The comment about the generator reporting graph errors in its own host sat above the DispatchCoverage declaration, which it does not explain. Fixed in 4a8ced30: it is directly above the TWM012 comment line and RegisterCompilationEndAction, and it is still there at ee227cca.

### M4 — Severity: nit — Status: fixed

- Location: skills/tw-mediator/SKILL.md:44

Opportunity. The skill's install commands omitted Microsoft.Extensions.DependencyInjection, which the host project sample references. Fixed in 4a8ced30: the command block adds that package with --prerelease. The round 4 delta does not touch it.

### M5 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:24

Opportunity (wrong Design statement made by this branch). The comment said a declared request pattern makes a generator host build the graph at compilation end, which the code does not do. Fixed in 2572bfa3: the comment names only a generated handler as the trigger and says request pattern checks do not use the graph. This matches the compilation-end action, which runs RequestPatternAnalysis.Check first and returns at !HostDeclaresGeneratedHandler before it reads graph.Value. The remaining imprecision about where the handler is declared is M7.

### M6 — Severity: nit — Status: fixed

- Location: documentation/release-notes/15.0.0-beta.14.md:13

Opportunity (documentation drift made by this branch). The Build section named old dev-tool versions. Fixed in 2572bfa3: all seven versions match Directory.Packages.props (Build.Tasks 2.0.1-beta.5, SourceGenerators 1.0.0-beta.23, Nuru and Nuru.DevCli 4.0.0-beta.31, Amuru and Amuru.Tools 3.0.0-beta.18, Terminal 2.0.0-beta.10). The clause about Nuru's minimum versions is gone, which is right because Nuru beta.31 asks only for Build.Tasks 2.0.1-beta.4.

### M7 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:24

Opportunity (imprecise Design wording from the M5 fix). The comment says a generator host builds the graph at compilation end only "when the host declares a generated handler". Trigger: a host that references a member assembly whose type carries a GeneratedHandlerAttribute-derived attribute. HasGeneratedHandlerAttribute scans every assembly in membership.MemberAssemblies, so the graph is built there too, and glossary.md defines host and member assembly as different things. Impact: a reader could think only the host project is scanned. Behavior is correct. Fix at the next edit of this file: "when the host or a member assembly declares a generated handler". Wontfix rationale: the code is right, and one imprecise word in a comment does not justify another fix pass. Decided by the reviewer and recorded in review/disposition.md.

## Reviewer notes

Scope: the delta since round 3 (845e65cd to ee227cca). The only product changes are in 2572bfa3: one sentence in documentation/release-notes/15.0.0-beta.14.md and two Design comment lines in request-handler-analyzer.cs. The rest is kanban files. No code changed.

M5: I read the compilation-end action, HostDeclaresGeneratedHandler, HasGeneratedHandlerAttribute and Membership.TryCreate. Request patterns are checked before the guard and the graph is read after it, as the comment now says.

M6: I compared the seven versions with Directory.Packages.props and all match. Origin has no v15.0.0-beta.14 tag, so the notes are still unpublished.

New finding: M7. The new comment says "the host declares", but the scan also covers referenced member assemblies. It is a wording nit with correct code behind it, so I recorded it as wontfix.

Recorded gates: work.md records a clean build and an audit with all 46 checks passing after the fix. Analyzer tests were not rerun, which is fine for a text-only change. dev pack is recorded only before the merges with master, and PR 168 listed no CI checks when I looked, so CI still has to confirm it.

Merge state: origin/master is ahead only by kanban files and merges without conflicts.

Conclusion: no finding is open. I found no misread between the restatement and the task.
