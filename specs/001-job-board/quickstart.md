# Local validation guide

Future PowerShell commands from the repository root after the corresponding implementation tasks. No application exists as part of this plan. Use [version baseline](research.md), Git, Postman and a trusted local HTTPS certificate. M1 must provide the solution backend/JobBoard.slnx, tool manifest, npm lockfile, scripts and configuration keys below.

## Prepare

```powershell
dotnet --list-sdks
dotnet --list-runtimes
node --version
npm.cmd --version
psql --version
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore backend/JobBoard.slnx
npm.cmd --prefix frontend ci
```

Have a local database owner create separate empty jobboard_dev and jobboard_test databases, enable pg_trgm in both and grant the development and test roles access only to their respective databases and schemas. No superuser runtime accounts. Test fixtures must refuse non-test targets.

Set local configuration in the API terminal. Angle brackets denote values supplied privately through environment or .NET user secrets. Never commit populated values. Only public configuration may have a VITE_ prefix.

```text
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__JobBoard=Host=localhost;Port=5432;Database=jobboard_dev;Username=<dev role>;Password=<local secret>
ConnectionStrings__Test=Host=localhost;Port=5432;Database=jobboard_test;Username=<test role>;Password=<test secret>
Jwt__Issuer=https://localhost:7043
Jwt__Audience=jobboard-client
Jwt__SigningKey=<random signing secret>
Cors__AllowedOrigins__0=https://localhost:5173
Storage__Root=<absolute private writable directory outside repository>
Seed__Enabled=true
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

## Database and startup

During implementation only, the schema owner creates a named migration after a reviewed model change with `dotnet ef migrations add ChangeName --project backend/JobBoard.Api --output-dir Migrations`. Inspect generated SQL, unique indexes, RESTRICT paths and data preservation, then test upgrades on disposable PostgreSQL before applying. Other contributors apply committed migrations.

```powershell
dotnet ef database update --project backend/JobBoard.Api
dotnet run --project backend/JobBoard.Api --no-launch-profile -- --urls https://localhost:7043
```

Seed only when both Development and Seed:Enabled are set. Require explicit synthetic credentials. Provision roles and accounts via Identity, skip existing records without resetting passwords, create profiles, categories and deterministic sample postings including ties and unavailable states. Confirm at least 1,000 records. Disable seeding after initialization. Outside Development require controlled operator provisioning of administrators. No public role elevation.

In a second terminal with the public API base set, run:

```powershell
npm.cmd --prefix frontend run dev -- --host localhost --port 5173 --strictPort
```

Expect the homepage on https://localhost:5173 and development Swagger at https://localhost:7043/swagger.

## Required implementation checks

```powershell
dotnet build backend/JobBoard.slnx
dotnet test backend/JobBoard.slnx --no-build
npm.cmd --prefix frontend run build
npm.cmd --prefix frontend run test -- --run
```

Require successful exits and actual test discovery. Use the test-only database and isolated upload root. Keep tasks open for failed or skipped checks.

## Manual Postman and browser walkthrough

Import the generated OpenAPI document from /swagger/v1/swagger.json. Follow [payload definitions](contracts/api.md) relative to the API base. Use local unsynced variables for each token, ID and ETag. Repeat using [UI routes](contracts/frontend.md).

1. Register a second candidate and employer. Log in separately and call GET /auth/me. Expect matching roles. Reject public Administrator registration.
2. As employer save a company, then publish a full-time job with PKR 50,000–80,000 and tomorrow's Karachi deadline. Record id and version. Verify a different employer cannot edit it.
3. Browse anonymously using mixed-case fragments and minimum salary 80,000 then 80,001. Verify inclusion then exclusion. Traverse tied results and reset filters.
4. Save twice as candidate and verify one entry. Complete profile and upload a valid PDF. Apply with a letter and separate PDF. Expect 201 Pending and 409 on retry. Update profile resume and confirm original submission bytes remain unchanged.
5. As owner shortlist with If-Match, refresh both views and reject stale withdrawal. Return to Pending and withdraw as candidate using the latest version. Verify no resubmission. Verify another employer cannot download the file.
6. Suspend the employer as administrator. Replay the earlier session, check hidden listings and read-only candidate history. Reinstate, sign in again and check only eligible jobs return. Remove the posting and confirm read-only history. Delete a disposable account and verify anonymization and cleanup.
7. Log out and verify token replay fails. Complete [verification matrix](verification.md), recording expected and actual results separately. Never export populated environments or real applicant data.
