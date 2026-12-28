# Job Board

Job Board supports public job discovery, employer posting management and protected account workspaces. The React client talks to the ASP.NET Core API and PostgreSQL. Candidates can submit and track applications. Employers can review applicants and record hiring decisions. Candidates can save jobs from cards or details and manage them at `/candidate/saved`. Provisioned administrators use `/admin` for account and posting moderation. See [M6 verification](docs/verification/M6.md) for deletion and recovery checks. The API defaults to 32 pooled connections unless the database connection string specifies a maximum.

## Evaluation guide

The client uses reusable React forms and route guards for navigation. The API independently checks Identity roles, session versions, ownership and input before calling EF Core services. PostgreSQL enforces unique applications and bookmarks under concurrency. Private files stay outside the web root. See the [API and local Postman run](docs/api.md), [database](docs/database.md), [demonstration](docs/demo.md), [deployment checklist](docs/deployment.md) and [M7 status](docs/verification/M7.md).

## Prerequisites

Use Windows PowerShell from the repository root, Git, fnm, Node 24.24.0 with bundled npm, .NET SDK 10.0.405 and Docker Desktop with Linux containers and Compose. See [versions](docs/setup/versions.md). The SDK can be installed system-wide or under %LOCALAPPDATA%/JobBoard/dotnet10. Keep ports 5432, 5173 and 7043 free. Use the official Microsoft SDK archive with its published SHA-512 and the official Node distribution through fnm. If Node 24 is missing run `fnm install 24.24.0`.

## First setup

Review local scripts first. If script execution is blocked, use `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass` in that terminal only. Never commit .env, local certificates, browser data or logs. Keep the generated role names and local port unchanged. Do not regenerate passwords for an existing volume.

```powershell
if (!(Test-Path .env)) { ./scripts/Initialize-Local.ps1 }
./scripts/Initialize-Accounts.ps1
. ./scripts/Use-Local.ps1
dotnet --version
node -v
dotnet tool restore
dotnet restore backend/JobBoard.slnx --locked-mode
npm.cmd --prefix frontend ci
New-Item -ItemType Directory -Force .local | Out-Null
dotnet dev-certs https --trust
if (!(Test-Path .local/localhost.pem)) {
  dotnet dev-certs https --export-path .local/localhost.pem --format Pem --no-password
}
docker compose config --quiet
docker compose up -d --wait db
./scripts/Check-Database.ps1
```

The helper selects project jobboard-m1. On a new database volume Compose mounts the initialization script before startup. Its two restricted roles can only connect to their own application database. Both use pg_trgm. Only jobboard_test contains the protected marker. Stop on any failed check. For an isolated first-start probe see [quickstart](specs/001-job-board/quickstart.md). Never remove existing volumes to fix a configuration mismatch.

## Schema and tests

After the connection checks pass, apply the committed migration. The API's explicit local migration mode checks jobboard_dev. Tests independently check jobboard_test on the connection used for writes. No automatic migrations on normal API startup. Run the dedicated migration case before the first full test run. HTTP integration tests can retain synthetic fixture rows in the guarded test database. Never point them at development or production data.

```powershell
dotnet build backend/JobBoard.slnx
dotnet test backend/JobBoard.slnx --no-build --filter FullyQualifiedName~TargetTests
dotnet run --project backend/JobBoard.Api --no-build --no-launch-profile -- --migrate-local
dotnet test backend/JobBoard.slnx --no-build --filter FullyQualifiedName~MigrationTests
docker compose ps
dotnet test backend/JobBoard.slnx --no-build
npm.cmd --prefix frontend run build
npm.cmd --prefix frontend run test -- --run
```

Use [the model and ERD](specs/001-job-board/data-model.md) for Identity, account-erasure exceptions, salary checks, restricted relationships, unique pairs and indexes. Inspect migration SQL before schema changes. Never supply production targets. Use locked restores for normal work.

## Development accounts

After the migration, use the configured Development terminal. The initializer creates a random signing key and three synthetic logins under %LOCALAPPDATA%/JobBoard/accounts.json once. Keep that file private to the Windows user. Customize the Email and Password entries before first provisioning if needed. Never share it, log it or use production credentials. The local helper loads the settings into the current process. To provision accounts run

```powershell
. ./scripts/Use-Local.ps1
$env:Seed__Enabled = 'true'
try {
  dotnet run --project backend/JobBoard.Api --no-launch-profile -- --seed-development
} finally { $env:Seed__Enabled = 'false' }
```

Use a private editor to read the Candidate, Employer or Administrator entry and sign in at /login. Re-running checks existing roles and passwords without replacing them. Only this explicitly enabled local command provisions the administrator. A new Candidate starts with an empty profile. The demo Employer has a synthetic company. Ordinary employer registration starts without one.

Identity checks passwords with lockout. The 15-minute HS256 bearer token lives in React memory. Reload requires login. Sign-out invalidates all sessions through the account session version. Each protected call checks the current account, role and session version. Outside local setup configure Jwt__SigningKey (random base64, at least 32 decoded bytes), Jwt__Issuer, Jwt__Audience and Storage__Root through private server configuration. Use a dedicated, non-executable directory outside the checkout accessible only to the API identity. Local storage defaults to %LOCALAPPDATA%/JobBoard/files. Never share storage between databases. PdfPig and SkiaSharp parse uploads. The removal queue retries after replacements, on startup and every ten minutes. Unreferenced files have a one-hour grace period.

Public registration is limited to Candidate and Employer. The forms show the existing Identity password rules and field-specific validation feedback; the server policy and registration API contract are unchanged. See [P4 registration evidence](docs/pndc/P4.md).

See [G2 verification](docs/verification/M2.md), [authentication](docs/verification/US1.md), [profile checks](docs/verification/US2.md) and [profile repair](docs/profile-repair.md).

## Employer job management

Run the development provisioning command above once after updating to M3. It also adds six reference categories, skips existing normalized names and leaves existing postings intact. Restart any previously running API to load the new endpoints. No additional migration is required.

Sign in as an Employer, complete the company name, description and location, then open Manage jobs at /employer/jobs. Use Create job to publish. Monthly salary is in PKR. A job expires at the start of the day after its deadline in Asia/Karachi. Closed and expired jobs stay in the list. Delete archives a posting and keeps existing application relationships. See [US3 walkthrough](docs/verification/US3.md) and [G3 results](docs/verification/M3.md).

## Public job discovery

Browse /, /jobs or /jobs/{id} without an account. The search box matches fragments of titles, companies and descriptions. Location is a whole city name. Monthly PKR ranges overlap inclusively. Posted dates are inclusive in Pakistan Standard Time. Clear filters keeps the keyword. Remove it in the search box to return to all jobs.

GET /api/v1/jobs accepts q, categoryId, location, jobType, minSalary, maxSalary, postedFrom, postedTo, sort, page and pageSize. Dates use YYYY-MM-DD. Choose newest, salary or deadline for descending posting time, descending maximum salary or ascending deadline. All ties use ascending job ID. The default page size is 12 and the maximum is 100. GET /api/v1/jobs/{id} returns only open postings and gives 404 for unavailable jobs.

### Optional synthetic development dataset

After the database setup and account initialization, run this from the root. It uses six reserved synthetic employers and the local development employer password. Use only in a local demonstration database. Running the command again skips existing jobs. Normal startup and ordinary account seeding skip this dataset.

```powershell
. ./scripts/Use-Local.ps1
$env:Seed__Enabled = 'true'
try {
  dotnet run --project backend/JobBoard.Api --no-launch-profile -- --seed-development --seed-discovery
} finally { $env:Seed__Enabled = 'false' }
```

The fixture includes 1,024 initially open postings and four unavailable controls. The first run anchors dates at UTC midnight. Existing dates are retained, so availability changes naturally as the dataset ages. Search for Orbit to inspect a 25-job example with tied dates. See [the M4 walkthrough](docs/verification/US4.md), [performance measurements](docs/verification/search.md) and [G4 evidence](docs/verification/M4.md).

The P4 rehearsal has a separate `--seed-discovery-only` entry point for an already provisioned isolated P4 database. It requires the Development environment and explicit `Seed:Enabled` opt-in, validates the existing Employer role and all six categories, and does not run Identity provisioning. It is additive and idempotent, but the development database name is shared with other local setups: invoke it only through the verified P4 Compose database network after confirming the Compose project and database. Do not run it against the original development database or production. See [P4 deployment and seed evidence](docs/pndc/P4.md).

## Applying and reviewing

Use a fresh Employer and Candidate for a walkthrough so you can review both sides of the same application. As Employer save a complete company and publish three jobs with future deadlines. As Candidate save your full name, headline, skills and profile PDF. Education and experience are optional. Find each posting at /jobs and choose Apply now. Enter a cover letter, then select the profile PDF or a separate PDF up to 5,000,000 bytes. If a response is interrupted, check My applications before retrying.

Open /candidate/applications to check the outcome, download the submitted copy or withdraw a writable Pending application. Withdrawal is final. A second submission for the same job is blocked. As the owning Employer follow the applicant count in Manage jobs or use /employer/applicants for all postings, including archives. Select Review applicant to see professional information, the letter and the submitted PDF. Pending and Shortlisted can switch or become Hired or Rejected. Use separate records for each final outcome.

Each submission has a private independent snapshot. Keep storage and the database together when moving local deployments. The API locks the involved users in UUID order, then the candidate profile, job and affected application. The unique candidate-job index remains authoritative. For application changes supply the displayed version as a quoted If-Match header. Refresh after a conflict before confirming another change. The [API contract](specs/001-job-board/contracts/api.md), [candidate checks](docs/verification/US5.md), [employer checks](docs/verification/US6.md) and [G5 report](docs/verification/M5.md) describe the eight operations and expected outcomes.

## Run locally

Terminal 1, including subsequent restarts after setup:

```powershell
. ./scripts/Use-Local.ps1
docker compose up -d --wait db
./scripts/Check-Database.ps1
dotnet run --project backend/JobBoard.Api --no-launch-profile -- --urls https://localhost:7043
```

Terminal 2:

```powershell
. ./scripts/Use-Local.ps1
npm.cmd --prefix frontend run dev -- --host localhost --port 5173 --strictPort
```

Open [the shell](https://localhost:5173), [Swagger](https://localhost:7043/swagger/index.html) or [readiness](https://localhost:7043/health/ready). Development Swagger exposes readiness and the [account, profile, job, application, moderation and saved job APIs](specs/001-job-board/contracts/api.md). Vite uses the ignored localhost key. Only the public API base is passed through VITE_ settings. For production use a same-origin HTTPS host, build without the development VITE_API_BASE_URL and configure the host to send the headers in frontend/public/_headers.

## Troubleshooting

If restoring fails, confirm the pinned SDK, Node version, package feeds and lock files before retrying. Start each terminal from the repository root and load Use-Local.ps1. A 401 after refresh or reinstatement requires a fresh login. For a 409, reload the item before deciding again. A missing file requires checking the private storage mount and service permissions. If port 5432 is occupied, check the running Compose project before changing anything. Never remove a volume to resolve a setup error.

## Manual checks and shutdown

1. In Postman GET https://localhost:7043/health/ready without credentials. Expect 200 and {"ready":true}. Inspect /swagger/v1/swagger.json.
2. On the homepage expand Service status and activate Check again. Expect Connected. Stop the API and retry. Expect Unavailable and a Retry button. Restart the API and retry.
3. Verify the layout at 360px and desktop width. If localhost TLS fails, confirm the certificate is trusted and matches the exported key. For readiness 503, check Compose status, role isolation and applied migration history. Do not reset data.
4. Press Ctrl+C in each application terminal. In the configured terminal run `docker compose stop db`. This preserves data.

See [M1 evidence](docs/verification/M1.md) and [schema checks](docs/verification/schema.md).

## PNDC P1 job analytics

After local setup with a migrated development database running, use a fresh PowerShell terminal at the repository root.

```powershell
. ./scripts/Use-Local.ps1
$env:OutputPath='bin/P1Release/'
dotnet run --project backend/JobBoard.Api -c Release --no-launch-profile -- --analytics-demo
```

This Development-only command prints job counts and top skills per visible category, compares both algorithms on two synthetic datasets, then exits. Set Analytics__Workers to a positive integer to request fewer workers. The maximum is four or the available logical processor count, whichever is smaller. See [G1 evidence](docs/pndc/P1.md).

## PNDC P2 encrypted resume demonstration

With the local guarded PostgreSQL test database running and initialized, run from the repository root in PowerShell.

```powershell
. ./scripts/Use-Local.ps1
$env:OutputPath='bin/P2/'
dotnet test backend/JobBoard.slnx --filter FullyQualifiedName~ResumeServiceTests
```

The fixture starts both HTTPS executables on loopback with synthetic accounts, disposable identities and temporary PDF storage. [Evidence and viva guide](docs/pndc/P2.md) · [Independent startup, Docker and migration](docs/deployment.md). Existing installations remain in legacy local mode until explicitly switched. Legacy PDF bytes are unencrypted.

## PNDC P3 isolated demonstration

From a fresh PowerShell at the repository root with Docker Desktop, the existing local setup, EF tools and Node 24. The P3 file is standalone to avoid connecting to the original database. Use only the dedicated project name in the helper. Setup generates external local identities under %LOCALAPPDATA%/JobBoard-P3-Isolated. Keep that directory private.

```powershell
. ./scripts/Use-Local.ps1
foreach ($n in 'Api','ResumeService') {
    dotnet publish backend/JobBoard.$n -c Release -o backend/JobBoard.$n/bin/p3publish
    if ($LASTEXITCODE) { throw 'Publish failed' }
}
. ./scripts/Use-Pndc.ps1
dotnet ef migrations script --project backend/JobBoard.Api --configuration Release --output "$env:P3_HOME/schema.sql"
if ($LASTEXITCODE) { throw 'SQL generation failed' }
Invoke-PndcStack up -d --build --wait
Start-Sleep 20
node scripts/PndcTraffic.mjs
Start-Sleep 15
./scripts/Test-PndcTelemetry.ps1
```

Open [Jaeger](http://127.0.0.1:16686), [Prometheus](http://127.0.0.1:9090/targets), [Grafana](http://127.0.0.1:3000/d/pndc/job-board) and [local Mailpit](http://127.0.0.1:8025). Grafana login is admin. To paste the generated password locally use `Set-Clipboard -Value $env:P3_ADMIN` and clear your clipboard afterward. No external mail account is needed.

```powershell
node scripts/PndcTraffic.mjs --outage
Start-Sleep 100
./scripts/Test-PndcTelemetry.ps1 -CheckAlerts
Invoke-PndcStack stop
```

The outage command temporarily pauses the isolated resume container. If interrupted run `Invoke-PndcStack unpause resume`. Use `Invoke-PndcStack up -d --wait` to restart. Preserve the private directory and database volume together. [G3 results and viva notes](docs/pndc/P3.md).
