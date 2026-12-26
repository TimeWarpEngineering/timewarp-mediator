# Delete the copied trace context reader once Nuru reads TRACEPARENT

## Description

The dev CLI has a copied file that writes to a private .NET field so that its trace joins the caller's. Nuru should do that.

## Depends on

- TimeWarpEngineering/timewarp-nuru#644

## Blocker

The Nuru change must also be in a released TimeWarp.Nuru package that this repository uses.

## Checklist

- [x] Delete `incoming-trace-context.cs`, its call in `dev.cs`, and the last paragraph of `telemetry.md`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T28 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-05 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.

## Resume note

2026-12-26

```text
The blocker is gone: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 are on nuget.org (released 2026-12-26) and contain task 644 (TRACEPARENT) and task 645 (shared build and test commands). Update to that version as part of this task.
```
