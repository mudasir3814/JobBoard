# PROJECT_CONTEXT

## 1. Project overview

This repository contains a four-person university Job Board project and a PNDC extension.

- Baseline Job Board: public job discovery, candidate and employer workspaces, applications, application review, moderation, saved jobs, private profile and snapshot PDFs, PostgreSQL persistence, and a React/ASP.NET Core web application.
- PNDC extension: parallel job analytics, extraction of resume storage into a separate C# HTTPS microservice with AES-256-GCM, distributed tracing and monitoring, and a final P4 verification/rehearsal.
- The baseline specification is in [specs/001-job-board/spec.md](./specs/001-job-board/spec.md). The PNDC specification is in [specs/002-pndc-extension/spec.md](./specs/002-pndc-extension/spec.md).
- Governing project rules are in [.specify/memory/constitution.md](./.specify/memory/constitution.md) and [AGENTS.md](./AGENTS.md).

Academic objectives are the implementation and evidence of REST, role/ownership authorization, concurrent database writes, parallel processing, encryption and key management, microservices, mutual TLS, distributed tracing, metrics, dashboards, alerts, deployment safety, accessibility, and end-to-end verification.

The baseline task file assigns 164 tasks. Its recorded allocation counts are 89 Shared, 28 MR, 11 AM, 9 MB and 27 SW. These are responsibility labels only, not proof of contribution or effort; do not infer authorship or human participation from them. The repository's current P4 evidence does not establish a four-person collaboration rehearsal or human usability observations.

## 2. Technology stack and architecture

### Technology

- Frontend: React, Vite, JavaScript/JSX, Tailwind CSS conventions, Lucide React, Axios, React Testing Library/Vitest.
- Backend: C#/.NET 10, ASP.NET Core Web API, ASP.NET Core Identity, JWT bearer authentication, Entity Framework Core, Npgsql.
- Database: PostgreSQL 17.
- Resume service: separate ASP.NET Core C# host, HTTPS/mTLS, PdfPig, AES-256-GCM, OpenTelemetry.
- Operations: Docker Compose, PostgreSQL, Jaeger, Prometheus, Grafana, local Mailpit, OTLP.
- Verification: xUnit, Vitest, Playwright, Newman/Postman, EF migration tooling, PowerShell scripts.
- Local API: HTTPS on 7043; local frontend: HTTPS on 5173.

### Architecture

```mermaid
flowchart LR
  Browser[React/Vite presentation] -->|HTTPS REST/JWT| API[JobBoard.Api]
  API -->|EF Core and PostgreSQL locks| DB[(PostgreSQL)]
  API -->|Local PDF mode| LogoAndFiles[(Logo/private file storage)]
  API -->|Remote mode mTLS + traceparent| Resume[JobBoard.ResumeService]
  Resume -->|AES-256-GCM| PDF[(Encrypted PDF volume)]
  API -->|OTLP| Jaeger
  Resume -->|OTLP| Jaeger
  Prometheus -->|Scrape private metrics| API
  Prometheus -->|Scrape private metrics| Resume
  Grafana -->|PromQL| Prometheus
  Grafana -->|SMTP| Mailpit
```

The three logical tiers remain presentation, application/API, and persistence. P2 adds a private PDF boundary rather than a second public application tier.

## 3. Web Engineering requirements and implementation status

The baseline implementation covers the eight US stories and the four role/resource domains:

1. US1 authentication and role registration.
2. US2 candidate and employer profile management.
3. US3 employer job publishing and lifecycle.
4. US4 anonymous and signed-in job discovery/search.
5. US5 candidate applications and private snapshots.
6. US6 employer applicant review and decisions.
7. US7 administrator account/posting moderation and account erasure.
8. US8 saved jobs.

The baseline has 38 public business operations and 19 frontend routes/screens. The API contract is in [specs/001-job-board/contracts/api.md](./specs/001-job-board/contracts/api.md).

Implementation status: M1-M6 pass. M7 technical implementation and most verification pass, but G7 is FAIL because T157-T164 remain open. The [M7 evidence](./docs/verification/M7.md) explicitly records that no human usability observations, four-person rehearsal, final attribution audit or release sign-off was performed.

## 4. PNDC requirements and implementation status

- PN01 C#/REST and baseline REST compatibility: implemented and verified.
- PN02 parallel/concurrent processing: implemented and verified.
- PN03 cancellation, timings and worker bound: implemented and verified.
- PN04 separate C# processes and private HTTPS: implemented.
- PN05 AES-256-GCM envelope and nonce/key lifecycle: implemented.
- PN06 ownership, session and erasure behavior: implemented.
- PN07 timeout/replay/migration/recovery behavior: implemented and tested.
- PN08 distributed tracing: implemented.
- PN09 Prometheus/Grafana metrics: implemented.
- PN10 Grafana alerting and local Mailpit notification: implemented.
- PN11 final integrated evidence: substantively partial at P4; G4 remains open for human journeys and final line/traceability closeout.

P1-P3 are completed as repository evidence. P4 is partial, with substantive T187-T189 artifacts present but no closeout commit and T187-T190 unchecked in [specs/002-pndc-extension/tasks.md](./specs/002-pndc-extension/tasks.md).

## 5. Milestone status

### Baseline M1-M7

| Milestone | Status | Recorded evidence |
|---|---|---|
| M1 | PASS | 26 backend tests, 8 Vitest tests, infrastructure/schema/readiness evidence. |
| M2 | PASS | 42 backend tests, 18 Vitest tests. JWT/session/profile/upload work verified. |
| M3 | PASS | 47 backend tests, 22 Vitest tests. Job publication/lifecycle verified. |
| M4 | PASS | 51 backend tests, 28 Vitest tests. 1,028 posting seed, search/discovery and 100/100 SC-05 checks. |
| M5 | PASS | 64 backend tests, 36 Vitest tests. Concurrent application snapshots and review verified. |
| M6 | PASS | 75 backend tests, 40 Vitest tests. Moderation, erasure and saved-job concurrency verified. |
| M7 | G7 FAIL/OPEN | 80 backend tests, 44 Vitest tests. T147-T156 passed. T157-T164 remain open: human usability, collection/deployment/demo/traceability/G7 closeout. |

M1 and M2 evidence: [docs/verification/M1.md](./docs/verification/M1.md), [docs/verification/M2.md](./docs/verification/M2.md). M3-M7: [docs/verification/M3.md](./docs/verification/M3.md), [docs/verification/M4.md](./docs/verification/M4.md), [docs/verification/M5.md](./docs/verification/M5.md), [docs/verification/M6.md](./docs/verification/M6.md), [docs/verification/M7.md](./docs/verification/M7.md).

### PNDC P1-P4

| Milestone | Status | Summary |
|---|---|---|
| P1 | VERIFIED | T165-T170, job analytics and benchmark. |
| P2 | VERIFIED | T171-T180, private encrypted resume service and migration/recovery rehearsal. |
| P3 | VERIFIED | T181-T186, Jaeger/Prometheus/Grafana/Mailpit and outage evidence. |
| P4 | PARTIAL | Automated evidence and deployment are recorded. T187-T190 remain unchecked; G4 is open for mandatory manual and final closeout evidence. |

## 6. T187-T190 and P4 partial implementation

- T187: Partial. [docs/pndc/JobBoard.postman_collection.json](./docs/pndc/JobBoard.postman_collection.json), [scripts/P4Postman.cjs](./scripts/P4Postman.cjs), [scripts/P4Browser.cjs](./scripts/P4Browser.cjs), [docs/pndc/P4.md](./docs/pndc/P4.md), and [scripts/Use-P4.ps1](./scripts/Use-P4.ps1) exist. P4 records 81 requests and 98 assertions. Browser automation recorded 19 screens at each of 360, 768, and 1440. P4.md explicitly says no separate human/manual rehearsal was performed.
- T188: Partial/technically evidenced. The latest closeout run built the backend solution with zero warnings/errors and passed 90/90 xUnit and 49/49 Vitest tests; the frontend production build passed. P4.md records G1-G3 replay and benchmark values. T188 remains unchecked because task acceptance and final integrated evidence are not closed.
- T189: Partial. [docs/pndc/viva.md](./docs/pndc/viva.md) has commands, architecture, recovery, source locations and screenshots. Final line numbers/linking and clean rehearsal remain incomplete.
- T190: Not complete. [specs/002-pndc-extension/traceability.md](./specs/002-pndc-extension/traceability.md) still states all extension results pending and P4 T187-T190 cover final proof. P4.md G4 disposition remains open.

Recovery baseline: T186 commit `a62abe2ff5dd730c0a924e5f4e279abbc5a7b849`, dated 2026-12-28. The P4 stop point was after artifact creation and automated/recorded evidence, before final closeout, viva traceability linking, human journeys, and T187-T190 task updates. Subsequent local closeout commits may be ahead of this baseline; use `git log` and `git status` for the live state.

## 7. Git state

- Branch: `feature/002-pndc-extension`
- T186 recovery baseline: `a62abe2ff5dd730c0a924e5f4e279abbc5a7b849` (`T186 Record verified distributed trace, Grafana metrics and three local alert cycles`).
- The P4 closeout work is local to this branch. This clone has no configured Git remote; the intended repository URL must be confirmed before push or pull-request creation. Check `git log` and `git status` for the current HEAD and worktree.
- P4 closeout artifacts:
  - [docs/pndc/JobBoard.postman_collection.json](./docs/pndc/JobBoard.postman_collection.json)
  - [docs/pndc/P4.md](./docs/pndc/P4.md)
  - [docs/pndc/viva.md](./docs/pndc/viva.md)
  - [docs/pndc/P4-dashboard.png](./docs/pndc/P4-dashboard.png)
  - [docs/pndc/P4-trace.png](./docs/pndc/P4-trace.png)
  - [scripts/P4Browser.cjs](./scripts/P4Browser.cjs)
  - [scripts/P4Postman.cjs](./scripts/P4Postman.cjs)
  - [scripts/Use-P4.ps1](./scripts/Use-P4.ps1)
- `.agents/skills/` contains local Spec Kit skill files; it is not application source and must not be staged or bulk-formatted.
- Preserve `my-project/` and `my-project.zip`.

## 8. Backend source inventory

### API entry and configuration

- [backend/JobBoard.Api/Program.cs](./backend/JobBoard.Api/Program.cs): DI, Identity, JWT, storage selection, CORS/rate limiting, analytics CLI, migrations/seed CLI, telemetry and HTTP pipeline.
- [backend/JobBoard.Api/Configuration/PlatformOptions.cs](./backend/JobBoard.Api/Configuration/PlatformOptions.cs): database/CORS/platform settings.
- [backend/JobBoard.Api/Configuration/OpenApi.cs](./backend/JobBoard.Api/Configuration/OpenApi.cs): Swagger/OpenAPI configuration.
- [backend/JobBoard.Api/Data/DiscoverySeed.cs](./backend/JobBoard.Api/Data/DiscoverySeed.cs): guarded, additive, deterministic P4 discovery fixtures; does not initialize Identity accounts.
- [backend/PndcTelemetry.cs](./backend/PndcTelemetry.cs): OpenTelemetry tracing and Prometheus-style private metrics.

### Authorization and middleware

- [backend/JobBoard.Api/Authorization/ActiveAccount.cs](./backend/JobBoard.Api/Authorization/ActiveAccount.cs): JWT validation, role/session database recheck.
- [backend/JobBoard.Api/Services/Session.cs](./backend/JobBoard.Api/Services/Session.cs): 15-minute HS256 session creation and logout revocation.
- [backend/JobBoard.Api/Middleware/ProblemMiddleware.cs](./backend/JobBoard.Api/Middleware/ProblemMiddleware.cs): sanitized problem responses/tracing.
- [backend/JobBoard.Api/Middleware/SecurityHeaders.cs](./backend/JobBoard.Api/Middleware/SecurityHeaders.cs): production security headers.

### Controllers

Auth, profiles, public/jobs, employer jobs/applications, candidate applications, saved jobs, and admin moderation are in [backend/JobBoard.Api/Controllers/](./backend/JobBoard.Api/Controllers).

### Services and interfaces

[backend/JobBoard.Api/Services/](./backend/JobBoard.Api/Services) contains registration/session, profile, publishing/lifecycle, search/filter/paging, application submission/snapshots/decisions/history, saved jobs, suspension/moderation and erasure. [backend/JobBoard.Api/Interfaces/](./backend/JobBoard.Api/Interfaces) defines service contracts.

### File storage

- [backend/JobBoard.Api/FileStorage/LocalFileStorage.cs](./backend/JobBoard.Api/FileStorage/LocalFileStorage.cs): legacy local PDFs/logos.
- [backend/JobBoard.Api/FileStorage/ResumeClient.cs](./backend/JobBoard.Api/FileStorage/ResumeClient.cs): remote PDF operations and bounded replay.
- [backend/JobBoard.Api/FileStorage/ResumeTransport.cs](./backend/JobBoard.Api/FileStorage/ResumeTransport.cs): mTLS and pinned server certificate.
- [backend/JobBoard.Api/FileStorage/Cleanup.cs](./backend/JobBoard.Api/FileStorage/Cleanup.cs): orphan/pending removal reconciliation.

### Data and entities

- [backend/JobBoard.Api/Data/JobBoardContext.cs](./backend/JobBoard.Api/Data/JobBoardContext.cs): EF IdentityDbContext.
- [backend/JobBoard.Api/Data/ModelConfiguration.cs](./backend/JobBoard.Api/Data/ModelConfiguration.cs): constraints, uniqueness and indexes.
- [backend/JobBoard.Api/Entities/](./backend/JobBoard.Api/Entities): ApplicationUser, profiles, JobCategory, Job, JobApplication, SavedJob, PendingFileRemoval.

### PNDC resume service

- [backend/JobBoard.ResumeService/Program.cs](./backend/JobBoard.ResumeService/Program.cs): private identity-bound HTTPS, mTLS allowlist, readiness and init/import/rotate CLI.
- [backend/JobBoard.ResumeService/Storage/EncryptedResumeStore.cs](./backend/JobBoard.ResumeService/Storage/EncryptedResumeStore.cs): AES-256-GCM, durable nonce reservation, key-version envelope and atomic writes.
- [backend/JobBoard.ResumeService/Controllers/ResumesController.cs](./backend/JobBoard.ResumeService/Controllers/ResumesController.cs): private PUT/GET/DELETE/inventory.
- [backend/JobBoard.ResumeService/Migration/ResumeImport.cs](./backend/JobBoard.ResumeService/Migration/ResumeImport.cs): byte-reconciliation migration/import.

### P1 analytics

- [backend/JobBoard.Api/Analytics/JobAnalytics.cs](./backend/JobBoard.Api/Analytics/JobAnalytics.cs): detached posting projection, sequential/partition-local counting, merge and top-five ranking.
- [backend/JobBoard.Api/Analytics/AnalyticsDemo.cs](./backend/JobBoard.Api/Analytics/AnalyticsDemo.cs): Development-only benchmark.

### Tests

Backend unit/integration tests are under [backend/JobBoard.Tests/](./backend/JobBoard.Tests). Frontend tests are in [frontend/tests/](./frontend/tests).

## 9. Important frontend files

- [frontend/src/main.jsx](./frontend/src/main.jsx): application bootstrap, API origin and readiness.
- [frontend/src/auth/AuthContext.jsx](./frontend/src/auth/AuthContext.jsx): in-memory 15-minute session and automatic timer logout.
- [frontend/src/routes/ProtectedRoute.jsx](./frontend/src/routes/ProtectedRoute.jsx): account verification, role guard and role navigation.
- [frontend/src/services/http.js](./frontend/src/services/http.js): HTTPS-only, same-origin Axios guard and If-Match behavior.
- Route modules under [frontend/src/routes/](./frontend/src/routes): authentication, profiles, jobs, applications, moderation and saved jobs.
- Reusable hooks and services under [frontend/src/hooks/](./frontend/src/hooks) and [frontend/src/services/](./frontend/src/services).
- Page components include Home, JobListings/JobEditor/ManageJobs/Applicants/ApplicantDetails, CandidateProfile/CompanyProfile, Apply/MyApplications, SavedJobs and Admin users/jobs in [frontend/src/pages/](./frontend/src/pages).
- [frontend/src/pages/Access.jsx](./frontend/src/pages/Access.jsx) displays the existing registration policy, live password indicators, field-specific feedback and duplicate-email errors. The policy and API contract are unchanged.
- [frontend/tests/Authentication.test.jsx](./frontend/tests/Authentication.test.jsx) covers Candidate/Employer validation, backend error mapping and duplicate registration.

## 10. API endpoints, entities and migrations

There are 38 business operations:

- Auth/profile: register, login, logout, me, candidate profile/resume, employer company/logo.
- Discovery: categories, public jobs and public job details.
- Employer: managed jobs list/detail/create/edit/close/delete, application lists/detail/decision.
- Candidate: submit/withdraw application, candidate application history, application snapshot download.
- Saves: put/delete/list.
- Administration: list/suspend/reinstate/erase users, list jobs, remove posting.

Public contract details and failures are in [docs/api.md](./docs/api.md).

Main entities: ApplicationUser, CompanyProfile, CandidateProfile, JobCategory, Job, JobApplication, SavedJob, PendingFileRemoval. Identity tables are standard ASP.NET Identity tables. The migration is [backend/JobBoard.Api/Migrations/20261222115540_InitialCreate.cs](./backend/JobBoard.Api/Migrations/20261222115540_InitialCreate.cs). Normal startup does not migrate automatically. Only the explicit local migration command uses `--migrate-local`.

## 11. Concurrency, async handling and benchmarks

- Protected operations use async EF/Core HTTP/I/O and cancellation tokens.
- Job analytics uses `Parallel.For`/`Parallel.ForEach` partition-local dictionaries, a merge phase, deterministic ranking and `MaxDegreeOfParallelism` capped by 4 and logical processor count.
- Application, save and decision races use PostgreSQL transactions, lock order, unique constraints, optimistic versions and conflict responses.
- Database pool default is 32 unless the connection string supplies an explicit maximum.
- P4 race regression: 50 application pairs, 50 save pairs, 50 decision pairs, and withdrawal-vs-decision. All passed in the recorded P4 run.
- P4 benchmark on a release container with 14 logical processors, seed 165, warm-up and five alternating pairs:
  - 1,000 jobs: sequential median 0.914 ms, parallel 1.101 ms, 0.831x.
  - 500,000 jobs: sequential median 243.941 ms, parallel 81.646 ms, 2.988x.
  - Peak parallel worker count was 4.

Benchmark and race evidence are in [docs/pndc/P4.md](./docs/pndc/P4.md) and [docs/verification/races.md](./docs/verification/races.md).

## 12. JWT, RBAC, AES-256-GCM and mTLS

- JWT: HS256, external base64 signing key of at least 32 decoded bytes, explicit issuer/audience, 15-minute lifetime, exact claims, no clock skew.
- RBAC: ASP.NET Identity Candidate/Employer/Administrator roles. A role, active account, session version and resource ownership are rechecked in the database for protected calls.
- Logout and account suspension/erasure increment sessionVersion, immediately invalidating existing tokens.
- AES: 256-bit key read by key version, 96-bit nonce, 128-bit tag, object-key and envelope binding, encrypted format includes format byte, key version, nonce, tag and ciphertext.
- A durable 64-bit counter reserves nonce space before encryption. Key counter and key material must be backed up/restored together; P4 notes rotation after uncertain restoration.
- Remote resume service: private HTTPS, certificate-based client allowlist, pinned server certificate, loopback/private ports, no plaintext fallback.
- [backend/JobBoard.ResumeService/Setup.cs](./backend/JobBoard.ResumeService/Setup.cs) creates local demo identities and keys. Never commit or report their credentials.

## 13. Microservice and inter-service communication

P3/P4 Compose starts the API and resume service in separate containers with separate networks. `Resume__Url` and `Resume__Identity` enable remote mode together. The API pins the resume server and presents its internal identity PFX. The resume service validates exact client certificates and permits importer operations only for PUT/GET inventory.

Communication is HTTPS JSON/HTTP for private PDF methods, plus W3C `traceparent`. A 5-second HTTP timeout budget permits at most bounded transport replay. No retry is made for authorization, validation, conflict or integrity errors. Legacy logos and pending cleanup remain in API storage; PDFs use the resume service only in remote mode.

## 14. OpenTelemetry, Prometheus, Grafana and Mailpit

- [compose.pndc.yaml](./compose.pndc.yaml) defines P3 API, resume, Jaeger, Prometheus, Grafana and Mailpit.
- Private metrics endpoint: port 9464 `/metrics` on each C# service.
- Metrics include readiness, process CPU, memory, active requests, errors, duration histogram and HTTP counters.
- Prometheus: [infra/pndc/prometheus.yml](./infra/pndc/prometheus.yml).
- Grafana provisioning: [infra/pndc/grafana/](./infra/pndc/grafana).
- Grafana alert rules are in [infra/pndc/grafana/alerts.yaml](./infra/pndc/grafana/alerts.yaml).
- P3 alert types: unavailable resume after 30 seconds and API 5xx ratio above 5% over at least 20 requests in two minutes.
- P4 outage evidence shows the API 5xx alert fired, errors remained in a five-minute window, and all two-rule pairs resolved after recovery.

## 15. Latest verification evidence

- P4: 98/98 Newman assertions, no request failures; 38 public operations separately compared through OpenApi tests.
- Latest closeout run: backend solution build passed with 0 warnings and 0 errors; full xUnit passed 90/90, 0 failed, 0 skipped, using the guarded test configuration from `scripts/Use-Local.ps1`.
- Latest closeout run: frontend production build passed; full Vitest passed 49/49 across 13 files with Node 24.24.0 and the P4 HTTPS API base URL.
- Strict-TLS closeout probes: API readiness and frontend returned HTTP 200 with TLS verification result 0. Seven P4 containers were running; the database and Mailpit reported healthy.
- `git diff --check` passed. Git emitted line-ending warnings for LF files that may be normalized to CRLF on a future write.
- P4: 19 browser screens at 360, 768 and 1440 px; P4.md explicitly labels this automation, not a human/manual walkthrough.
- P4 G3: recovery, trace and alert evidence; target and readiness recovery passed.
- P4 after the approved additive seed: 1,029 total jobs / 1,026 publicly visible; the original development database stayed at 1,042 total / 1,032 public. Exact state and discovery checks are in [docs/pndc/P4.md](./docs/pndc/P4.md).
- P4 G4: remains open.
- M7: 80 backend and 44 frontend tests, but G7 open because T157-T164 lack human/attribution/release evidence.
- P2: mTLS, AES round trip, rotation, timeout, restart and erasure recovery passed in synthetic tests.
- P3: seven store traces found at one rehearsal; P4 screenshots exist for final trace and Grafana dashboard.

No live migration, live database cutover or live resume-store migration was executed.

## 16. Exact local PowerShell commands

### Local setup and start

```powershell
Set-Location (git rev-parse --show-toplevel)
if (!(Test-Path .env)) { .\scripts\Initialize-Local.ps1 }
.\scripts\Initialize-Accounts.ps1
. .\scripts\Use-Local.ps1
docker compose up -d --wait db
.\scripts\Check-Database.ps1
dotnet run --project backend\JobBoard.Api --no-launch-profile -- --urls https://localhost:7043
```

Run in a second terminal:

```powershell
Set-Location (git rev-parse --show-toplevel)
. .\scripts\Use-Local.ps1
npm.cmd --prefix frontend run dev -- --host localhost --port 5173 --strictPort
```

### Local migration/provisioning

```powershell
. .\scripts\Use-Local.ps1
dotnet run --project backend\JobBoard.Api --no-build --no-launch-profile -- --migrate-local
$env:Seed__Enabled='true'
dotnet run --project backend\JobBoard.Api --no-launch-profile -- --seed-development
```

The seed command must explicitly opt into Development. Always reset `Seed__Enabled` after use.

### P3 isolated stack

```powershell
. .\scripts\Use-Local.ps1
foreach ($n in 'Api','ResumeService') {
  dotnet publish backend\JobBoard.$n -c Release -o backend\JobBoard.$n\bin\p3publish
}
. .\scripts\Use-Pndc.ps1
dotnet ef migrations script --project backend\JobBoard.Api --configuration Release --output "$env:P3_HOME\schema.sql"
Invoke-PndcStack up -d --build --wait
node scripts\PndcTraffic.mjs
.\scripts\Test-PndcTelemetry.ps1
```

Controlled outage and stop:

```powershell
node scripts\PndcTraffic.mjs --outage
Start-Sleep 100
.\scripts\Test-PndcTelemetry.ps1 -CheckAlerts
Invoke-PndcStack stop
```

### P4 isolated rehearsal

For an already provisioned P4 volume, start the isolated services from the repository root:

```powershell
. .\scripts\Use-P4.ps1
Invoke-PndcStack up -d --wait
```

In a second terminal, start the HTTPS frontend:

```powershell
fnm env --use-on-cd --shell powershell | Out-String | Invoke-Expression
fnm use (Get-Content .node-version)
. .\scripts\Use-P4.ps1
npm.cmd --prefix frontend run dev -- --host localhost --port 5373 --strictPort
```

The current P4 certificate is trusted in the local development user scope. Keep strict TLS validation enabled. Do not repeat `Initialize-P4Accounts` on an existing volume; use it only during a separately authorized first-time setup. To rebuild only the API after an approved source change, run `dotnet publish backend\JobBoard.Api\JobBoard.Api.csproj -c Release --no-restore -o backend\JobBoard.Api\bin\p3publish`, then run `Invoke-PndcStack build api` and `Invoke-PndcStack up -d --no-deps --force-recreate api`. Stop Vite with Ctrl+C and stop P4 containers with `Invoke-PndcStack stop`; these commands preserve volumes.

For automated P4 checks in the terminal with `Use-P4.ps1` loaded, build the static site and use Node's strict system trust:

```powershell
npm.cmd --prefix frontend run build -- --outDir ..\.local\p4\site
node --use-system-ca scripts\P4Postman.cjs
foreach ($width in 360,768,1440) {
  Start-Sleep 65
  node --use-system-ca scripts\P4Browser.cjs msedge $width
}
```

Stop Vite before `P4Browser.cjs`; its HTTPS server binds port 5373. These automation results do not replace the human US1-US8 walkthrough.

### Shutdown

```powershell
# Stop Ctrl+C in API and frontend terminals.
docker compose stop db
```

P3/P4 stop uses `Invoke-PndcStack stop`. P3 can use `Invoke-PndcStack unpause resume` after interruption.

## 17. Local application and dashboard URLs

- Frontend: `https://localhost:5173`
- API: `https://localhost:7043`
- Swagger: `https://localhost:7043/swagger/index.html`
- Readiness: `https://localhost:7043/health/ready`
- P3 Jaeger: `http://127.0.0.1:16686`
- P3 Prometheus: `http://127.0.0.1:9090`
- P3 Grafana: `http://127.0.0.1:3000/d/pndc/job-board`
- P3 Mailpit: `http://127.0.0.1:8025`
- P4 API: `https://127.0.0.1:18443`
- P4 frontend: `https://localhost:5373`
- P4 Jaeger: `http://127.0.0.1:18686`
- P4 Prometheus: `http://127.0.0.1:18990`
- P4 Grafana: `http://127.0.0.1:18300/d/pndc/job-board`
- P4 Mailpit: `http://127.0.0.1:18025`

## 18. Development account provisioning

Use [scripts/Initialize-Accounts.ps1](./scripts/Initialize-Accounts.ps1), [scripts/Use-Local.ps1](./scripts/Use-Local.ps1), and the README provisioning command. It creates private synthetic local accounts under `%LOCALAPPDATA%\JobBoard\accounts.json` only once. Do not inspect, log or copy credentials into this context or repository reports.

The P4 script creates synthetic P4 identities only on an isolated P4 volume. The synthetic administrator email/password are environment values in the P4 terminal; do not export or report them. A normal public registration cannot create an Administrator.

## 19. Outstanding blockers and known limitations

1. G7/M7 remains FAIL: T157-T164 are unchecked.
2. G4/P4 remains open: no independent manual US1-US8 human rehearsal or actual tester attribution.
3. T189 final line numbers and clean rehearsal closeout are incomplete.
4. T190 traceability and G4 closeout are incomplete.
5. The P4 task markers/specifications remain unchanged. This clone has no configured remote, so push/PR needs the verified repository URL.
6. A live database/live resume-store migration is explicitly not approved or executed.
7. P4 P4.md records a synthetic PDF left in the isolated encrypted volume after role cleanup; no plaintext signature was found and no operator document was examined.
8. P4 P4.md also notes Linux missing optional Kerberos library `libgssapi_krb5.so.2`; password DB access worked.
9. Original M7 T157-T164 remain open, including usability, four-person demo and attribution evidence.
10. P4 automation uses generated/loopback-only certificates and disposable identities; it is not a production or external verifier.
11. No public deployment evidence exists.

## 20. Remaining implementation steps in dependency order

For P4, do not implement new application functionality. Complete the handover in this order:

1. Obtain and verify the intended GitHub repository URL before configuring a remote, pushing, or creating a pull request.
2. Perform and record the actual manual US1-US8 walkthrough on P4 at 360, 768 and 1440. Include tester identity, date, revision, viewport, expected and observed outcome. P4.md provides automated and expected steps, not human evidence.
3. Repeat any acceptance-required G1-G3 checks on the final revision and preserve only sanitized evidence.
4. Complete T189 viva final line numbers, exact methods/classes, clean setup reproduction and recovery steps.
5. Update T187-T190 after evidence exists, then update [specs/002-pndc-extension/traceability.md](./specs/002-pndc-extension/traceability.md), P4.md and [specs/002-pndc-extension/tasks.md](./specs/002-pndc-extension/tasks.md). Do not alter markers until checks run.

For the baseline M7, separate unresolved work remains T157-T164. T158-T161 prepare collection/docs but should only proceed after the human T157 usability evidence required by their dependency chain.

## 21. Manual US1-US8 integrated P4 procedure

Use the P4 isolated environment and synthetic P4 identities:

1. Open public search. Register Candidate and Employer ordinary roles; verify Administrator public signup is denied.
2. US1: sign in, wrong-role/anonymous redirects, dashboards and logout/session revocation.
3. US2 Employer: save company profile. Candidate: save profile and upload/replace a synthetic PDF.
4. US3: publish Engineering/remote job with future 2030 deadline and 100-200 monthly PKR range; edit/close and test foreign-owner edit denial.
5. US4: search unique synthetic title, open details and exercise filters/paging.
6. US5: candidate applies with synthetic PDF/letter, sees Pending, retry/duplicate is rejected, withdrawal and alternate PDF cases pass.
7. US6: employer sees applicant, reviews independent snapshot, changes to Shortlisted/Hired/Rejected and foreign PDF/record access is denied.
8. US7: administrator suspends/reinstates and removes a posting; erase a disposable account and verify revoked session and anonymous history.
9. US8: candidate saves twice, opens saved list and removes; unavailable/empty behavior remains correct.
10. Repeat representative keyboard-only and viewport checks at 360, 768 and 1440 x 900.

Record expected and actual result rather than assuming P4Browser assertions mean human completion.

## 22. PNDC viva source guide

Primary:

- [backend/JobBoard.Api/Program.cs](./backend/JobBoard.Api/Program.cs)
- [backend/JobBoard.Api/Services/Session.cs](./backend/JobBoard.Api/Services/Session.cs)
- [backend/JobBoard.Api/Authorization/ActiveAccount.cs](./backend/JobBoard.Api/Authorization/ActiveAccount.cs)
- [backend/JobBoard.Api/Analytics/JobAnalytics.cs](./backend/JobBoard.Api/Analytics/JobAnalytics.cs)
- [backend/JobBoard.ResumeService/Storage/EncryptedResumeStore.cs](./backend/JobBoard.ResumeService/Storage/EncryptedResumeStore.cs)
- [backend/JobBoard.ResumeService/Controllers/ResumesController.cs](./backend/JobBoard.ResumeService/Controllers/ResumesController.cs)
- [backend/JobBoard.ResumeService/Program.cs](./backend/JobBoard.ResumeService/Program.cs)
- [backend/JobBoard.Api/FileStorage/ResumeClient.cs](./backend/JobBoard.Api/FileStorage/ResumeClient.cs)
- [backend/JobBoard.Api/FileStorage/ResumeTransport.cs](./backend/JobBoard.Api/FileStorage/ResumeTransport.cs)
- [backend/PndcTelemetry.cs](./backend/PndcTelemetry.cs)
- [compose.pndc.yaml](./compose.pndc.yaml)
- [docs/pndc/P4.md](./docs/pndc/P4.md)
- [docs/pndc/viva.md](./docs/pndc/viva.md)

Demonstrate: role and JWT recheck, 50-pair race winner, AES envelope round trip, mTLS denied identity, 500k analytics speedup vs small-input overhead, one linked upload trace, private metrics, one Grafana alert and resolved notification.

## 23. Web Engineering viva

Demonstrate:

- Public discovery and search on [frontend/src/pages/JobListings.jsx](./frontend/src/pages/JobListings.jsx) and [backend/JobBoard.Api/Services/Search.cs](./backend/JobBoard.Api/Services/Search.cs).
- JWT/RBAC and session revocation from [backend/JobBoard.Api/Authorization/ActiveAccount.cs](./backend/JobBoard.Api/Authorization/ActiveAccount.cs).
- Application uniqueness and stale-version concurrency from [backend/JobBoard.Api/Services/Apply.cs](./backend/JobBoard.Api/Services/Apply.cs) and [backend/JobBoard.Api/Services/Decision.cs](./backend/JobBoard.Api/Services/Decision.cs).
- Snapshot isolation and account erasure from [backend/JobBoard.Api/Services/ResumeSnapshot.cs](./backend/JobBoard.Api/Services/ResumeSnapshot.cs) and [backend/JobBoard.Api/Services/AccountErasure.cs](./backend/JobBoard.Api/Services/AccountErasure.cs).
- Database entities/constraints in [backend/JobBoard.Api/Data/ModelConfiguration.cs](./backend/JobBoard.Api/Data/ModelConfiguration.cs).
- Responsive, keyboard and role navigation in [frontend/src/routes/ProtectedRoute.jsx](./frontend/src/routes/ProtectedRoute.jsx) and [frontend/src/auth/AuthContext.jsx](./frontend/src/auth/AuthContext.jsx).

## 24. Resume instructions for another AI assistant

1. Start from the governing constitution and AGENTS instructions. Do not implement source changes unless a team-approved follow-on task explicitly asks for them.
2. Preserve the committed P4 work and local `.agents/`; do not bulk-format or delete either.
3. Do not modify or delete `my-project/`, `my-project.zip`, secrets, private certificate directories, local volumes or existing database state without explicit approval.
4. Re-read [specs/002-pndc-extension/tasks.md](./specs/002-pndc-extension/tasks.md) and [docs/pndc/P4.md](./docs/pndc/P4.md) before editing.
5. Recommended next action: complete P4 human/manual US1-US8 evidence and final viva/traceability closeout. Do not mark T187-T190 complete based only on automation.
6. When P4 evidence is complete, stage P4 artifacts, inspect staged paths for credentials/private identities/keys/generated data, then update task markers and traceability only to match actual results.
7. Baseline M7 remains a separate outstanding chain. Do not use P4 human evidence to claim baseline M7 usability or four-person approval.
8. No live migration or resume cutover. Run the P4/P3 stacks only with isolated volumes and synthetic identities. Do not guess a GitHub remote; this clone had none configured at closeout.
