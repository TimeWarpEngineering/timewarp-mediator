# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: f0b91f815eaecbed6f4f7eb1adbe73da9fcd9539..509b529a277afbd99df0c93c64ed788cb038b72a
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/Directory.Build.props:11

Opportunity. IL2104 and IL3053 are still in NoWarn, but they hide nothing today, and the comment does not state the cost of hiding them. Trigger: a future dependency update that adds a trim or AOT warning. By default the native compiler collapses a dependency's warnings into these summaries, so hiding the summary hides that dependency's warnings completely; it does not help identify calls. Impact: such a warning would go unseen. No current defect. Evidence: one targeted command, run to check whether these codes hide real warnings now: `dotnet publish tools/dev-cli/dev.cs` to a temporary folder with IL2104 and IL3053 left out of NoWarn, TrimmerSingleWarn=false and TreatWarningsAsErrors=false. It generated native code with no IL diagnostics, and dev.ilc.rsp confirmed the codes were not in --nowarn. Fix: delete both codes here and from suppression-baseline.json, or say in the comment that dependency warnings are hidden. Recurrence: the root TreatWarningsAsErrors setting would then surface a new one at publish. Wontfix rationale: the task's resume note asks for no other edits, and timewarp-ganda task 936 plans to keep these two codes hidden in the shared template, so the choice belongs there with this evidence.

## Reviewer notes

Reviewed the full diff against origin/master (tools/dev-cli/Directory.Build.props, the suppression baseline, and the task kitchen), plus recommendation T27, decision 8 and finding RR-tooling-11 from task 058, and timewarp-ganda task 936. The implementer's restatement matches the task, so there is no misread to record. IL2026 and IL3050 are gone from both NoWarn and the baseline, and no other suppression of them remains in the repository. The recorded Results cover self-install, a direct native publish, the build and the audit, and they state that self-install shows publish output only on failure. A targeted native publish with the two remaining summary codes visible reported no IL warnings, so no real warning is hidden. The fleet template item is tracked by task 936, which exists in that repository's to-do column. The branch merges with current master without conflicts. One nit is recorded as wontfix; nothing is open.
