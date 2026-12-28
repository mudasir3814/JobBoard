# Implementation Plan — PNDC extension

Draft for review · 2026-12-28 · [Feature](spec.md) · [Tasks](tasks.md)

## Summary

Deliver four increments in order. P1 adds a development-only analytics command. P2 extracts encrypted private storage. P3 adds local diagnostics. P4 reproduces all course checks. No approval for implementation is implied.

## Technical Context

Keep existing C# ASP.NET Core target, EF Core/Npgsql, PostgreSQL, Identity/JWT, React/Vite, xUnit, Vitest and Postman. Verify new dependencies when implementing each increment. Use real PostgreSQL on the guarded test target and synthetic files only for tests. No EF migration expected.

## Constitution Check

| Principle | Baseline and proposed disposition |
|---|---|
| I Spec driven | 001 frozen. Review numbered PN requirements, tasks and gates before implementation. |
| II Stack | Retain existing stack. Second executable uses the same ASP.NET Core conventions and private OpenAPI. |
| III Architecture | Conditional for P2. Three logical tiers remain. Approve the 001 design deviation and record the interpretation in [architecture](architecture.md) before extraction. |
| IV Security | Preserve server validation, role/owner checks, Identity, revocation and unique constraints. Extend protection to private HTTP and storage. |
| V Interface | No UI change. Recheck responsive layouts, keyboard and validation/loading/empty/error states. |
| VI Quality | Per-task builds and suites plus [acceptance](acceptance.md). No inherited pass claims. |
| VII Collaboration | Use a dedicated implementation branch off reviewed baseline, focused task-linked commits, real authorship and staged-file review. |
| VIII Documentation | Synchronize setup, contracts, diagrams, data handling and verification alongside each change. |

Post-design review leaves III pending for P2. Other principles have planned controls and require execution evidence. Preserve 001 T001–T164, all historical results and open gates.

## Project Structure

### Documentation (this feature)

[Research](research.md), [architecture](architecture.md), [model](data-model.md), [internal HTTP](contracts/resumes.md), [quickstart](quickstart.md), [acceptance](acceptance.md) and [traceability](traceability.md).

### Source Code (repository root)

| Milestone | Expected changes after approval |
|---|---|
| P1 | backend/JobBoard.Api/Program.cs, Analytics/, Services/Search.cs only if projection access needed, backend/JobBoard.Tests/ and README.md |
| P2 | backend/JobBoard.slnx, new backend/JobBoard.ResumeService/, API FileStorage/, Services/, Validation/, Program.cs, project references, tests, internal OpenAPI and docs |
| P3 | Both Program.cs and project files, lockfiles, Dockerfiles, compose.pndc.yaml overlay, infra/pndc/ provisioning, smoke checks and setup docs |
| P4 | docs/pndc/, dedicated Postman scenarios, reproducible checks and README.md links |

## Complexity Tracking

Only the private PDF service adds a business process. P2 accepts network latency, certificate provisioning and recovery work to meet R4.1. P3 tools are local evaluation infrastructure. No new frontend, shared database writer, orchestration platform or service per controller. Rollback and cutover are documented in the architecture decision.
