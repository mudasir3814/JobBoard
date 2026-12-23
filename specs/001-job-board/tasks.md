# Tasks: Job Board

**Input** - [spec](spec.md), [plan](plan.md), [research](research.md), [model](data-model.md), [HTTP](contracts/api.md), [screens](contracts/frontend.md), [quickstart](quickstart.md) and [verification](verification.md). Constitution v1.0.0 and root AGENTS.md apply throughout.

**Prerequisites** - Review and approve this list before T001. Start only M1 after approval. Stop at every milestone gate and report evidence before starting the next authorized milestone. No boxes reflect completed work.

**Tests** - Mandatory. Each story begins with three independent case definitions. Prepare HTTP expectations, RTL scenarios and rule cases against published contracts using fixtures without importing missing types. The next DTO/interface task supplies compile-time contracts and test doubles. Bind executable assertions only when their dependencies exist and before implementing each behavior where practical. Compilation errors are not red test evidence. Exercise every listed AC individually using verification.md, including negative contract responses. Record expected failures and actual results separately, then rerun after integration. Keep tasks open until green, including earlier scaffold tasks whose checks need the M1 harness.

## Format: `[ID] [P?] [Story] Description`

After the labels each row names milestone, owner, predecessors, relevant requirements, action, path and check. A plus joins all required predecessors. Dependency means the work product is available, even if its final build or test evidence awaits the rest of the increment. Gates require actual completion. [P] allows concurrent work only within the named test wave.

- MR - Mudasir Mujtaba Rana, accounts, profiles and administration.
- AM - Muhammed Ahmed Waheed Muraad, job management and employer dashboard.
- MB - Muhammed Musaab Bin Ahmed, public discovery, search, sorting, filtering and pagination.
- SW - Muhammed Shayan Waseem, applications, resume handling and saved jobs.
- Shared - collaborative foundation, integration, tests, review and documentation. Record actual contributors, never infer authorship from assignments.

## Path Conventions

Paths are repository-relative. Follow plan.md module boundaries. Include DI registrations with services, controller mappings with DTOs, and navigation with the page tasks. Use domain names for new types. Keep unrelated edits out of shared files. Never change my-project/ or my-project.zip.

**Environment** - The previous shell resolved Node 26 via fnm and Docker CLI with only SDK 11 installed. Verify the Node 24 and SDK 10 baseline and Compose engine in M1. Follow quickstart.md in order. See [remediation](remediation.md) for review decisions.

**Gate protocol G1-G7** - From repository root run the commands below before marking any implementation task complete. Require successful builds and discovered passing tests. Use the isolated PostgreSQL 17 test database, never the development target. At each gate also compare all delivered HTTP operations with OpenAPI, exercise success and denial paths with Postman and role-specific browser sessions, and replay all AC and edge cases delivered so far. G1 uses only quickstart infrastructure checks and test-host fault fixtures. Role-specific sessions and business acceptance begin at M2. Record command, environment, expected and actual results, task IDs, contributor and sanitized evidence. Any failed, skipped or blocked required check keeps the task and gate open.

```powershell
docker compose ps
dotnet build backend/JobBoard.slnx
dotnet test backend/JobBoard.slnx --no-build
npm.cmd --prefix frontend run build
npm.cmd --prefix frontend run test -- --run
```

## Phase 1: Setup (Shared Infrastructure) - M1

- [X] T001 M1 / Shared / after approval / Verify shell tools with Get-Command node -All, node -v, npm.cmd -v, fnm list, dotnet --list-sdks and --list-runtimes in `docs/setup/inventory.md`. Check: Record paths and reconcile IDE versus fresh PowerShell PATH.
- [X] T002 M1 / Shared / after T001 / Resolve fnm initialization, verify stable Node 24 LTS patch before selecting it and pin locally in `.node-version`. Check: Reopen shell and confirm node 24 and bundled npm resolve together.
- [X] T003 M1 / Shared / after T002 / Verify the Microsoft release and checksum, install serviced .NET 10 SDK alongside 11 and pin SDK in `global.json`. Verify dotnet --version selects 10 and net10.0 targeting packs exist.
- [X] T004 M1 / Shared / after T003 / Check Docker Desktop engine, Linux containers, Compose v2 and available local ports in `docs/setup/docker.md`. Verify docker version, docker info and docker compose version succeed.
- [X] T005 M1 / Shared / after T004 / Resolve exact supported stable versions from research.md before package installs, including test adapters and PostgreSQL 17 image digest in `docs/setup/versions.md`. Verify registry metadata, security advisories, Node peer ranges and EF/Npgsql 10 compatibility.
- [X] T006 M1 / Shared / after T005 / Exclude secrets, node_modules, bin, obj, dist, uploads, test outputs and local volumes in `.gitignore`. Verify git check-ignore on sample paths, retain lockfiles.
- [X] T007 M1 / Shared / after T006 / Define placeholder-only Compose, JWT, HTTPS, CORS, storage and seed variables and user-secret setup in `.env.example`. Check: Compare quickstart keys and verify no private value or browser secret.
- [X] T008 M1 / Shared / after T007 / Prepare `infra/postgres/init.sh` for separate roles, databases, restricted grants, test marker and pg_trgm. Mount read-only before first startup with loopback, health check and project-scoped volume in `compose.yaml`. Verify docker compose config --quiet and inspect mounts without starting.
- [X] T009 M1 / Shared / after T008 / Run the fresh disposable Compose probe from `specs/001-job-board/quickstart.md` before normal startup. Verify both databases, pg_trgm, marker, rejected cross-access and docker compose up -d --wait. Stop the probe without removing volumes. Never reset existing data.
- [X] T010 M1 / Shared / after T009 / Create backend/JobBoard.slnx and C# 14 controller API with planned directories and no sample endpoints in `backend/JobBoard.Api/JobBoard.Api.csproj`. Check: Solution lists net10.0 API.
- [X] T011 M1 / Shared / after T010 / Pin Identity, JwtBearer, EF Design, Npgsql and Swashbuckle in `backend/JobBoard.Api/JobBoard.Api.csproj` and only dotnet-ef in `.config/dotnet-tools.json`. Enable NuGet locks, restore tools separately, then restore application packages with --use-lock-file. Verify generated packages.lock.json and selected versions.
- [X] T012 M1 / Shared / after T011 / Initialize React Vite directories and pin React, Router, Axios, Tailwind, Lucide and all planned testing dependencies and scripts in `frontend/package.json`. Run initial npm install to generate `frontend/package-lock.json`, review and commit both, then verify npm ci with no diff.
- [X] T013 M1 / Shared / after T012 / Integrate Tailwind Vite plugin, shared stylesheet and labeled Lucide icons in `frontend/vite.config.js`. Check: Production bundle renders styled smoke page.
- [X] T014 M1 / Shared / after T013 / Add xUnit v3, VSTest adapter, MVC.Testing and smoke case in `backend/JobBoard.Tests/JobBoard.Tests.csproj`. Add project to solution, generate both NuGet locks, review and commit. Verify locked restore and actual test discovery.
- [X] T015 M1 / Shared / after T014 / Configure Vitest, jsdom and React Testing Library cleanup with smoke render in `frontend/tests/setup.js`. Check: Headless test exits with nonzero discovery count.
- [X] T016 M1 / Shared / after T015 / Configure trusted HTTPS, exact origin CORS, ETag exposure and validated options in `backend/JobBoard.Api/Configuration/PlatformOptions.cs`. Set production CSP, HSTS, nosniff and no-referrer per research.md in `backend/JobBoard.Api/Middleware/SecurityHeaders.cs` and `frontend/public/_headers` with matching host configuration. Verify production responses, missing-secret refusal and denied foreign origin.
- [X] T017 M1 / Shared / after T016 / Configure API-only Axios, VITE_API_BASE_URL, Problem Details, per-item quoted versions and If-Match in `frontend/src/services/http.js`. Verify missing/stale responses trigger safe refresh and reconfirmation without automatic replay or credential leakage.

## Phase 2: Foundational (Blocking Prerequisites) - M1

- [X] T018 M1 / Shared / after T017 / Define scoped IdentityDbContext, UTC audit fields and concurrency tokens per data-model.md. PostgreSQL 17 via one IdentityDbContext and Npgsql migrations. UUID primary key id unless stated. All domain rows including users carry createdAt and updatedAt timestamptz in UTC and version bigint incremented on change for optimistic concurrency. Required unless marked ? or cleared by the account erasure policy. Use text for strings, text[] for skill sets, boolean flags, numeric(14,2) for monthly PKR. Trim input, reject blank required text and empty skill entries. File keys are unique opaque text references outside the web root. Use `backend/JobBoard.Api/Data/JobBoardContext.cs`. Check: Inspect erasure exceptions, mapped types and version increment on update.
- [X] T019 M1 / Shared / after T018 / Map ApplicationUser and standard Identity joins, enforce single role per data-model.md. ApplicationUser maps to AspNetUsers. Use Identity UUID user and role keys. Require unique normalized email for live accounts and unique normalized username. Email doubles as username. Identity manages passwordHash, securityStamp, concurrencyStamp, confirmation flags, optional phone, lockoutEnd?, failure count and two-factor fields. Add state (Active, Suspended, Deleted) and sessionVersion bigint default 0. Deleted users have no login credentials or contact data. AspNetRoles(id, name, normalizedName unique, concurrencyStamp). Seed Candidate, Employer and Administrator. AspNetUserRoles(userId FK, roleId FK) composite PK and unique userId for one role per live account. AspNetUserClaims and AspNetRoleClaims use integer PK id, respective userId or roleId FK and claimType, claimValue text. AspNetUserLogins uses composite text PK (loginProvider,providerKey), providerDisplayName? and userId FK. AspNetUserTokens uses composite PK (userId FK,loginProvider,name), value? text. Keep standard Identity schema even for unused login options. Remove user-side dependents explicitly on erasure. Use `backend/JobBoard.Api/Entities/ApplicationUser.cs`. Check: Reject duplicate normalized email and extra role.
- [X] T020 M1 / Shared / after T019 / Map company and candidate ownership with restricted deletion per data-model.md. CompanyProfile uses userId as PK/FK to employer. name, description, location, website? and logoKey?. First three nonblank before publishing. Validate website as absolute HTTP(S). CandidateProfile uses userId as PK/FK to candidate. fullName?, headline?, skills (default empty), education?, experience?, resumeKey?. Require name, headline, at least one skill and valid profile resume at application time, even with an override. Create an empty CandidateProfile with candidate registration so saved jobs always have a valid parent before profile completion. Use the returned profile version for subsequent edits. Allow nullable profile content for incomplete profiles and erased tombstones. Require company core fields on normal profile saves. Prevent clearing mandatory company fields on an existing publisher. Use `backend/JobBoard.Api/Entities/CompanyProfile.cs` and `backend/JobBoard.Api/Entities/CandidateProfile.cs`. Check: One profile of each applicable kind per account.
- [X] T021 M1 / Shared / after T020 / Define JobCategory and Job with checks, temporal fields and restrict FKs per data-model.md. Give JobCategory a text name and unique text normalizedName. Restrict deletion while referenced. Map Job fields companyId FK CompanyProfile, categoryId? FK JobCategory, erasedAt? timestamptz, title, description, location, jobType, minSalary, maxSalary, requiredSkills text[], deadlineDate date, postedAt timestamptz, state, closedAt?, removedAt? timestamptz. Require minSalary >= 0 and maxSalary >= minSalary, nonempty skills and one of full-time, part-time, internship or remote. Require a valid category unless the employer erasure transaction marks a retained Deleted tombstone with erasedAt and clears categoryId. Use `backend/JobBoard.Api/Entities/JobCategory.cs` and `backend/JobBoard.Api/Entities/Job.cs`. Check: Reject invalid terms and referenced category deletion.
- [X] T022 M1 / Shared / after T021 / Define JobApplication and SavedJob with separate unique pairs and history protection per data-model.md. Status is checked text default Pending. Pending and Shortlisted can switch to each other or become Hired or Rejected. Only the submitting candidate may change Pending to Withdrawn. No outgoing transitions from any final state. Enforce read-only overrides first. Count distinct submissions including withdrawals. Map JobApplication fields candidateId FK CandidateProfile, jobId FK Job, coverLetter?, resumeKey?, status, historyRef? UUID unique, anonymizedAt? timestamptz. UNIQUE(candidateId,jobId), require letter and independent snapshot until erased, createdAt is submission time. Map SavedJob fields candidateId FK CandidateProfile, jobId FK Job. UNIQUE(candidateId,jobId). Use `backend/JobBoard.Api/Entities/JobApplication.cs` and `backend/JobBoard.Api/Entities/SavedJob.cs`. Check: Verify both composite constraints and retained job links without cascades when erasure clears the category.
- [X] T023 M1 / Shared / after T022 / Enforce the two category cases in data-model.md with a database check and RESTRICT FK. Model pending cleanup and configure FK, partial Open, ordering and trigram indexes per data-model.md. Give PendingFileRemoval a unique text storageKey and integer attempts counter. Clear internal cleanup records only after verified deletion. Use `backend/JobBoard.Api/Data/ModelConfiguration.cs`. Check: Review generated schema for pg_trgm and cleanup keys.
- [X] T024 M1 / Shared / after T023 / Configure Npgsql DI, design-time settings and generate InitialCreate with EF tools in `backend/JobBoard.Api/Migrations/JobBoardContextModelSnapshot.cs`. Check: Inspect migration SQL for required keys, checks and RESTRICT. Confirm null categoryId is rejected even on ordinary Deleted jobs and allowed only on erased tombstones.
- [X] T025 M1 / Shared / after T024 / Implement `backend/JobBoard.Tests/Fixtures/TestDatabaseGuard.cs` before any test migration. Verify actual local database, role, environment and marker on the migration connection per quickstart. Prove fail-closed rejection without writes. Apply reviewed migration separately to verified dev and test targets, recording no-op repeats in `docs/verification/schema.md`.
- [X] T026 M1 / Shared / after T025 / Reuse T025 before all test writes, seeds and cleanup in `backend/JobBoard.Tests/Fixtures/ApiFactory.cs`. Configure WebApplicationFactory, independent clients, clock and temporary storage. Verify no dev fallback and isolated teardown.
- [X] T027 M1 / Shared / after T026 / Test FK integrity, invalid salaries, duplicate application and save pairs via PostgreSQL in `backend/JobBoard.Tests/Integration/SchemaTests.cs`. Check: Assert constraint errors and independent pairs accepted.
- [X] T028 M1 / Shared / after T027 / Create repeatable synthetic non-login schema fixtures for companies, profiles, categories, job dates and configurable counts in `backend/JobBoard.Tests/Fixtures/SchemaSeed.cs`. Verify two runs on the guarded test DB leave stable counts. No Identity login provisioning until T041.
- [X] T029 M1 / Shared / after T028 / Register controllers, strict validation, rate limits and redacted Problem Details with trace IDs in `backend/JobBoard.Api/Middleware/ProblemMiddleware.cs`. Verify 400, 429 and 500 via `backend/JobBoard.Tests/Fixtures/FaultController.cs` registered only in the test host. Confirm ordinary hosts expose no fault routes.
- [X] T030 M1 / Shared / after T029 / Map infrastructure GET /health/ready in `backend/JobBoard.Api/Program.cs`. Configure Development Swagger with bearer, version, multipart and error schemas in `backend/JobBoard.Api/Configuration/OpenApi.cs`. Verify 200 and simulated 503 without diagnostics, production headers and disabled production UI in `backend/JobBoard.Tests/Integration/ReadinessTests.cs`.
- [X] T031 M1 / Shared / after T030 / Build reusable page shell, navigation, focus handling, skeleton, toast, empty and retry controls in `frontend/src/layouts/AppLayout.jsx`. Check: Render keyboard and failure states at 360px.
- [X] T032 M1 / Shared / after T031 / Document SDK, Docker, secrets, migrations, ports and clean startup in `README.md`. Check: Teammate reproduces setup from locked dependencies.
- [X] T033 M1 / Shared / after T032 / Run gate G1 per quickstart and record clean Compose probe, isolation guard, repeated migrations and schema fixtures, locked restores, both builds and suites, readiness 200/503, fault responses, headers, CORS, Swagger and rendered shell in `docs/verification/M1.md`. Require actual passing evidence without business endpoints or M2 accounts.

## Phase 3: User Story 1 - Access the right workspace (Priority: P1) - M2


**Goal and independent test** - Register both roles, deny admin registration, log in seeded admin and replay logged-out token. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 1

- [X] T034 [P] [US1] M2 / Shared / after T033 / FR-1.1 FR-1.2 FR-1.5 AC-1.1 AC-1.2 AC-1.5 / Prepare HTTP contract cases for `POST /auth/register`, `POST /auth/login`, `POST /auth/logout`, `GET /auth/me` in `backend/JobBoard.Tests/Integration/AuthenticationContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T035 [P] [US1] M2 / Shared / after T033 / FR-1.1 FR-1.2 FR-1.5 AC-1.1 AC-1.2 AC-1.5 / Prepare RTL cases for UI4 `/login`, UI5 `/register`, UI6 `/candidate`, UI11 `/employer`, UI17 `/admin` in `frontend/tests/Authentication.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T036 [P] [US1] M2 / Shared / after T033 / FR-1.1 FR-1.2 FR-1.5 AC-1.1 AC-1.2 AC-1.5 / Prepare xUnit rule cases to register both roles, deny admin registration, log in seeded admin and replay logged-out token in `backend/JobBoard.Tests/Unit/AuthenticationRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 1

- [X] T037 [US1] M2 / MR / after T034+T035+T036 / FR-1.1 FR-1.2 FR-1.5 / Define strict DTOs, validation bindings, test doubles and service interfaces for 4 contract operations in `backend/JobBoard.Api/DTOs/AuthenticationContracts.cs` and `backend/JobBoard.Api/Interfaces/IAuthenticationService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T038 [US1] M2 / MR / after T037 / FR-1.1 FR-1.5 / Wire Identity stores, roles and password policy. Register C/E atomically and create an empty profile only for candidates in `backend/JobBoard.Api/Services/Registration.cs`. Check: Duplicate email and Administrator refused.
- [X] T039 [US1] M2 / MR / after T038 / FR-1.2 / Check passwords with lockout and issue 15-minute JWT with issuer, audience, subject, role, jti and sessionVersion in `backend/JobBoard.Api/Services/Session.cs`. Check: Invalid credentials give generic denial.
- [X] T040 [US1] M2 / MR / after T039 / FR-1.2 / Enforce fixed HS256 signature, exact issuer and audience, signed 15-minute lifetime, UTC expiry and not-before, required sub, iat, exp, jti, role and sessionVersion, live role/state/version checks and logout revocation in `backend/JobBoard.Api/Authorization/ActiveAccount.cs`. Verify all negative cases in verification.md including replay and missing claims.
- [X] T041 [US1] M2 / MR / after T040 / FR-1.1 FR-1.5 / Provision configurable synthetic candidates, employers, profiles, categories, dated jobs and administrator with Identity behind Development seed guards in `backend/JobBoard.Api/Data/IdentitySeed.cs`. Check: Second run preserves credentials and no public elevation.
- [X] T042 [US1] M2 / MR / after T041 / FR-1.1 FR-1.2 FR-1.5 / Expose register, login, logout and current user with strict DTOs in `backend/JobBoard.Api/Controllers/AuthController.cs`. Verify 201, 200, 204 and error bodies.
- [X] T043 [US1] M2 / MR / after T042 / FR-1.1 FR-1.2 FR-1.5 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/authentication.js` and `frontend/src/hooks/useAuthentication.js` and `frontend/src/routes/authentication.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T044 [US1] M2 / MR / after T043 / FR-1.2 / Keep token in memory, attach only to API and clear private state on logout or 401 in `frontend/src/auth/AuthContext.jsx`. Check: Refresh requires login and no persistent token.
- [X] T045 [US1] M2 / MR / after T044 / FR-1.2 / Guard nested routes with current user and role checks, add three dashboard shells and safe return navigation in `frontend/src/routes/ProtectedRoute.jsx`. Verify BR-01 and EC-07 direct access matrix.
- [X] T046 [US1] M2 / MR / after T045 / FR-1.1 FR-1.2 FR-1.5 / Build login and registration forms with inline errors and role landing in `frontend/src/pages/Access.jsx`. Check: Both public flows keyboard operable.
- [X] T047 [US1] M2 / Shared / after T046 / FR-1.1 FR-1.2 FR-1.5 / Run story tests. Manually register both roles, deny admin registration, log in seeded admin and replay logged-out token in `docs/verification/US1.md`. Verify AC-1.1 AC-1.2 AC-1.5 with actual UI and Postman outcomes.

## Phase 4: User Story 2 - Present a professional profile (Priority: P1) - M2


**Goal and independent test** - Edit both profiles with optional fields absent and replace valid and invalid uploads. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 2

- [X] T048 [P] [US2] M2 / Shared / after T047 / FR-1.3 FR-1.4 AC-1.3 AC-1.4 / Prepare HTTP contract cases for `GET /candidate/profile`, `PUT /candidate/profile`, `PUT /candidate/profile/resume`, `GET /candidate/profile/resume`, `GET /employer/company`, `PUT /employer/company`, `PUT /employer/company/logo`, `GET /companies/{id}/logo` in `backend/JobBoard.Tests/Integration/ProfilesContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T049 [P] [US2] M2 / Shared / after T047 / FR-1.3 FR-1.4 AC-1.3 AC-1.4 / Prepare RTL cases for UI7 `/candidate/profile`, UI12 `/employer/company` in `frontend/tests/Profiles.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T050 [P] [US2] M2 / Shared / after T047 / FR-1.3 FR-1.4 AC-1.3 AC-1.4 / Prepare xUnit rule cases to edit both profiles with optional fields absent and replace valid and invalid uploads in `backend/JobBoard.Tests/Unit/ProfilesRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 2

- [X] T051 [US2] M2 / MR / after T048+T049+T050 / FR-1.3 FR-1.4 / Define strict DTOs, validation bindings, test doubles and service interfaces for 8 contract operations in `backend/JobBoard.Api/DTOs/ProfilesContracts.cs` and `backend/JobBoard.Api/Interfaces/IProfilesService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T052 [US2] M2 / SW / after T051 / FR-1.3 FR-1.4 / Build injected random-key IFileStorage outside web root with validated atomic replacement and rollback in `backend/JobBoard.Api/FileStorage/LocalFileStorage.cs`. Introduce shared durable postcommit and startup retries and grace-period orphan reconciliation in `backend/JobBoard.Api/FileStorage/Cleanup.cs`. Verify failure preserves old content and retries remove only unreferenced files.
- [X] T053 [US2] M2 / SW / after T052 / FR-1.3 FR-1.4 / Check actual content, extension, MIME, image dimensions and streamed byte counts for PDF up to 5000000 and PNG/JPG/JPEG/WebP up to 2000000 in `backend/JobBoard.Api/Validation/Upload.cs`. Verify EC-15 boundary and mismatch tests.
- [X] T054 [US2] M2 / MR / after T053 / FR-1.4 / Update own candidate fields idempotently with version and skills checks in `backend/JobBoard.Api/Services/CandidateProfile.cs`. Preserve optional education, experience and separate resume. Reject missing profile with 409. Document locked, active-only maintenance repair in `docs/profile-repair.md`. Verify unchanged replay, stale rejection and no deleted-account repair.
- [X] T055 [US2] M2 / MR / after T054 / FR-1.3 / Create and update company with required core fields and safe optional website in `backend/JobBoard.Api/Services/CompanyProfile.cs`. Check: Reject unsafe URL and incomplete publisher.
- [X] T056 [US2] M2 / MR / after T055 / FR-1.3 FR-1.4 / Expose own GET and PUT profiles, logo replacement and active public logo retrieval in `backend/JobBoard.Api/Controllers/ProfilesController.cs`. Check: Foreign edits denied and disabled logo hidden.
- [X] T057 [US2] M2 / SW / after T056 / FR-1.4 / Expose own PDF upload and no-store attachment download without serving private paths in `backend/JobBoard.Api/Controllers/ProfileResumeController.cs`. Check: Unauthorized callers cannot read bytes.
- [X] T058 [US2] M2 / MR / after T057 / FR-1.3 FR-1.4 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/profiles.js` and `frontend/src/hooks/useProfiles.js` and `frontend/src/routes/profiles.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T059 [US2] M2 / MR / after T058 / FR-1.3 / Bind company form and logo picker with size hints and replacement errors in `frontend/src/pages/CompanyProfile.jsx`. Check: Save without optional fields then replace logo.
- [X] T060 [US2] M2 / MR / after T059 / FR-1.4 / Bind profile, completeness cues and resume replacement to dashboard in `frontend/src/pages/CandidateProfile.jsx`. Check: Reload saved fields and verify EC-04.
- [X] T061 [US2] M2 / Shared / after T060 / FR-1.3 FR-1.4 / Run story tests. Manually edit both profiles with optional fields absent and replace valid and invalid uploads in `docs/verification/US2.md`. Verify AC-1.3 AC-1.4 with actual UI and Postman outcomes.
- [X] T062 [US2] M2 / Shared / after T061 / FR-1.3 FR-1.4 / Run gate G2 and record registration, access revocation and profile uploads in `docs/verification/M2.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Phase 5: User Story 3 - Publish and manage vacancies (Priority: P1) - M3


**Goal and independent test** - Publish all four types, verify counts, reject foreign edits and archive one posting. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 3

- [X] T063 [P] [US3] M3 / Shared / after T062 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 AC-2.1 AC-2.2 AC-2.3 AC-2.5 / Prepare HTTP contract cases for `GET /categories`, `GET /employer/jobs`, `GET /employer/jobs/{id}`, `POST /employer/jobs`, `PUT /employer/jobs/{id}`, `POST /employer/jobs/{id}/close`, `DELETE /employer/jobs/{id}` in `backend/JobBoard.Tests/Integration/JobManagementContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T064 [P] [US3] M3 / Shared / after T062 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 AC-2.1 AC-2.2 AC-2.3 AC-2.5 / Prepare RTL cases for UI11 `/employer`, UI13 `/employer/jobs`, UI14 `/employer/jobs/new or /employer/jobs/:id/edit` in `frontend/tests/JobManagement.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T065 [P] [US3] M3 / Shared / after T062 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 AC-2.1 AC-2.2 AC-2.3 AC-2.5 / Prepare xUnit rule cases to publish all four types, verify counts, reject foreign edits and archive one posting in `backend/JobBoard.Tests/Unit/JobManagementRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 3

- [X] T066 [US3] M3 / AM / after T063+T064+T065 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 / Define strict DTOs, validation bindings, test doubles and service interfaces for 7 contract operations in `backend/JobBoard.Api/DTOs/JobManagementContracts.cs` and `backend/JobBoard.Api/Interfaces/IJobManagementService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T067 [US3] M3 / AM / after T066 / FR-2.1 / Return all normalized seeded categories as unpaginated Category[] in `backend/JobBoard.Api/Controllers/CategoriesController.cs`. Check: Verify distinct items, no paging envelope and [] for an empty catalog.
- [X] T068 [US3] M3 / AM / after T067 / FR-2.1 / Validate mandatory company, category, type, skills, PKR monthly bounds and Karachi dates in `backend/JobBoard.Api/Validation/JobTerms.cs`. Verify EC-01, EC-11 and EC-12 including zero.
- [X] T069 [US3] M3 / AM / after T068 / FR-2.1 FR-2.3 / Centralize active employer, Open state and exclusive UTC cutoff at next Karachi midnight in `backend/JobBoard.Api/Services/Availability.cs`. Verify EC-13 frozen-clock boundary.
- [X] T070 [US3] M3 / AM / after T069 / FR-2.1 FR-2.5 / Create under authenticated company and preserve postedAt on owner edits with version checks in `backend/JobBoard.Api/Services/Publishing.cs`. Check: Foreign and stale edits leave row intact.
- [X] T071 [US3] M3 / AM / after T070 / FR-2.2 / Project paged owned jobs and distinct applicant totals including withdrawals in `backend/JobBoard.Api/Services/ManagedJobs.cs`. Check: Two submissions and one save count as two.
- [X] T072 [US3] M3 / AM / after T071 / FR-2.3 FR-2.5 / Close open postings and soft-delete with retained history under owner lock in `backend/JobBoard.Api/Services/JobLifecycle.cs`. Verify BR-05 no history mutation.
- [X] T073 [US3] M3 / AM / after T072 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 / Expose list, detail, create, edit, close and delete using strict DTOs and If-Match in `backend/JobBoard.Api/Controllers/EmployerJobsController.cs`. Check: Reject foreign IDs, missing version and stale state.
- [X] T074 [US3] M3 / AM / after T073 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/jobManagement.js` and `frontend/src/hooks/useJobManagement.js` and `frontend/src/routes/jobManagement.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T075 [US3] M3 / AM / after T074 / FR-2.1 FR-2.3 / Build shared create/edit page with categories, deadline and monthly salary fields in `frontend/src/pages/JobEditor.jsx`. Check: Round-trip all four types.
- [X] T076 [US3] M3 / AM / after T075 / FR-2.2 FR-2.3 / Wire employer dashboard counts, ownership list and close/delete dialogs in `frontend/src/pages/ManageJobs.jsx`. Check: Refresh after confirmation or conflict.
- [X] T077 [US3] M3 / Shared / after T076 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 / Run story tests. Manually publish all four types, verify counts, reject foreign edits and archive one posting in `docs/verification/US3.md`. Verify AC-2.1 AC-2.2 AC-2.3 AC-2.5 with actual UI and Postman outcomes.
- [X] T078 [US3] M3 / Shared / after T077 / FR-2.1 FR-2.2 FR-2.3 FR-2.5 / Run gate G3 and record owned CRUD, deadlines and archived history in `docs/verification/M3.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Phase 6: User Story 4 - Discover suitable openings (Priority: P1) - M4


**Goal and independent test** - Browse 25 matches anonymously, verify all filters and stable 12/12/1 pages. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 4

- [X] T079 [P] [US4] M4 / Shared / after T078 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 AC-2.4 AC-3.1 AC-3.2 AC-3.3 AC-3.4 AC-3.5 AC-3.6 / Prepare HTTP contract cases for `GET /jobs`, `GET /jobs/{id}` in `backend/JobBoard.Tests/Integration/JobDiscoveryContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T080 [P] [US4] M4 / Shared / after T078 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 AC-2.4 AC-3.1 AC-3.2 AC-3.3 AC-3.4 AC-3.5 AC-3.6 / Prepare RTL cases for UI1 `/`, UI2 `/jobs`, UI3 `/jobs/:id` in `frontend/tests/JobDiscovery.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T081 [P] [US4] M4 / Shared / after T078 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 AC-2.4 AC-3.1 AC-3.2 AC-3.3 AC-3.4 AC-3.5 AC-3.6 / Prepare xUnit rule cases to browse 25 matches anonymously, verify all filters and stable 12/12/1 pages in `backend/JobBoard.Tests/Unit/JobDiscoveryRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 4

- [X] T082 [US4] M4 / MB / after T079+T080+T081 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 / Define strict DTOs, validation bindings, test doubles and service interfaces for 2 contract operations in `backend/JobBoard.Api/DTOs/JobDiscoveryContracts.cs` and `backend/JobBoard.Api/Interfaces/IJobDiscoveryService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T083 [US4] M4 / MB / after T082 / FR-3.1 FR-3.6 / Start active-only query with escaped ILIKE substring over title, company and description in `backend/JobBoard.Api/Services/Search.cs`. Check: Match mixed case and literal wildcard text.
- [X] T084 [US4] M4 / MB / after T083 / FR-3.2 FR-3.5 / Compose exact category, location, type, inclusive salary overlap and Karachi posted-day bounds in `backend/JobBoard.Api/Services/Filters.cs`. Check: Joint matches only, reject inverted ranges.
- [X] T085 [US4] M4 / MB / after T084 / FR-3.3 FR-3.4 / Project AsNoTracking count and page consistently with SQL sorting by newest, maximum salary descending or earliest deadline then UUID in `backend/JobBoard.Api/Services/Paging.cs`. Verify 12 default, cap 100, clamp last page, no full table materialization.
- [X] T086 [US4] M4 / MB / after T085 / FR-2.4 FR-3.6 / Expose public listing and open-only detail projections in `backend/JobBoard.Api/Controllers/PublicJobsController.cs`. Check: Hidden detail returns 404.
- [X] T087 [US4] M4 / MB / after T086 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/jobDiscovery.js` and `frontend/src/hooks/useJobDiscovery.js` and `frontend/src/routes/jobDiscovery.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T088 [US4] M4 / MB / after T087 / FR-2.4 / Build keyword entry, recent responsive cards and public job details with company and deadline in `frontend/src/pages/Home.jsx`. Check: Visitors can navigate without signing in.
- [X] T089 [US4] M4 / MB / after T088 / FR-3.1 FR-3.2 FR-3.5 / Implement URL filters, mobile drawer, clear preserving keyword and reset page in `frontend/src/components/SearchPanel.jsx`. Check: Keyboard navigation and combined filters work.
- [X] T090 [US4] M4 / MB / after T089 / FR-3.3 FR-3.4 FR-3.6 / Bind sorts, paging, cancellation, cards, retry and empty states in `frontend/src/pages/JobListings.jsx`. Verify EC-02 and stable 12/12/1 traversal.
- [X] T091 [US4] M4 / Shared / after T090 / FR-3.1 FR-3.4 / Capture M4 discovery baseline per verification.md on at least 1,000 synthetic jobs in `docs/verification/search.md`. Preserve seed, checksum, query plans, clock and conditions. Verify the SC-05 timing target across 100 trials per group.
- [X] T092 [US4] M4 / Shared / after T091 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 / Run story tests. Manually browse 25 matches anonymously, verify all filters and stable 12/12/1 pages in `docs/verification/US4.md`. Verify AC-2.4 AC-3.1 AC-3.2 AC-3.3 AC-3.4 AC-3.5 AC-3.6 with actual UI and Postman outcomes.
- [X] T093 [US4] M4 / Shared / after T092 / FR-2.4 FR-3.1 FR-3.2 FR-3.3 FR-3.4 FR-3.5 FR-3.6 / Run gate G4 and record anonymous search, paging and query timing in `docs/verification/M4.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Phase 7: User Story 5 - Apply and track progress (Priority: P1) - M5


**Goal and independent test** - Apply twice to a seeded posting, track one submission and withdraw Pending. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 5

- [X] T094 [P] [US5] M5 / Shared / after T093 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 AC-4.1 AC-4.2 AC-4.3 AC-4.4 AC-4.8 / Prepare HTTP contract cases for `POST /jobs/{id}/applications`, `GET /candidate/applications`, `POST /candidate/applications/{id}/withdraw` in `backend/JobBoard.Tests/Integration/ApplicationsContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T095 [P] [US5] M5 / Shared / after T093 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 AC-4.1 AC-4.2 AC-4.3 AC-4.4 AC-4.8 / Prepare RTL cases for UI8 `/candidate/apply/:id`, UI9 `/candidate/applications` in `frontend/tests/Applications.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T096 [P] [US5] M5 / Shared / after T093 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 AC-4.1 AC-4.2 AC-4.3 AC-4.4 AC-4.8 / Prepare xUnit rule cases to apply twice to a seeded posting, track one submission and withdraw pending in `backend/JobBoard.Tests/Unit/ApplicationsRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 5

- [X] T097 [US5] M5 / SW / after T094+T095+T096 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 / Define strict DTOs, validation bindings, test doubles and service interfaces for 3 contract operations in `backend/JobBoard.Api/DTOs/ApplicationsContracts.cs` and `backend/JobBoard.Api/Interfaces/IApplicationsService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T098 [US5] M5 / SW / after T097 / FR-4.1 FR-4.8 / Require name, headline, skills, profile PDF and letter even with override, recheck availability under locks in `backend/JobBoard.Api/Validation/Application.cs`. Verify EC-04, EC-11 and EC-13.
- [X] T099 [US5] M5 / SW / after T098 / FR-4.1 / Copy profile or separate validated PDF to immutable private key and reuse T052 cleanup on rollback in `backend/JobBoard.Api/Services/ResumeSnapshot.cs`. Verify BR-09 profile replacement leaves submission bytes unchanged.
- [X] T100 [US5] M5 / SW / after T099 / FR-4.1 FR-4.2 / Insert Pending atomically with snapshot, handle unique conflict and retries in `backend/JobBoard.Api/Services/Apply.cs`. Verify 50 paired attempts yield one row each.
- [X] T101 [US5] M5 / SW / after T100 / FR-4.3 FR-4.4 / Project private history with AnonymousHistory for erased accounts and allow versioned Pending withdrawal only outside read-only state in `backend/JobBoard.Api/Services/CandidateHistory.cs`. Verify EC-16 no resubmission.
- [X] T102 [US5] M5 / SW / after T101 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 / Expose multipart apply, paged own history and versioned withdrawal in `backend/JobBoard.Api/Controllers/CandidateApplicationsController.cs`. Verify 201, 409, 428 and ownership responses.
- [X] T103 [US5] M5 / SW / after T102 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/applications.js` and `frontend/src/hooks/useApplications.js` and `frontend/src/routes/applications.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T104 [US5] M5 / SW / after T103 / FR-4.1 FR-4.8 / Bind job details to letter form with optional alternate resume and availability errors in `frontend/src/pages/Apply.jsx`. Verify EC-06 timeout links to history.
- [X] T105 [US5] M5 / SW / after T104 / FR-4.3 FR-4.4 / Connect dashboard and history with decision badges, withdrawal dialog and anonymous read-only rows in `frontend/src/pages/MyApplications.jsx`. Check: Refresh reflects latest state.
- [X] T106 [US5] M5 / Shared / after T105 / FR-4.1 FR-4.2 FR-4.3 FR-4.4 FR-4.8 / Run story tests. Submit letters to two jobs using the profile PDF and a distinct override respectively. Verify both confirmations and Pending entries, then check stored snapshot bytes after profile replacement using the integration fixture. Test duplicate rejection, unavailable jobs and withdrawal on separate fixtures. Record candidate-side AC-4.1 and AC-4.2, AC-4.3, AC-4.4 and AC-4.8 UI, Postman and fixture evidence in `docs/verification/US5.md`. Defer employer receipt to T118-T119.

## Phase 8: User Story 6 - Review applicants (Priority: P1) - M5


**Goal and independent test** - Review seeded applicants, compare decisions and deny another employer. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 6

- [X] T107 [P] [US6] M5 / Shared / after T106 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 AC-4.5 AC-4.6 AC-4.7 AC-4.9 / Prepare HTTP contract cases for `GET /employer/jobs/{id}/applications`, `GET /employer/applications`, `GET /employer/applications/{id}`, `PATCH /employer/applications/{id}`, `GET /applications/{id}/resume` in `backend/JobBoard.Tests/Integration/ApplicantReviewContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T108 [P] [US6] M5 / Shared / after T106 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 AC-4.5 AC-4.6 AC-4.7 AC-4.9 / Prepare RTL cases for UI15 `/employer/applicants`, UI16 `/employer/applicants/:id` in `frontend/tests/ApplicantReview.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T109 [P] [US6] M5 / Shared / after T106 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 AC-4.5 AC-4.6 AC-4.7 AC-4.9 / Prepare xUnit rule cases to review seeded applicants, compare decisions and deny another employer in `backend/JobBoard.Tests/Unit/ApplicantReviewRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 6

- [X] T110 [US6] M5 / SW / after T107+T108+T109 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 / Define strict DTOs, validation bindings, test doubles and service interfaces for 5 contract operations in `backend/JobBoard.Api/DTOs/ApplicantReviewContracts.cs` and `backend/JobBoard.Api/Interfaces/IApplicantReviewService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T111 [US6] M5 / SW / after T110 / FR-4.5 FR-4.6 FR-4.9 / Project employer-only ApplicantSummary rows for owned current and archived jobs and exact AnonymousHistory for erased parties in `backend/JobBoard.Api/Services/ApplicantReview.cs`. Verify foreign denial, no summary file links and no original identifiers in anonymous rows.
- [X] T112 [US6] M5 / SW / after T111 / FR-4.7 / Enforce Pending and Shortlisted reversibility, Hired, Rejected and Withdrawn finality with ordered locks and version checks in `backend/JobBoard.Api/Services/Decision.cs`. Verify EC-05 race has one winner and EC-08 matrix passes.
- [X] T113 [US6] M5 / SW / after T112 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 / Expose owned job list of applicants, all owned applications, detail and status PATCH in `backend/JobBoard.Api/Controllers/EmployerApplicationsController.cs`. Check: Foreign reads and changes denied.
- [X] T114 [US6] M5 / SW / after T113 / FR-4.6 FR-4.9 / Authorize retained snapshot only for submitter or reviewing owner with no-store attachment and nosniff in `backend/JobBoard.Api/Controllers/ApplicationResumeController.cs`. Check: Deny administrator and unrelated parties.
- [X] T115 [US6] M5 / SW / after T114 / FR-4.5 FR-4.6 FR-4.7 FR-4.9 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/applicantReview.js` and `frontend/src/hooks/useApplicantReview.js` and `frontend/src/routes/applicantReview.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T116 [US6] M5 / SW / after T115 / FR-4.5 / Link employer dashboard to job-filtered ApplicantSummary and anonymous read-only rows in `frontend/src/pages/Applicants.jsx`. Check: Deleted job history remains reachable.
- [X] T117 [US6] M5 / SW / after T116 / FR-4.6 FR-4.7 FR-4.9 / Render profile, letter, download and permitted status controls plus candidate history download in `frontend/src/pages/ApplicantDetails.jsx`. Check: Read-only actions hidden and stale updates refresh.
- [X] T118 [US6] M5 / Shared / after T117 / FR-4.1 FR-4.5 FR-4.6 FR-4.7 FR-4.9 / Run story tests. Replay both T106 submissions. Verify each owning employer receives the selected PDF byte-for-byte after profile replacement and an unrelated employer cannot download it. Record employer-side AC-4.1 and compare applicant decisions in `docs/verification/US6.md`. Verify AC-4.5 AC-4.6 AC-4.7 AC-4.9 with actual UI and Postman outcomes.
- [X] T119 [US6] M5 / Shared / after T118 / FR-4.1 FR-4.5 FR-4.6 FR-4.7 FR-4.9 / Run gate G5. Require T106 candidate evidence and T118 authorized receipt and denied-access evidence before closing AC-4.1. Record submission, review, download and concurrency results in `docs/verification/M5.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Phase 9: User Story 7 - Moderate users and listings (Priority: P1) - M6


**Goal and independent test** - Suspend and reinstate owners, moderate jobs and erase disposable accounts. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 7

- [X] T120 [P] [US7] M6 / Shared / after T119 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 AC-6.1 AC-6.2 AC-6.3 AC-6.4 AC-6.5 / Prepare HTTP contract cases for `GET /admin/users`, `POST /admin/users/{id}/suspend`, `POST /admin/users/{id}/reinstate`, `DELETE /admin/users/{id}`, `GET /admin/jobs`, `DELETE /admin/jobs/{id}` in `backend/JobBoard.Tests/Integration/ModerationContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T121 [P] [US7] M6 / Shared / after T119 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 AC-6.1 AC-6.2 AC-6.3 AC-6.4 AC-6.5 / Prepare RTL cases for UI17 `/admin`, UI18 `/admin/users`, UI19 `/admin/jobs` in `frontend/tests/Moderation.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T122 [P] [US7] M6 / Shared / after T119 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 AC-6.1 AC-6.2 AC-6.3 AC-6.4 AC-6.5 / Prepare xUnit rule cases to suspend and reinstate owners, moderate jobs and erase disposable accounts in `backend/JobBoard.Tests/Unit/ModerationRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 7

- [X] T123 [US7] M6 / MR / after T120+T121+T122 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 / Define strict DTOs, validation bindings, test doubles and service interfaces for 6 contract operations in `backend/JobBoard.Api/DTOs/ModerationContracts.cs` and `backend/JobBoard.Api/Interfaces/IModerationService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T124 [US7] M6 / MR / after T123 / FR-6.1 FR-6.2 / List current accounts without secrets and restrict mutations to candidates and employers in `backend/JobBoard.Api/Services/UserModeration.cs`. Check: Administrator targets refused.
- [X] T125 [US7] M6 / MR / after T124 / FR-6.2 FR-6.5 / Suspend and reinstate with session version changes, freeze history and mask postings in `backend/JobBoard.Api/Services/Suspension.cs`. Check: Old tokens stay rejected, EC-14 freezes writable Pending and restores only eligible jobs and actions using five independent records.
- [X] T126 [US7] M6 / MR / after T125 / FR-6.2 / Apply BR-06 field policy from data-model.md. Revoke immediately, scrub Identity dependents, profiles, letters and identifying terms, remove saved links and queue private files in `backend/JobBoard.Api/Services/AccountErasure.cs`. Verify EC-10 exact anonymous allowlist, denied former IDs and deleted-account sign-in refusal.
- [X] T127 [US7] M6 / MR / after T126 / FR-6.2 / Integrate T052 cleanup with account erasure in `backend/JobBoard.Api/Services/AccountErasure.cs`. Verify failed file removals are retried through restart, old links fail immediately and surviving profile resumes remain intact.
- [X] T128 [US7] M6 / MR / after T127 / FR-6.3 FR-6.4 / Inspect all employers and remove fake listings while retaining read-only history in `backend/JobBoard.Api/Services/JobModeration.cs`. Verify EC-09 blocked submissions and changes.
- [X] T129 [US7] M6 / MR / after T128 / FR-6.1 FR-6.2 FR-6.5 / Expose admin-only list, suspend, reinstate and delete operations in `backend/JobBoard.Api/Controllers/AdminUsersController.cs`. Verify 403 for admin targets and 409 illegal state.
- [X] T130 [US7] M6 / MR / after T129 / FR-6.3 FR-6.4 / Expose moderation listing and removal in `backend/JobBoard.Api/Controllers/AdminJobsController.cs`. Check: No application file privilege.
- [X] T131 [US7] M6 / MR / after T130 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/moderation.js` and `frontend/src/hooks/useModeration.js` and `frontend/src/routes/moderation.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T132 [US7] M6 / MR / after T131 / FR-6.1 FR-6.2 / Complete admin dashboard and user table with state-aware confirmations in `frontend/src/pages/AdminUsers.jsx`. Check: Reinstatement visible and admin actions disabled.
- [X] T133 [US7] M6 / MR / after T132 / FR-6.3 FR-6.4 / Build posting inspection and confirmed removal in `frontend/src/pages/AdminJobs.jsx`. Check: Public view loses removed posting.
- [X] T134 [US7] M6 / Shared / after T133 / FR-6.1 FR-6.2 FR-6.3 FR-6.4 FR-6.5 / Run story tests. Manually suspend and reinstate owners, moderate jobs and erase disposable accounts in `docs/verification/US7.md`. Verify AC-6.1 AC-6.2 AC-6.3 AC-6.4 AC-6.5 with actual UI and Postman outcomes.

## Phase 10: User Story 8 - Return to saved jobs (Priority: P2) - M6


**Goal and independent test** - Save twice, view privately and remove an unavailable job. Use isolated synthetic fixtures, including any upstream state, and run the matching verification.md rows.


### Tests for User Story 8

- [X] T135 [P] [US8] M6 / Shared / after T134 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 AC-5.1 AC-5.2 AC-5.3 AC-5.4 / Prepare HTTP contract cases for `PUT /candidate/saved/{jobId}`, `DELETE /candidate/saved/{jobId}`, `GET /candidate/saved` in `backend/JobBoard.Tests/Integration/SavedJobsContractTests.cs`. Verify success schemas, errors, roles, ownership and persisted effects on PostgreSQL.
- [X] T136 [P] [US8] M6 / Shared / after T134 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 AC-5.1 AC-5.2 AC-5.3 AC-5.4 / Prepare RTL cases for UI10 `/candidate/saved` in `frontend/tests/SavedJobs.test.jsx`. Verify accessible success, failure and recovery states.
- [X] T137 [P] [US8] M6 / Shared / after T134 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 AC-5.1 AC-5.2 AC-5.3 AC-5.4 / Prepare xUnit rule cases to save twice, view privately and remove an unavailable job in `backend/JobBoard.Tests/Unit/SavedJobsRulesTests.cs`. Verify positive and denied cases with deterministic fixtures.

### Implementation for User Story 8

- [X] T138 [US8] M6 / SW / after T135+T136+T137 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 / Define strict DTOs, validation bindings, test doubles and service interfaces for 3 contract operations in `backend/JobBoard.Api/DTOs/SavedJobsContracts.cs` and `backend/JobBoard.Api/Interfaces/ISavedJobsService.cs`. Bind case files to these contracts and verify wire names and nullable properties match contracts/api.md and reject extra fields.
- [X] T139 [US8] M6 / SW / after T138 / FR-5.1 FR-5.4 / Persist candidate-only open-job bookmarks with unique collision recovery in `backend/JobBoard.Api/Services/Save.cs`. Verify 50 concurrent pairs yield one each.
- [X] T140 [US8] M6 / SW / after T139 / FR-5.2 FR-5.3 / Page own entries and remove including unavailable jobs without altering applications in `backend/JobBoard.Api/Services/SavedList.cs`. Verify EC-03 unavailable label and removal.
- [X] T141 [US8] M6 / SW / after T140 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 / Expose idempotent PUT, DELETE and paged list in `backend/JobBoard.Api/Controllers/SavedJobsController.cs`. Verify 201 first, 200 existing, 204 removal.
- [X] T142 [US8] M6 / SW / after T141 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 / Wire contract-based Axios requests, hooks, links and route registration in `frontend/src/services/savedJobs.js` and `frontend/src/hooks/useSavedJobs.js` and `frontend/src/routes/savedJobs.jsx`. Verify requests match verbs, roles and error handling for this story.
- [X] T143 [US8] M6 / SW / after T142 / FR-5.1 FR-5.4 / Connect candidate-only card and detail save controls in `frontend/src/components/SaveButton.jsx`. Check: Repeated clicks show one bookmark.
- [X] T144 [US8] M6 / SW / after T143 / FR-5.2 FR-5.3 / Connect candidate dashboard and dedicated saved list to removal and empty states in `frontend/src/pages/SavedJobs.jsx`. Check: Refresh retains only own entries.
- [X] T145 [US8] M6 / Shared / after T144 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 / Run story tests. Manually save twice, view privately and remove an unavailable job in `docs/verification/US8.md`. Verify AC-5.1 AC-5.2 AC-5.3 AC-5.4 with actual UI and Postman outcomes.
- [X] T146 [US8] M6 / Shared / after T145 / FR-5.1 FR-5.2 FR-5.3 FR-5.4 / Run gate G6 and record moderation, erasure, reinstatement and bookmarks in `docs/verification/M6.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Phase 11: Polish & Cross-Cutting Concerns - M7

- [X] T147 M7 / Shared / after T146 / Exercise registration, hiring and withdrawal using separate Pending, Shortlisted, Hired, Rejected and Withdrawn PostgreSQL records in `backend/JobBoard.Tests/Integration/WorkflowTests.cs`. Verify suspension freezes writable Pending, reinstatement restores only eligible actions, terminal states persist and history agrees with counts.
- [X] T148 M7 / Shared / after T147 / Run all 38 business HTTP operations against generated OpenAPI and compare schemas and errors in `backend/JobBoard.Tests/Integration/OpenApiTests.cs`. Check: No missing business operations or unexpected payloads.
- [X] T149 M7 / Shared / after T148 / Review role, ownership, revocation, inert input, CORS, CSP, HSTS, nosniff and referrer policy, rate limits and log redaction in `docs/verification/security.md`. Verify NFR-01 NFR-03 SC-04 ten trials, no disclosure.
- [X] T150 M7 / Shared / after T149 / Audit upload boundaries, replacement, erasure and failed cleanup recovery in `docs/verification/files.md`. Verify NFR-02 EC-15 against retained and erased bytes.
- [X] T151 M7 / Shared / after T150 / Repeat simultaneous save, apply and decision tests on separate PostgreSQL connections in `docs/verification/races.md`. Verify NFR-07 SC-03 all 50 pairs per operation and EC-05 pass.
- [ ] T152 M7 / Shared / after T151 / Refine consistent ink, ivory and teal tokens, card grid, mobile tables and badges in `frontend/src/assets/theme.css`. Check: No overflow at 360, 768 and 1440px.
- [ ] T153 M7 / Shared / after T152 / Audit keyboard focus, contrast, labels, dialogs, alerts and non-color states across 19 screens in `frontend/tests/Accessibility.test.jsx`. Verify NFR-05 complete keyboard journeys.
- [ ] T154 M7 / Shared / after T153 / Exercise loading skeletons, retries, empty lists, validation and timeout recovery in `frontend/tests/Feedback.test.jsx`. Verify NFR-06 preserve safe inputs and no false success.
- [ ] T155 M7 / Shared / after T154 / Run eight stories on current Chrome, Firefox and Edge at all three widths in `docs/verification/browsers.md`. Verify NFR-09 SC-05 record versions and all 72 combinations.
- [ ] T156 M7 / Shared / after T155 / Replay T091 unchanged on at least 1,000 seeded jobs for M7 release regression in `docs/verification/performance.md`. Verify NFR-04 SC-05 against the recorded baseline. Require 95 of 100 within three seconds separately for load, search, filter, sort and paging. Count failures as misses and document deltas.
- [ ] T157 M7 / Shared / after T156 / Observe ten first-time candidates and ten employers with supplied materials in `docs/verification/usability.md`. Verify SC-01 nine within five minutes and eight clarity ratings >=4, SC-02 nine publications within three minutes.
- [ ] T158 M7 / Shared / after T157 / Export sanitized Postman collection with local variable instructions and assertions in `docs/postman/JobBoard.postman_collection.json`. Check: Replay quickstart steps 1-7 and verify no tokens exported.
- [ ] T159 M7 / Shared / after T158 / Refresh API examples and database ERD with migration and deletion semantics in `docs/api.md` and `docs/database.md`. Check: Diff against OpenAPI and migrated PostgreSQL.
- [ ] T160 M7 / Shared / after T159 / Complete installation, execution, troubleshooting, testing and architectural rationale in `README.md`. Check: Fresh checkout walkthrough reproduces both builds.
- [ ] T161 M7 / Shared / after T160 / Prepare deployment checklist for TLS, origins, secrets, disabled seeding, private storage, migration backup and rollback in `docs/deployment.md`. Check: Review production settings without deploying.
- [ ] T162 M7 / Shared / after T161 / Rehearse four-person demonstration with synthetic fixtures and recovery plan in `docs/demo.md`. Check: All roles demonstrated and real contributions credited.
- [ ] T163 M7 / Shared / after T162 / Audit requirement, test, evidence and authorship links against verification.md in `docs/verification/traceability.md`. Verify NFR-08 SC-06 no missing outcomes, sensitive files or fabricated attribution.
- [ ] T164 M7 / Shared / after T163 / Run gate G7 and record all eight journeys, NFR evidence and release readiness in `docs/verification/M7.md`. Verify both builds, both suites, PostgreSQL, contract and manual evidence pass before signing off.

## Dependencies & Execution Order

### Phase dependencies and suggested commit checkpoints

| Milestone | Tasks | Gate | Suggested commit subject after review |
|---|---|---|---|
| M1 | 33 | T033 | build: establish locked toolchain and isolated PostgreSQL |
| M2 | 29 | T062 | feat: secure accounts and profiles |
| M3 | 16 | T078 | feat: manage employer vacancies |
| M4 | 15 | T093 | feat: discover active jobs |
| M5 | 26 | T119 | feat: submit and review applications |
| M6 | 27 | T146 | feat: manage bookmarks and moderation |
| M7 | 18 | T164 | docs: verify release and demonstration |

### User story dependencies

Approval -> M1 -> M2 (US1 then US2) -> M3 (US3) -> M4 (US4) -> M5 (US5 then US6) -> M6 (US7 and US8) -> M7. US8 needs discovery and authentication independently of admin behavior. Stage it after US7 to respect priority and test against moderated fixtures. Use seeded applications to test M3 counts before M5. Use server-side test fixtures for suspension until M6.

### Within each user story

Independent case definitions -> interfaces and test doubles -> executable tests as dependencies become available -> services -> endpoints -> client integration -> isolated acceptance replay. Apply the shared M1 model to the relevant story. Test database-specific rules on PostgreSQL. Use approved routes and fields exactly as documented, including strong ETags, private downloads and Problem Details.

### Parallel opportunities

Each row is one parallel example. After the predecessor, divide HTTP, component and domain tests across separate files. Join all three before feature implementation. Coordinate shared lockfiles, migrations and router changes sequentially.

| Story | After | Concurrent tasks |
|---|---|---|
| US1 | T033 | T034, T035, T036 |
| US2 | T047 | T048, T049, T050 |
| US3 | T062 | T063, T064, T065 |
| US4 | T078 | T079, T080, T081 |
| US5 | T093 | T094, T095, T096 |
| US6 | T106 | T107, T108, T109 |
| US7 | T119 | T120, T121, T122 |
| US8 | T134 | T135, T136, T137 |

## Implementation Strategy

### MVP first

Deliver US1 as the first internal sign-in demonstration using seeded identities. Finish US2 for the M2 gate. M5 is the first end-to-end hiring demonstration. All seven milestones remain required.

### Incremental delivery and ownership

Use feature branches and small task-linked commits. Append actual task IDs to commit subjects. Review staged paths and exclude credentials, generated builds and private data. Never credit unperformed work. Shared 89, MR 28, AM 11, MB 9, SW 27. Counts measure assignments, not effort.

### Requirements traceability

| Story | Tasks | FR and matching AC suffixes | HTTP operations | UI numbers in frontend contract |
|---|---|---|---|---|
| US1 | 14 | 1.1, 1.2, 1.5 | 4 | 4, 5, 6, 11, 17 |
| US2 | 15 | 1.3, 1.4 | 8 | 7, 12 |
| US3 | 16 | 2.1-2.3, 2.5 | 7 | 11, 13, 14 |
| US4 | 15 | 2.4, 3.1-3.6 | 2 | 1, 2, 3 |
| US5 | 13 | 4.1-4.4, 4.8 | 3 | 8, 9 |
| US6 | 13 | 4.5-4.7, 4.9 | 5 | 15, 16 |
| US7 | 15 | 6.1-6.5 | 6 | 17, 18, 19 |
| US8 | 12 | 5.1-5.4 | 3 | 10 |

164 tasks including 51 outside story phases. Coverage targets are 34 FR/AC pairs, 38 distinct HTTP operations, 19 screens and seven domain entities. ApplicationUser supports US1 and US7. CompanyProfile and CandidateProfile support US2 onward. JobCategory and Job serve US3 and US4. JobApplication serves US5-US7. SavedJob serves US8.

- BR-01 and EC-07 apply to all role checks. BR-02 and BR-07 govern US3-US5. BR-03 and BR-04 govern US5-US6. BR-05, BR-06 and BR-08 govern US3, US5-US7. BR-09 governs US2, US5 and US7.
- EC-01 and EC-11-13 cover posting, eligibility, discovery and submission. EC-02-03 cover discovery and bookmarks. EC-04-06, EC-08, EC-15 and EC-16 cover files, races, recovery and terminal decisions. EC-09-10 and EC-14 cover moderation and history.
- M7 consolidates NFR-01 through NFR-09 and SC-01 through SC-06. Keep all acceptance evidence linked to [verification.md](verification.md).

### Suggested small commit checkpoints

Use these as boundaries when coherent changes and tests are ready. Include actual task IDs, split by contributor where needed and never invent authorship or commit evidence.

| Milestone | Suggested independent subjects |
|---|---|
| M1 | T008-T009 isolate local PostgreSQL bootstrap  /  T011-T015 lock dependencies  /  T029-T030 verify readiness |
| M2 | T038-T042 enforce revocable sessions  /  T052-T053 validate uploads and retry cleanup |
| M3 | T068-T069 validate terms and expiry  /  T075-T076 connect editor and management |
| M4 | T083-T086 project stable search results  /  T089-T090 synchronize filter navigation |
| M5 | T098-T100 snapshot application documents  /  T111-T114 authorize employer review |
| M6 | T125-T127 enforce account erasure  /  T139-T141 prevent duplicate saves |
| M7 | T147-T151 verify integration boundaries  /  T159-T160 update reference documentation |
