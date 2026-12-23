# T161 · Deployment checklist

Preparation only. No public deployment or production migration was performed.

1. Build the reviewed commit with locked dependencies. Publish the API with `dotnet publish backend/JobBoard.Api -c Release`. Build Vite with VITE_API_BASE_URL set to the public HTTPS origin plus /api/v1. Serve frontend/dist with history fallback, excluding /api and /health.
2. Terminate TLS at the application or a trusted proxy with HTTPS upstream. Use the same origin, enforce frontend/public/_headers including CSP, and verify HSTS, nosniff and no-referrer at the external boundary. Never enable permissive CORS.
3. Set ASPNETCORE_ENVIRONMENT=Production and Cors__AllowedOrigins__0 to the exact HTTPS origin. Supply ConnectionStrings__JobBoard and Jwt__SigningKey via a secret manager, with separate Jwt__Issuer and Jwt__Audience. Set Seed__Enabled=false, omit seed inputs and local CLI switches. Swagger is development only. Provision administrators through a restricted operator process.
4. Mount persistent Storage__Root outside all served directories. Restrict access to the API identity. Back up PostgreSQL and private storage consistently, restrict backup access and test restoring in isolation. Ensure pg_trgm is provisioned. Budget database connections across replicas.
5. Stop writes, verify the target and current migration, review the generated EF migration SQL and apply only with a migration identity. Resume with a least-privilege runtime role. Verify /health/ready, authentication, uploads, role boundaries and job discovery.
6. On failure stop traffic, restore the previous release and compatible configuration. Restore the matched backup if the schema is incompatible. Recheck erased records and pending removals before serving traffic. Record release ID, timings and owner. Keep production data out of local verification.
