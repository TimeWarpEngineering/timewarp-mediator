# Cap Roslyn packages at the supported SDK compiler

## Description

Package refresh task 056 reproduced CS9057 and subsequent CS0234 with Roslyn 5.13 on .NET SDK 11.0.101 (compiler 5.12). Mediator packages compiler-hosted generators and analyzers. CSharp.Workspaces requires matching CSharp/Common, and CodeStyle ships compiler-hosted analyzers.

## Requirements

- Under [ganda.audit] in .editorconfig, configure package-pin-currency.ceiling using sdk-roslyn for the incompatible Microsoft.CodeAnalysis.CSharp, Microsoft.CodeAnalysis.Analyzers, Microsoft.CodeAnalysis.CSharp.Workspaces, and Microsoft.CodeAnalysis.CSharp.CodeStyle package IDs. Cite task 057 and explain the compiler/load constraint. Preserve other audit policy and avoid globbing unrelated version schemes such as BannedApiAnalyzers or NetAnalyzers.
- Keep compiler-compatible pins and verify the refresh selector skips incompatible releases. Preserve ganda repo audit --fix changes. No discretionary version bump or release.
- Run applicable build and test gates, including the existing compiler compatibility assertion, and record results in work.md.

## Checklist

- [ ] Add and verify the compiler-version ceilings.
- [ ] Run validation and record results.

## Session

- Created: 01a29ce8-2c45-7f13-b34a-5974f11b22ff (2026-12-23)

## Notes

[Additional context]
