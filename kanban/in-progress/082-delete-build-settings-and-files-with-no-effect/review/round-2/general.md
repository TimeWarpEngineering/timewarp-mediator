# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b81417d8219179934a94fd28b0cfa512d3732ad8..0ba82db7d9c9a370ac14d31d8192a1f3c465d8e6
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: .gitignore:1

Violation. The rewrite had removed the first line `# Modified by Steven T. Cramer`, which agent.md says to keep as the Apache-2.0 section 4(b) change notice. Fixed in 066505bb: the line is back as line 1.

### M2 — Severity: suggestion — Status: fixed

- Location: agent.md:86

Opportunity, documentation drift. agent.md named the old Nuru beta.28 pin and listed Source Link under the root Directory.Build.props. Fixed in 066505bb: the version number is gone, Source Link is off the root list, and line 104 says the SDK supplies the provider while source/Directory.Build.props sets PublishRepositoryUrl and EmbedUntrackedSources. Lines 21 and 22 of that file confirm it.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/082-delete-build-settings-and-files-with-no-effect/work.md:28

Opportunity. The recorded Results left out five package bumps. Fixed in 066505bb: Results lists all five with old and new versions, names ganda repo audit --fix as the source, and says the final pack and the fix pass build used the dev CLI rebuilt with the new pins. The versions match Directory.Packages.props.

## Reviewer notes

Reviewed the delta since round 1 (b81417d8 to 0ba82db7): the .gitignore header, three agent.md edits, and the updated Results in work.md. Compared each fix with the files it describes: line 1 of .gitignore, the Source Link properties in source/Directory.Build.props, the pins in Directory.Packages.props, and the Nuru version string in bin/dev. The restored Nuru 4.0.0-beta.31 package has only a net11.0 lib folder, so the agent.md statement holds. Outside kanban, the old Nuru and Amuru pins and the removed Source Link package now appear only in past release notes, which are history. No tracked file is ignored by the new .gitignore. The restatement matches the task. M1, M2 and M3 are fixed, and the delta adds no new defect.
