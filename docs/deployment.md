# T161 · Deployment checklist

Preparation only. No public deployment or production migration was performed.

1. Build the reviewed commit with locked dependencies. Publish the API with `dotnet publish backend/JobBoard.Api -c Release`. Build Vite with VITE_API_BASE_URL set to the public HTTPS origin plus /api/v1. Serve frontend/dist with history fallback, excluding /api and /health.
2. Terminate TLS at the application or a trusted proxy with HTTPS upstream. Use the same origin, enforce frontend/public/_headers including CSP, and verify HSTS, nosniff and no-referrer at the external boundary. Never enable permissive CORS.
3. Set ASPNETCORE_ENVIRONMENT=Production and Cors__AllowedOrigins__0 to the exact HTTPS origin. Supply ConnectionStrings__JobBoard and Jwt__SigningKey via a secret manager, with separate Jwt__Issuer and Jwt__Audience. Set Seed__Enabled=false, omit seed inputs and local CLI switches. Swagger is development only. Provision administrators through a restricted operator process.
4. Mount persistent Storage__Root outside all served directories. Restrict access to the API identity. Back up PostgreSQL and private storage consistently, restrict backup access and test restoring in isolation. Ensure pg_trgm is provisioned. Budget database connections across replicas.
5. Stop writes, verify the target and current migration, review the generated EF migration SQL and apply only with a migration identity. Resume with a least-privilege runtime role. Verify /health/ready, authentication, uploads, role boundaries and job discovery.
6. On failure stop traffic, restore the previous release and compatible configuration. Restore the matched backup if the schema is incompatible. Recheck erased records and pending removals before serving traffic. Record release ID, timings and owner. Keep production data out of local verification.

## P2 private PDF deployment

The existing local mode remains available before cutover. Configure both Resume__Url and Resume__Identity together to enable private storage. Never clear those settings in response to an outage. Once switched, an unavailable service must surface an error and pending deletes must survive. Do not run local and remote cleanup against the same database.

Use a fresh PowerShell session for the service, without loading API secrets. For an isolated synthetic environment, create an empty, owner-only directory outside the checkout. The init command creates unpassworded PFXs for local evaluation only. Restrict Windows ACLs before running it. The host operator owns the parent. Give each runtime access only to its own subdirectory.

```powershell
$homeP2 = Join-Path $env:LOCALAPPDATA 'JobBoard-P2-synthetic'
New-Item -ItemType Directory -Path $homeP2 -ErrorAction Stop
dotnet run --project backend/JobBoard.ResumeService -- init $homeP2
$env:ResumeHome = Join-Path $homeP2 server
dotnet run --project backend/JobBoard.ResumeService --no-launch-profile
```

On restart use just the path assignments and last command. In a second terminal use only a separate migrated synthetic development database or an explicitly approved cutover. Never attach an empty service to a populated database. The automated [demo](pndc/P2.md) handles isolation automatically.

```powershell
. ./scripts/Use-Local.ps1
$homeP2 = Join-Path $env:LOCALAPPDATA 'JobBoard-P2-synthetic'
$env:Storage__Root = Join-Path $homeP2 logos
$env:Resume__Url = 'https://127.0.0.1:7443/'
$env:Resume__Identity = Join-Path $homeP2 client
dotnet run --project backend/JobBoard.Api -c Release --no-launch-profile -- --urls https://localhost:7143
```

### Cutover and rollback

Stop writes and cleanup. Keep a protected matched database and file backup. Inventory CandidateProfile and JobApplication keys, pending removals and unrelated objects separately. Prepare an external restricted manifest with one live lowercase PDF key per line. Exclude logos, erased and pending objects. Keep originals read-only. Use the temporary import identity only on the isolated migration host.

```powershell
dotnet run --project backend/JobBoard.ResumeService -- import https://127.0.0.1:7443/ "$homeP2/import" $sourceDirectory $manifestPath
```

Every run checks all unique entries, including previously verified entries. The adjacent .verified journal records successful comparisons and may contain repeats. Resolve any missing input, 409 or failed byte comparison before proceeding. Reconcile distinct verified keys against database references and destination inventory. Verify owners, denials, snapshots and existing logo location. Revoke importer access by replacing its server pin with an unused certificate and restarting. Require explicit cutover approval before switching. Never delete originals automatically. Keep pending legacy deletions separately tracked until authorized disposition.

Before reopening writes, rollback by restoring the original API settings, database and matching original storage and testing readback. After writes, freeze and reconcile the latest changes and erasures first. Never restore stale references. Keys and counters belong to one writer and one volume. Stop the service to rotate with `dotnet run --project backend/JobBoard.ResumeService -- rotate "$homeP2/server" 2` using an unused positive version. Retain every needed read key. After restoring a backup or any counter uncertainty rotate before accepting writes. Never clone a key with an independent counter. Provision new certificate pairs and exchange pins before the 30-day demo certificates expire.

### Optional Docker overlay

Use only an isolated Compose project with a migrated synthetic db, existing local settings and dedicated home initialized above. Stop standalone processes first. Provide a trusted localhost TLS file at tls/api.pfx under that home, separate from internal certificates. Restrict access. Use existing logos for an approved migration. No resume port is published.

```powershell
. ./scripts/Use-Local.ps1
$env:P2_HOME = Join-Path $env:LOCALAPPDATA 'JobBoard-P2-synthetic'
dotnet publish backend/JobBoard.Api -c Release -o backend/JobBoard.Api/bin/container
dotnet publish backend/JobBoard.ResumeService -c Release -o backend/JobBoard.ResumeService/bin/container
docker compose -f compose.yaml -f compose.p2.yaml config --quiet
docker compose -f compose.yaml -f compose.p2.yaml up -d resume api
docker compose -f compose.yaml -f compose.p2.yaml stop api resume
```
