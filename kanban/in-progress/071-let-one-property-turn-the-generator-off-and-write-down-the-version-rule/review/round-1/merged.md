# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 66a43d83da372e99be359da4eb162e059d0d251c..c084ec22b6763fb2e604a259324a9ae6d4859605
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/architecture.md:243

Opportunity (documentation drift). Several documents still describe the behavior this change removed. Trigger (produced): a reader or agent looks up how to stop emission in a project that references Generators. Stale places: (1) documentation/architecture.md:243-252, the Membership section, says a project that references Generators emits unless TWM008 stops it, and that a library avoids emission by not referencing Generators. The property table at line 274 of the same file now says TimeWarpMediatorGenerator=false disables it. (2) skills/tw-mediator/SKILL.md:62 says a project that references Generators emits a mediator, and lines 200-202 say a reference 'always emits a mediator in that compilation'. (3) agent.md:108-113 describes TimeWarpMediatorGenerator only as an analyzer input and gives not referencing the package as the way to avoid emission. (4) documentation/migration.md:64, the package table, says 'A reference emits a mediator in that compilation', while lines 13 and 191 of that file give the new switch. Impact: agents that load the skill or agent.md are told there is no switch, so they would keep the copied RemoveMediatorGenerator targets this task exists to retire. Fix: in each place, say that a Generators reference emits by default and that TimeWarpMediatorGenerator=false stops generated source and generator diagnostics. Keep the statement that TimeWarpMediatorAssembly=false does not stop emission. Keeping 'libraries do not reference Generators' as the recommended setup is fine. Recurrence: point the skill and agent.md at the property table in architecture.md instead of restating the rule.

## Reviewer summary

Round 1 review of task 071 at c084ec22. The code change is correct and matches both the task and the goal restatement, so there is no misread to record. TimeWarpMediatorGenerator=false now yields an empty model, so the generator emits no source and reports no diagnostics. The props default is conditional, and the version rule is in the Design region of mediator-generator.cs. The new test covers the done-when case with and without the runtime references.

One suggestion is open (M1). Four files still say that a Generators reference always emits, or that leaving the reference out is the only way to avoid emission. One of those statements is in architecture.md, which now contradicts its own property table. Another is in the tw-mediator skill that agents read.

I ran no build, test or audit. I relied on the implementer's record: the build passed, 17 generator diagnostics and incremental cases passed, the MSBuild property was checked, and the audit passed. That record lists no full test run or pack, so those are left to CI. I did not add a review disposition to work.md because a finding is still open.

## Reviewer detail

fix pass needed for open findings M1
