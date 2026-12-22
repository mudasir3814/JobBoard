# Job Board

M3 adds employer job management, categories, accounts, protected workspaces and profiles to the responsive shell, ASP.NET Core API and PostgreSQL schema. Public job discovery belongs to a later milestone.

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

After the connection checks pass, apply the committed migration. The API's explicit local migration mode checks jobboard_dev. Tests independently check jobboard_test on the connection used for writes. No automatic migrations on normal API startup. Run the dedicated migration case before the first full test run. Synthetic non-login fixture rows roll back after each case.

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

See [G2 verification](docs/verification/M2.md), [authentication](docs/verification/US1.md), [profile checks](docs/verification/US2.md) and [profile repair](docs/profile-repair.md).

## Employer job management

Run the development provisioning command above once after updating to M3. It also adds six reference categories, skips existing normalized names and leaves existing postings intact. Restart any previously running API to load the new endpoints. No additional migration is required.

Sign in as an Employer, complete the company name, description and location, then open Manage jobs at /employer/jobs. Use Create job to publish. Monthly salary is in PKR. A job expires at the start of the day after its deadline in Asia/Karachi. Closed and expired jobs stay in the list. Delete archives a posting and keeps existing application relationships. See [US3 walkthrough](docs/verification/US3.md) and [G3 results](docs/verification/M3.md).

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

Open [the shell](https://localhost:5173), [Swagger](https://localhost:7043/swagger/index.html) or [readiness](https://localhost:7043/health/ready). Development Swagger exposes readiness and the [account, profile and job management APIs](specs/001-job-board/contracts/api.md). Vite uses the ignored localhost key. Only the public API base is passed through VITE_ settings. For production use a same-origin HTTPS host, build without the development VITE_API_BASE_URL and configure the host to send the headers in frontend/public/_headers.

## Manual checks and shutdown

1. In Postman GET https://localhost:7043/health/ready without credentials. Expect 200 and {"ready":true}. Inspect /swagger/v1/swagger.json.
2. Navigate to Service status with Tab. Activate Check again. Expect Connected. Stop the API using Ctrl+C and retry. Expect Unavailable and an actionable Retry button. Restart the API and retry again.
3. Verify the layout at 360px and desktop width. If localhost TLS fails, confirm the certificate is trusted and matches the exported key. For readiness 503, check Compose status, role isolation and applied migration history. Do not reset data.
4. Press Ctrl+C in each application terminal. In the configured terminal run `docker compose stop db`. This preserves data.

See [M1 evidence](docs/verification/M1.md) and [schema checks](docs/verification/schema.md).
