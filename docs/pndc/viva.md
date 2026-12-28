# PNDC viva • Job Board

[Final measurements](P4.md) · [Source and test inventory](inventory.md) · [Traceability](../../specs/002-pndc-extension/traceability.md)

## Explain the system

```mermaid
flowchart LR
 subgraph Presentation
   UI[React / Vite]
 end
 subgraph Application
   API[JobBoard.Api • REST / Identity / JWT]
   RS[JobBoard.ResumeService • private HTTPS]
   API -->|mTLS and W3C traceparent| RS
   CLI[Development analytics] -->|detached projection| CPU[Sequential or up to 4 workers]
 end
 subgraph Persistence
   DB[(PostgreSQL)]
   PDF[(AES-256-GCM PDF volume)]
   Logo[(Logo files)]
 end
 UI -->|HTTPS| API
 API -->|EF Core / locks / constraints| DB
 DB -->|API development process| CLI
 API --> Logo
 RS --> PDF
 subgraph Local operations
   J[Jaeger]
   P[Prometheus]
   G[Grafana]
   M[Mailpit]
   G -->|PromQL| P
   G -->|SMTP| M
 end
 API -->|OTLP| J
 RS -->|OTLP| J
 P -->|private 9464| API
 P -->|private 9464| RS
```

1. The main C# API owns all 38 business operations. Identity checks passwords. JWT signature, role, active account, session version and ownership determine access. A valid employer token alone cannot read another employer's applicants.
2. Awaiting I/O lets other requests progress. Row locks serialize conflicting changes, unique indexes prevent duplicates, and stale versions return 409. Show the race tests in the inventory.
3. CPU parallelism splits an immutable job projection, merges local histograms, then ranks five skills per category. No EF context crosses worker boundaries. Four workers reduced 500,000 jobs from 243.941 to 81.646 ms (2.988×). For 1,000 jobs overhead made parallel slower (0.831×).
4. Only the private service handles encrypted PDFs in remote mode. Mutual TLS authenticates both processes. AES-GCM encrypts and authenticates each object. A durable counter reserves a nonce before use. A version selects the external key. Signed JWTs and password hashes serve different purposes.
5. Follow one upload from API server span to outbound client, resume server and pdf.store. Compare [actual spans](P4-trace.png). Prometheus measures requests, duration buckets and readiness. Grafana evaluates thresholds and sends firing and recovery emails to local Mailpit.

## Rehearsal commands

Run from repository root in Windows PowerShell with the [README](../../README.md) prerequisites, including the local TLS certificate, EF tools, Chrome, Edge, Node 24 and Docker Desktop. Use fresh terminals for each block. Never set remote storage on a live installation during this demo.

### Clean distributed role rehearsal

This uses a separate project, ports, synthetic credentials and external directory. Run Initialize-P4Accounts only on a fresh P4 volume. The smoke tools use disposable generated input. The browser and Newman clients use normal certificate validation. Before running them, verify and trust the P4 API's public certificate in the current Windows user's certificate store. Do not use certificate-validation bypasses. Internal mTLS remains enforced.

The P4 API certificate is generated at `$env:P3_HOME/tls/server/server.crt`; it is separate from the Resume Service identity and contains no private key. Its thumbprint is installation-specific and intentionally not recorded here. Inspect the current certificate's subject, validity, SAN and thumbprint, and compare it with the approved local value before trusting it. Import only the verified public certificate into the current user's Root store:

```powershell
$apiCertPath = Join-Path $env:P3_HOME 'tls/server/server.crt'
$apiCert = [System.Security.Cryptography.X509Certificates.X509Certificate2]::new($apiCertPath)
$approvedThumbprint = (Read-Host 'Enter the locally verified P4 API certificate thumbprint').Replace(' ','').ToUpperInvariant()
if ($apiCert.Thumbprint -ne $approvedThumbprint -or
    $apiCert.Subject -ne $apiCert.Issuer -or
    $apiCert.NotBefore -gt (Get-Date) -or $apiCert.NotAfter -le (Get-Date)) {
    throw 'P4 API certificate identity is not the reviewed certificate.'
}
if (!(Get-ChildItem Cert:\CurrentUser\Root | Where-Object Thumbprint -eq $apiCert.Thumbprint)) {
    & certutil.exe -user -addstore Root $apiCertPath
    if ($LASTEXITCODE -ne 0) { throw 'Unable to trust the reviewed P4 API certificate.' }
}
if (!(Get-ChildItem Cert:\CurrentUser\Root | Where-Object Thumbprint -eq $apiCert.Thumbprint)) {
    throw 'The P4 API certificate is not trusted by the current Windows user.'
}
```

Re-inspect and explicitly review a changed fingerprint rather than trusting a replacement automatically. Never commit the generated certificate or any private identity.

```powershell
. ./scripts/Use-Local.ps1
foreach ($n in 'Api','ResumeService') {
    dotnet publish backend/JobBoard.$n -c Release -o backend/JobBoard.$n/bin/p3publish
}
npm.cmd install --prefix .local/p4 --no-save --ignore-scripts newman@6 playwright-core
. ./scripts/Use-P4.ps1
Invoke-PndcStack up -d --build --wait
Initialize-P4Accounts
node --use-system-ca scripts/P4Postman.cjs
npm.cmd --prefix frontend run build -- --outDir ../.local/p4/site
foreach ($width in 360,768,1440) {
    Start-Sleep 65
    node --use-system-ca scripts/P4Browser.cjs msedge $width
}
```

Expect 81 requests, 98 assertions and 19 screens per viewport. A missing company initially returns 404. If throttled, wait for the next full minute before retry. Follow the [manual steps](P4.md) in a separate terminal with the P4 environment loaded and `npm.cmd --prefix frontend run dev -- --port 5373` after automation exits. Use an isolated browser profile configured to trust only the demo certificates. Retrieve the synthetic administrator identity from Seed__Administrator__Email and Seed__Administrator__Password in the P4 terminal. Do not save these in reports. Stop Vite with Ctrl+C.

The rehearsal stack exposes the API on 18443, Jaeger on 18686, Prometheus on 18990, Grafana on 18300 and Mailpit on 18025, all loopback. To repeat the measured container benchmark in the same P4 session:

```powershell
$db=Invoke-PndcStack ps -q db
$env:ConnectionStrings__JobBoard="Host=127.0.0.1;Database=jobboard_dev;Username=jb_dev;Password=$env:P3_RUNTIME"
$env:Jwt__SigningKey=$env:P3_JWT
docker run --rm --network "container:$db" -e ConnectionStrings__JobBoard -e Jwt__SigningKey -e Jwt__Issuer=isolated -e Jwt__Audience=isolated -e Cors__AllowedOrigins__0=https://localhost:5373 -e ASPNETCORE_ENVIRONMENT=Development -e Logging__LogLevel__Default=Warning jobboard-p4-rehearsal-api --analytics-demo
Invoke-PndcStack stop
```

Restart with `. ./scripts/Use-Local.ps1`, `. ./scripts/Use-P4.ps1` and `Invoke-PndcStack up -d --wait`. Do not repeat the seed.

### Observability and controlled outage

For initial provisioning follow [P3 startup](../../README.md#pndc-p3-isolated-demonstration). Use the original isolated P3 project for fault injection. Do not substitute P4 or a production host.

```powershell
. ./scripts/Use-Local.ps1
. ./scripts/Use-Pndc.ps1
Invoke-PndcStack up -d --wait
Start-Sleep 20
node scripts/PndcTraffic.mjs --outage
Start-Sleep 100
./scripts/Test-PndcTelemetry.ps1 -CheckAlerts
```

Inspect [Jaeger](http://127.0.0.1:16686), [targets](http://127.0.0.1:9090/targets), [dashboard](http://127.0.0.1:3000/d/pndc/job-board) and [local inbox](http://127.0.0.1:8025). Expect 28 failed reads, identical recovered bytes and three notification pairs. Grafana uses admin and the locally generated P3_ADMIN value. If interrupted during the pause use `Invoke-PndcStack unpause resume`. Stop with `Invoke-PndcStack stop`. Preserve volumes and matching external key directories. Traces and emails are transient.
