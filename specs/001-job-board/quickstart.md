# Local validation guide

Future PowerShell commands from the repository root after the corresponding implementation tasks. No application exists as part of this plan. Use [version baseline](research.md), Git, Postman and a trusted local HTTPS certificate. M1 must provide the solution backend/JobBoard.slnx, tool manifest, npm lockfile, scripts and configuration keys below.

## Prerequisites and reproducible checkout

For an existing checkout with committed locks run the following. During initial M1 setup use the bootstrap sequence below instead.

```powershell
docker version
docker compose version
dotnet --list-sdks
dotnet --list-runtimes
node --version
npm.cmd --version
psql --version
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore backend/JobBoard.slnx --locked-mode
npm.cmd --prefix frontend ci
```

Use the Compose sequence below. No application role may administer the cluster.

For M1 follow the [root README](../../README.md) in Windows PowerShell. Initialize .env once with scripts/Initialize-Local.ps1 and dot-source scripts/Use-Local.ps1 in each terminal. The scripts select project jobboard-m1, loopback 127.0.0.1:5432 and restricted roles jb_dev and jb_test. Keep generated credentials private. The settings below describe the full planned system. JWT, uploads and authenticated seed options are deferred until M2. Set local configuration in the API terminal. Angle brackets denote values supplied privately through environment or .NET user secrets. Never commit populated values. Only public configuration may have a VITE_ prefix.

```text
ASPNETCORE_ENVIRONMENT=Development
POSTGRES_USER=<local bootstrap role>
POSTGRES_PASSWORD=<private bootstrap password>
DEV_DB_USER=jb_dev
DEV_DB_PASSWORD=<local secret>
TEST_DB_USER=jb_test
TEST_DB_PASSWORD=<test secret>
ConnectionStrings__JobBoard=Host=127.0.0.1;Port=5432;Database=jobboard_dev;Username=jb_dev;Password=<local secret>
ConnectionStrings__Test=Host=127.0.0.1;Port=5432;Database=jobboard_test;Username=jb_test;Password=<test secret>
Jwt__Issuer=https://localhost:7043
Jwt__Audience=jobboard-client
Jwt__SigningKey=<random signing secret>
Cors__AllowedOrigins__0=https://localhost:5173
Storage__Root=<absolute private writable directory outside repository>
Seed__Enabled=false
Seed__JobCount=1000
Seed__Candidate__Email=<synthetic address>
Seed__Candidate__Password=<private value>
Seed__Employer__Email=<synthetic address>
Seed__Employer__Password=<private value>
Seed__Administrator__Email=<synthetic address>
Seed__Administrator__Password=<private value>
VITE_API_BASE_URL=https://localhost:7043/api/v1
```

Configure Vite with a locally trusted certificate and private key outside the repo. Permit only the exact UI origin, GET/POST/PUT/PATCH/DELETE and required preflights, Authorization, Content-Type and If-Match. Expose ETag. Never use credentialed cross-origin cookies. Verify a different origin receives no browser access grant.

## M1 bootstrap and Compose order

1. Verify the shell inventory, pin SDK 10 and Node 24, resolve exact stable package versions and a PostgreSQL 17 digest. Use ignored local secrets. Match the DEV and TEST values to their respective connection strings. Keep bootstrap credentials inside database provisioning.
2. Before first startup write infra/postgres/init.sh with LF endings. Mount it read-only at /docker-entrypoint-initdb.d/10-jobboard.sh in compose.yaml. Use a project-scoped named data volume, no external or fixed volume name, a health check and loopback-only port mapping. The script creates jobboard_dev and jobboard_test with distinct restricted owners, revokes PUBLIC connect and schema write grants, grants each role only its own access, enables pg_trgm in each and adds a test-only database marker outside EF-managed tables.
3. Validate first initialization with a new unique Compose project and unused port. Verify isolation by checking the actual mount and both connections, marker, extension and rejected cross-access. Do not operate on a populated volume. Stop the isolated project without volume removal. Never delete existing database volumes. For existing development data, stop and review missing provisioning rather than reinitializing.
4. Start local development only after the isolated check. Run from repository root using the Compose service name db and POSTGRES_PORT default 5432.

```powershell
docker compose config --quiet
$probe = "jobboard-probe-" + [guid]::NewGuid().ToString("N")
$env:POSTGRES_PORT = "55432" # verify free first
docker compose -p $probe up -d --wait db
docker compose -p $probe ps
./scripts/Check-Database.ps1 -Project $probe
# Verify isolated databases and grants before stopping the probe.
docker compose -p $probe stop db
$env:POSTGRES_PORT = "5432"
docker compose up -d --wait db
docker compose ps
```

5. For first project creation pin package references in each csproj, enable RestorePackagesWithLockFile and pin only local tools such as dotnet-ef in .config/dotnet-tools.json. Restore tools separately. After project and test references are defined run dotnet restore backend/JobBoard.slnx --use-lock-file. Pin all frontend runtime and development dependencies in frontend/package.json before npm.cmd --prefix frontend install. Review and commit each packages.lock.json and frontend/package-lock.json alongside their manifests. Repeat the locked checkout commands above and require no diff. Repeat lock generation intentionally for reviewed dependency changes only.

## Database and startup

During implementation only, the schema owner creates a named migration after a reviewed model change with `dotnet ef migrations add ChangeName --project backend/JobBoard.Api --output-dir Migrations`. Inspect generated SQL, unique indexes, RESTRICT paths and data preservation, then test upgrades on disposable PostgreSQL before applying. Other contributors apply committed migrations.

Before migration or test writes, use a shared fail-closed preflight. Resolve the actual endpoint, database and role from the effective connection and query current_database(), current_user and server port. Require the approved local Compose endpoint, matching role and exact database. For tests also require Testing environment, jobboard_test, the dedicated test role, the test-only marker and a distinct development target. Reject missing settings, production or development targets, and overrides before any test migration, seed or cleanup. Run the check on the same connection used for changes. Verify rejection via read-only probes and substitutes before positive tests. Never fall back to the development connection.

The following local migration mode targets verified development only. For test migrations use the guarded fixture from T025 with ConnectionStrings__Test, then reuse it in WebApplicationFactory. Record separate results and a no-op repeat for each.

```powershell
./scripts/Check-Database.ps1
dotnet test backend/JobBoard.slnx --filter FullyQualifiedName~TargetTests
dotnet run --project backend/JobBoard.Api --no-launch-profile -- --migrate-local
dotnet test backend/JobBoard.slnx --filter FullyQualifiedName~MigrationTests
dotnet run --project backend/JobBoard.Api --no-launch-profile -- --urls https://localhost:7043
```

In M1 run repeatable non-login synthetic rows only inside the isolated test fixture. No passwords, sessions, public registration or seeded administrator are required. From M2 enable Seed__Enabled=true only for deliberate local provisioning. Seed only when both Development and Seed:Enabled are set. Require explicit synthetic credentials. Provision roles and accounts via Identity, skip existing records without resetting passwords, create profiles, categories and deterministic sample postings including ties and unavailable states. Confirm at least 1,000 records. Disable seeding after initialization. Outside Development require controlled operator provisioning of administrators. No public role elevation.

In a second terminal with the public API base set, run:

```powershell
npm.cmd --prefix frontend run dev -- --host localhost --port 5173 --strictPort
```

At https://localhost:5173, M1 verifies the foundation frontend shell (T031-T033). The functional public homepage with keyword search and recent jobs arrives in M4 (T088). Development Swagger is at https://localhost:7043/swagger.

## G1 independent smoke checks

GET /health/ready is infrastructure only, outside /api/v1 and the 38 business operations. Return 200 {"ready":true} when the configured database responds and schema is current, otherwise 503 {"ready":false} without diagnostics. Verify healthy and simulated unavailable states. Use test-host-only routes for validation errors, throttling and controlled exceptions. Assert redacted Problem Details for 400, 429 and 500. Never map these fault routes in normal hosts. Check Swagger availability in Development, production header policy, allowed and denied CORS, and a rendered client shell. No M2 credentials or business endpoints required.

## Required implementation checks

```powershell
dotnet build backend/JobBoard.slnx
dotnet test backend/JobBoard.slnx --no-build
npm.cmd --prefix frontend run build
npm.cmd --prefix frontend run test -- --run
```

Require successful exits and actual test discovery. Use the test-only database and isolated upload root. Keep tasks open for failed or skipped checks.

## Manual Postman and browser walkthrough (M2 onward, full run M7)

Import the generated OpenAPI document from /swagger/v1/swagger.json. Follow [payload definitions](contracts/api.md) relative to the API base. Use local unsynced variables for each token, ID and ETag. Repeat using [UI routes](contracts/frontend.md).

1. Register a second candidate and employer. Log in separately and call GET /auth/me. Expect matching roles. Reject public Administrator registration.
2. As employer save a company, then publish a full-time job with PKR 50,000-80,000 and tomorrow's Karachi deadline. Record id and version. Verify a different employer cannot edit it.
3. Browse anonymously using mixed-case fragments and minimum salary 80,000 then 80,001. Verify inclusion then exclusion. Traverse tied results and reset filters.
4. Save twice as candidate and verify one entry. Complete profile and upload a valid PDF. Apply with a letter and separate PDF. Expect 201 Pending and 409 on retry. Update profile resume and confirm original submission bytes remain unchanged.
5. Use five distinct candidate-job pairs for the same employer. Keep P Pending and S Shortlisted. Decide H as Hired and R as Rejected. Withdraw W from Pending and verify duplicate rejection. Use S to test stale withdrawal after shortlisting. Check foreign downloads are denied. Confirm P is writable before suspension.
6. Suspend the employer. Replay the old token, verify hidden jobs and a denied withdrawal on P despite its Pending state. Reinstate and sign in anew. Verify eligible P withdrawal now succeeds and S can return to Pending. H, R and W must stay terminal. Verify expired, closed and removed postings remain unavailable. Remove S's posting and verify frozen history. Delete a disposable account and check the exact anonymous projection and physical cleanup.
7. Log out and verify token replay fails. Complete [verification matrix](verification.md), recording expected and actual results separately. Never export populated environments or real applicant data.
