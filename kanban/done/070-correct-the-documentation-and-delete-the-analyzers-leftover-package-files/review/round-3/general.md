# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: c05c084ff4c06ec78c6e01a41f9aba8197f20953..845e65cd29108a7a4a708617e28f7ca526acf7ed
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: readme.md:119

Opportunity (documentation drift). Three current pages sent readers to the TimeWarp.State, TimeWarp.Architecture and TimeWarp.Nuru sections this branch deleted from documentation/migration.md. Fixed in 4a8ced30: readme.md, skills/tw-mediator/SKILL.md and documentation/release-notes/15.0.0.md describe what migration.md holds. The merge in 90d5b1b6 did not touch these pages.

### M2 — Severity: nit — Status: fixed

- Location: agent.md:86

Opportunity (documentation drift). agent.md named TimeWarp.Nuru 4.0.0-beta.28 while the branch pins beta.31. Fixed in 4a8ced30: the version number is removed. The merge in 90d5b1b6 did not bring it back.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:79

Opportunity. The comment about the generator reporting graph errors in its own host sat above the DispatchCoverage declaration, which it does not explain. Fixed in 4a8ced30: it is directly above the TWM012 comment line and RegisterCompilationEndAction, and it kept that place through the merge in 90d5b1b6.

### M4 — Severity: nit — Status: fixed

- Location: skills/tw-mediator/SKILL.md:44

Opportunity. The skill's install commands omitted Microsoft.Extensions.DependencyInjection, which the host project sample references. Fixed in 4a8ced30: the command block adds that package with --prerelease. The merge in 90d5b1b6 did not touch it.

### M5 — Severity: nit — Status: open

- Location: source/timewarp-mediator-analyzers/request-handler-analyzer.cs:24

Opportunity (wrong Design statement made by this branch). Lines 23-24 say a generator host builds the graph at compilation end only "when a generated handler or request pattern is declared". Trigger (produced): a host that declares only a GeneratedRequestPatternAttribute. The compilation-end action returns at the !HostDeclaresGeneratedHandler check before it reads graph.Value. HasGeneratedHandlerAttribute looks only for GeneratedHandlerAttribute-derived attributes, GeneratedRequestPatternAttribute derives from Attribute, and RequestPatternAnalysis.Check does not use the graph. Impact: the Design region records a cost the code does not have, in a task about correcting wrong statements. The text on master was right ("when some type carries a GeneratedHandlerAttribute-derived attribute"); 8edf5396 changed it, and rounds 1 and 2 missed it. Fix: say the graph is built at compilation end only when a generated handler is declared, and that request patterns are checked without the graph. Comment only, no code change.

### M6 — Severity: nit — Status: open

- Location: documentation/release-notes/15.0.0-beta.14.md:13

Opportunity (documentation drift made by this branch). The Build section says the dev-tool pins were bumped to TimeWarp.Build.Tasks 2.0.1-beta.4, TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.28, and TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.17. This branch's Directory.Packages.props pins 2.0.1-beta.5, 4.0.0-beta.31 and 3.0.0-beta.18. Trigger (produced): source/Directory.Build.props still has version 15.0.0-beta.14 and origin has no v15.0.0-beta.14 tag, so these notes describe the release that will contain the new pins. Impact: the published notes name the wrong versions. Fix: change the sentence to the versions in Directory.Packages.props, including the "floors Nuru 4.0.0-beta.28 requires" clause.

## Reviewer notes

Scope: the delta since round 2 (6ed555bb), which is the merge of origin/master in 90d5b1b6 with task 066, and the updated Results in work.md. I also reread the branch's own edits in the files that merge touched, against the task spec, its resume note and the implementer restatement.

Merge: both sides stand. Against master, request-handler-analyzer.cs and diagnostic-descriptors.cs differ only in comments, so the TWM015 and TWM016 checks are unchanged. There are no conflict markers. The introduction of diagnostics.md names the right reporters for libraries and hosts, and its table has a row for all 13 descriptor ids. The Unshipped file holds TWM014, TWM015 and TWM016. TWM012, TWM013 and the removed rules are in the Shipped file.

Earlier findings: M1 to M4 remain fixed.

New findings: M5 is a Design sentence this branch made wrong. I confirmed it by reading the compilation-end action, HasGeneratedHandlerAttribute and RequestPatternAnalysis.Check. M6 is the beta.14 release note, which lists dev-tool versions this branch has since raised.

Recorded gates: the build, 59 analyzer tests and the audit are recorded after the merge. The audit has one warning, about another task's worktree. dev pack is recorded only before the master merges, and CI repeats it.

Conclusion: the merge is correct and no code change is needed. Two text fixes are open. I found no misread between the restatement and the task.
