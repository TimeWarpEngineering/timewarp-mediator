# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 66a43d83da372e99be359da4eb162e059d0d251c..c084ec22b6763fb2e604a259324a9ae6d4859605
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/architecture.md:243

Opportunity (documentation drift). Several documents still describe the behavior this change removed. Trigger (produced): a reader or agent looks up how to stop emission in a project that references Generators. Stale places: (1) documentation/architecture.md:243-252, the Membership section, says a project that references Generators emits unless TWM008 stops it, and that a library avoids emission by not referencing Generators. The property table at line 274 of the same file now says TimeWarpMediatorGenerator=false disables it. (2) skills/tw-mediator/SKILL.md:62 says a project that references Generators emits a mediator, and lines 200-202 say a reference 'always emits a mediator in that compilation'. (3) agent.md:108-113 describes TimeWarpMediatorGenerator only as an analyzer input and gives not referencing the package as the way to avoid emission. (4) documentation/migration.md:64, the package table, says 'A reference emits a mediator in that compilation', while lines 13 and 191 of that file give the new switch. Impact: agents that load the skill or agent.md are told there is no switch, so they would keep the copied RemoveMediatorGenerator targets this task exists to retire. Fix: in each place, say that a Generators reference emits by default and that TimeWarpMediatorGenerator=false stops generated source and generator diagnostics. Keep the statement that TimeWarpMediatorAssembly=false does not stop emission. Keeping 'libraries do not reference Generators' as the recommended setup is fine. Recurrence: point the skill and agent.md at the property table in architecture.md instead of restating the rule.

## Reviewer notes

Reviewed the full diff against origin/master, the task, the goal restatement, the task 058 decisions for T11, and the code the change reaches: MembershipOptions, Membership, RequestHandlerAnalyzer, the buildTransitive props, the test host helper, and a sample of the timewarp-ganda project files that set the property.

Correctness: an explicit false (trimmed, any case) makes the options value null, and the model step then returns empty sources and diagnostics. Both source outputs read only that model, so nothing is emitted and no generator diagnostic is reported, TWM008 included. The options and model values stay equatable, so incremental caching is kept. A missing property still means enabled, and the Design region says so. The props condition matches the other two properties. A value set earlier, for example in Directory.Build.props, is now kept, and a value set in the project file already won.

Analyzer: with the property false, the analyzer takes over the TWM001 to TWM003 graph checks for member assemblies, as migration.md now says. TimeWarpMediatorAssembly keeps its meaning. The timewarp-ganda library projects I read set both properties to false, so they get neither generated source nor graph checks.

Tests: the new theory covers a compilation with the runtime references, where an enabled generator emits, and one without them, where the existing MissingContracts test shows TWM008. Both assert no generated trees and no diagnostics. No existing check was weakened.

Version rule: the Design region states that both packages must have the same version, as decided in task 058, with no added check.

Record: Results and How to validate cover the change. They list a targeted run of 17 cases, not a full test run or a pack.

Conclusion: the code needs no change. One documentation drift finding, M1, is open.
