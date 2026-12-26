# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 787674f95fbc378fdadac682e0b3ea244ffc0fc2..d5db7f1807d7d78556a3871f84fb701079d0b19a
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
- Location: agent.md:96

Opportunity, documentation drift. The Build Properties section says samples/ sets TreatWarningsAsErrors back to false and "The AOT sample sets it back to `true` so trim and AOT warnings fail publish." Trigger (produced): this change also sets TreatWarningsAsErrors to true in timewarp-mediator-examples-generated-requests.csproj:7 and timewarp-mediator-examples-named-pipelines.csproj:7, so the sentence now names one of three projects. Impact: agent.md is loaded into every agent session and contradicts both the project files and samples/readme.md, which says each executable treats warnings as errors. Fix: change the sentence to say that each executable sample sets it back to `true` so trim and AOT warnings fail publish. Recurrence: none proposed; this is a one-line prose fact and a check would cost more than it saves.

## Reviewer summary

Round 1 review of task 075 at d5db7f18 found one documentation error and no code defects.

The change does what the task asks:
- All three executable samples set `PublishAot` in their own project files, and `verify-samples` publishes and runs each one as a native binary. The property is not passed on the command line, so the netstandard2.0 sample generator is unaffected.
- The AOT sample checks that one notification is delivered exactly once.
- The two samples that failed silently now print their actual values to stderr. The expected-output list and its reader are gone.
- The settings listed in RR-hosts-06 are deleted, and the comparison project keeps its unconditional `Optimize`.

The implementer's restated goal matches the task, so there is no misread to record.

Open finding M1: `agent.md` still says only the AOT sample turns `TreatWarningsAsErrors` back on. This change turns it on in all three executable samples.

I did not run a build, test or audit. The recorded results cover `dev build`, `dev verify-samples` (64 s locally) and the audit. Native binaries for all three samples are present under `artifacts/publish`. I also read the SDK 11.0.101 analyzer targets, which confirm that `PublishAot` enables both the trim and AOT analyzers.

Remaining risk: the time two more native publishes add to CI is still unmeasured, as the task notes.

## Reviewer detail

fix pass needed for open findings M1
