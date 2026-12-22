# Implementation Plan: Job Board

**Branch** 001-job-board | **Date** 2026-12-22 | **Spec** [Approved functional baseline](spec.md)

**Input** specs/001-job-board/spec.md, all 12 clarifications, 34 FR/AC pairs, BR-01 through BR-09, EC-01 through EC-16, NFR-01 through NFR-09 and SC-01 through SC-06. The 16 checked requirements markers supersede the older review note. Keep all approved exclusions.

## Summary

Build one React client, one modular ASP.NET Core Web API and one PostgreSQL database. Demonstrate the complete employer-to-candidate workflow and administrative controls using synthetic records. Keep files behind the API. Every subsequent task must link its FR, AC, affected files, assigned contributor and verification evidence. This plan ends after design.

## Technical Context

| Topic | Baseline |
|---|---|
| Languages and platform | JavaScript on Node 24 LTS, C# 14 targeting net10.0, Windows development and current Chrome, Firefox and Edge |
| Primary dependencies | React 19.2, Vite 8, Tailwind 4.3, Lucide React 1, Router 7, Axios 1, ASP.NET Core Identity and JwtBearer 10, Swashbuckle 10 |
| Storage | PostgreSQL 17, EF Core 10 migrations and Npgsql 10, private local files |
| Testing | xUnit v3, WebApplicationFactory with real PostgreSQL, Vitest 4.1 and React Testing Library 16.3, Postman and browser walkthroughs |
| Project type and scale | Three-tier web app, four contributors, four roles, eight stories and 19 screens |
| Performance | At least 1,000 seeded jobs and 95 of 100 actions per group usable within three seconds under recorded local conditions |
| Constraints | Monthly PKR, Asia/Karachi date boundaries, private immutable submission files, immediate revocation, no cloud or distributed services |

See [research](research.md) for inventory, supported version lines, alternatives and trust boundaries.

## Constitution Check

Both gates assess design compliance. Implementation evidence remains mandatory later.

| Principle | Before design | After design and enforcement |
|---|---|---|
| I Spec-driven | Pass, clarified baseline | Pass, [verification](verification.md) maps every FR. Generate tasks before code |
| II Stack | Pass, prescribed stack | Pass, version matrix in research and real provider tests |
| III Architecture | Pass, three tiers | Pass, explicit DI boundaries below |
| IV Security | Pass, role and resource limits | Pass, session version checks, private files, validation and unique pairs |
| V Interface | Pass, approved screens | Pass, 19 routes with responsive and accessible states |
| VI Quality | Pass, acceptance criteria | Pass, both builds and automated suites required, manual evidence specified |
| VII Collaboration | Pass, feature branch | Pass, assigned milestones and review rules below |
| VIII Documentation | Pass, project evaluation scope | Pass, model, contracts and quickstart with README synchronization required |

## Project Structure

### Documentation (this feature)

Under specs/001-job-board use [research.md](research.md), [data-model.md](data-model.md), [HTTP contracts](contracts/api.md), [frontend contracts](contracts/frontend.md), [verification.md](verification.md) and [quickstart.md](quickstart.md). Keep the spec authoritative. Future tasks.md follows design review.

### Source Code (repository root)

Proposed paths only. No scaffolding during planning.

```text
backend/
  JobBoard.Api/
    Controllers/ Services/ Interfaces/ Entities/ DTOs/ Data/
    Validation/ Authorization/ Middleware/ Configuration/ FileStorage/ Migrations/
  JobBoard.Tests/
    Unit/ Integration/ Fixtures/
frontend/
  src/
    pages/ components/ layouts/ features/ services/ hooks/
    auth/ routes/ utils/ assets/
  tests/
docs/
  postman/ verification/
```

**Structure decision** Organize by accounts, profiles, postings, discovery, applications, saves and moderation within these folders. Inject scoped business services and DbContext, a clock and file storage interface. Controllers bind DTOs, authorize, validate and delegate. Services enforce state transitions and ownership, coordinate transactions and project read-only DTOs. EF Core handles persistence directly. Avoid generic repositories and separate microservices.

Exception middleware maps failures to Problem Details and records trace IDs, durations and status without bodies, secrets or PII. Configure HTTPS, routing, explicit CORS, authentication, rate limits, authorization and endpoints in dependency order. Apply resource policies before returning data. Restrict Swagger UI to Development. Validate configuration at startup.

React layouts compose feature pages and shared controls. Route guards consume AuthContext. Hooks call domain service modules through a single Axios instance restricted to the API origin, attach bearer and version headers, cancel superseded searches and surface field errors. No direct filesystem or database access.

### Milestones and ownership

| Milestone | Depends on | Deliverable and exit evidence | Lead |
|---|---|---|---|
| M1 Foundation | Reviewed tasks | Tool pins, project skeletons, Identity schema, constraints, migrations, non-login fixtures, Compose isolation, production headers, test harness and readiness checks | Shared |
| M2 Authentication and profiles | M1 | Sessions, authenticated seed accounts, role policies, both profiles, file boundary and shared cleanup worker. Verify denied access and completeness | Mudasir Mujtaba Rana with Muhammed Shayan Waseem for resume uploads |
| M3 Job management | M2 | Company-owned posting lifecycle, employer dashboard and counts. Verify ownership and expiry | Muhammed Ahmed Waheed Muraad |
| M4 Discovery | M3 | Public listing interface, details, search, filtering, sorting and stable paging. Record discovery baseline per verification.md | Muhammed Musaab Bin Ahmed |
| M5 Applications | M2, M3, M4 | Submission snapshots, review, decisions and withdrawal. Verify concurrent conflicts | Muhammed Shayan Waseem |
| M6 Saves and administration | M4, M5 | Private saved jobs and moderation with suspension, reinstatement and erasure tests | Muhammed Shayan Waseem for saves and Mudasir Mujtaba Rana for administration |
| M7 Integration and handoff | M1 through M6 | Matched baseline regression, browser matrix, full verification, UI refinement, README, contracts, decisions and presentation evidence | Shared |

All four contributors own foundation, testing, integration and documentation together. Preserve truthful authorship in focused task-linked feature branch commits. Review staged paths for secrets, personal data and generated output. Exclude my-project/ and my-project.zip from all edits and tooling. Require readable code, updated README setup and execution steps, models and OpenAPI in the same change. Never close an implementation task with failed or unrun required checks.

## Delivery boundaries

Use [quickstart](quickstart.md) for ordered provisioning and G1. M1 adds only infrastructure readiness outside the 38 business operations. Use test-host-only fault fixtures and no business endpoints. Activate real development Identity provisioning only in M2. Use the M2 cleanup service again for M5 snapshots and M6 erasure. For anonymized records the field policy in data-model.md and AnonymousHistory in the HTTP contract override ordinary response shapes.

Plan tests against the published contract first. Establish compile-time interfaces and test doubles before importing production types. Record expected failing assertions separately from successful execution. Apply [verification](verification.md) at every gate and see [remediation](remediation.md) for the review trail.

## Complexity Tracking

No constitutional exceptions. Session version and durable file cleanup address immediate revocation and filesystem failure without adding infrastructure. Revisit only with measured evidence or a changed requirement.
