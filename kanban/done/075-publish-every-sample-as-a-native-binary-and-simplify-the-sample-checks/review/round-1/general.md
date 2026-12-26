# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 787674f95fbc378fdadac682e0b3ea244ffc0fc2..d5db7f1807d7d78556a3871f84fb701079d0b19a
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: agent.md:96

Opportunity, documentation drift. The Build Properties section says samples/ sets TreatWarningsAsErrors back to false and "The AOT sample sets it back to `true` so trim and AOT warnings fail publish." Trigger (produced): this change also sets TreatWarningsAsErrors to true in timewarp-mediator-examples-generated-requests.csproj:7 and timewarp-mediator-examples-named-pipelines.csproj:7, so the sentence now names one of three projects. Impact: agent.md is loaded into every agent session and contradicts both the project files and samples/readme.md, which says each executable treats warnings as errors. Fix: change the sentence to say that each executable sample sets it back to `true` so trim and AOT warnings fail publish. Recurrence: none proposed; this is a one-line prose fact and a check would cost more than it saves.

## Reviewer notes

Reviewed the full diff against the task, the goal restatement, and RR-hosts-04, RR-hosts-05 and RR-hosts-06 in the task 058 disposition.

Verifier: every Exe project now goes through PublishAndRunAotAsync. The output folder and binary name come from the project name. Publish failure, a missing binary, a timeout and a nonzero exit each set a failing exit code. The deleted RunAsync, AcceptSampleOutput and SampleExpectedOutput have no remaining references.

Samples: each one compares its own results and returns 1 on a mismatch, so deleting the stdout list loses no check. The named-pipelines and AOT failure branches now print every value they test. The new Pinged notification counts deliveries on the instance, and the sample requires exactly one.

Project settings: the root props enable Nullable, so removing the samples override and the repeated enables is consistent. The SDK 11.0.101 analyzer targets turn on the trim and AOT analyzers from PublishAot. The netstandard2.0 generator keeps its LangVersion, and the comparison project keeps Optimize. The LangVersion and ImplicitUsings lines left in the other test projects and the package smoke project are outside the locations RR-hosts-06 lists.

Recorded gates: build, verify-samples and audit results are present and cover the change.

Conclusion: the code is correct and in scope. One line in agent.md was left stale by the change (M1).
