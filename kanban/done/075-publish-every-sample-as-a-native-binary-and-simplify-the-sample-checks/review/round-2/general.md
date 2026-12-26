# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d5db7f1807d7d78556a3871f84fb701079d0b19a..9cadb0d25cbbd4402dbe745c541958e1215fa7fb
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: agent.md:96

Opportunity, documentation drift. The Build Properties section said only the AOT sample sets TreatWarningsAsErrors back to true, while this change sets it in all three executable samples. Trigger (produced): the generated-requests and named-pipelines project files. Impact: agent.md contradicted the project files and samples/readme.md. Fix: say that each executable sample sets it back to true. Resolved in c0351dd5: the sentence now reads that way and matches line 7 of the generated-requests and named-pipelines projects and line 10 of the AOT project. Recurrence: none proposed; a check would cost more than it saves.

## Reviewer notes

Reviewed the delta from d5db7f18 to 9cadb0d2: one sentence in agent.md plus kanban records. Compared the new sentence with samples/Directory.Build.props, which sets TreatWarningsAsErrors to false, and with the three executable sample projects, which each set PublishAot and TreatWarningsAsErrors to true. The sentence is accurate, so M1 is fixed. A search of the live docs and dev CLI found no other sentence that limits the setting to the AOT sample, and no leftover reference to SampleExpectedOutput. The recorded results cover the fix pass with a build and an audit. The goal restatement matches the task. No new findings.
