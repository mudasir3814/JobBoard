# Job Board API

Development base `https://localhost:7043/api/v1`. See [interactive Swagger](https://localhost:7043/swagger/index.html), [wire contracts](../specs/001-job-board/contracts/api.md) and [collection](postman/JobBoard.postman_collection.json). Use HTTPS with Bearer authentication on protected routes. C, E and A identify the candidate, employer and administrator. P means public and U means a signed-in user. V requires a quoted item version in If-Match. MP means multipart form data.

```http
GET /api/v1/jobs?q=orbit&location=Lahore&minSalary=50000&page=1&pageSize=12 HTTP/1.1
Host: localhost:7043
```

Use the returned item version, quoted once, for a decision.

```http
PATCH /api/v1/employer/applications/{id} HTTP/1.1
Authorization: Bearer {{employerToken}}
Content-Type: application/json
If-Match: "1"

{"status":"Shortlisted"}
```

Refresh on stale_version (409) and request confirmation again. Missing versions return 428. Errors use application/problem+json with status, title, code and traceId. Never retry a write blindly. See [database lifecycle](database.md) for erasure. The category list alone is an unpaginated reference array.

## Local disposable Postman run

Only use a local synthetic environment. The last requests delete the three registered accounts. Import the collection and run it in order with no shared or exported values. Use fresh unique candidateEmail, employerEmail and foreignEmail ending in @example.invalid, the matching candidatePassword, employerPassword and foreignPassword, and locally provisioned adminEmail and adminPassword. Set baseUrl to the development base without a trailing slash, run to a unique 12-character alphanumeric string and deadline to tomorrow in Asia/Karachi (YYYY-MM-DD).

Place valid, distinct synthetic profile.pdf, alternate.pdf, replacement.pdf and logo.png in the runner working directory. Set the local-only alternateBase64 value to the Base64 encoding of the alternate PDF. All IDs and bearer values use run-scoped variables. Do not persist the run or export its data. Use the [quickstart](../specs/001-job-board/quickstart.md) for the expiry, storage and cross-role observations that require additional fixtures.

## Operations

| Operation | Permission | Request | Success | Selected failures |
|---|---|---|---|---|
| POST /auth/register | P | Register, valid email, Identity password policy, C or E | 201 User | 400 admin, 409 duplicate |
| POST /auth/login | P | Login, active credentials | 200 Token | 401 invalid or inactive |
| POST /auth/logout | U own | - invalidate user sessions | 204 | 401 revoked |
| GET /auth/me | U own | - | 200 User | 401 inactive |
| GET /candidate/profile | C own | - | 200 Candidate | 409 profile_missing |
| PUT /candidate/profile | C own | Candidate ProfileInput, V, replace own editable fields idempotently, preserve resume and do not bump version on unchanged input | 200 Candidate | 409 profile_missing or stale_version |
| PUT /candidate/profile/resume | C own | File PDF, V | 200 Candidate | 409 profile_missing |
| GET /candidate/profile/resume | C own | - | 200 PDF attachment | 404 absent |
| GET /employer/company | E own | - | 200 Company | 404 missing |
| PUT /employer/company | E own | Company ProfileInput, V on update | 201 or 200 Company | 409 concurrent create |
| PUT /employer/company/logo | E own | File image, V | 200 Company | 404 profile |
| GET /companies/{id}/logo | P active company | - | 200 validated image | 404 unavailable |
| GET /categories | P | No parameters (unpaginated) | 200 Category[] | 500 failure |
| GET /jobs | P open only | Query | 200 Page<Job> | 400 invalid filters |
| GET /jobs/{id} | P open only | - | 200 Job | 404 unavailable |
| GET /employer/jobs | E own | paging, exclude deleted or removed | 200 Page<Managed> | 400 paging |
| GET /employer/jobs/{id} | E own | - | 200 Managed | 404 removed |
| POST /employer/jobs | E own company | Terms, complete company, current or future date | 201 Managed | 409 incomplete |
| PUT /employer/jobs/{id} | E own | Terms, V, no reopening | 200 Managed | 409 unavailable |
| POST /employer/jobs/{id}/close | E own | V, open only | 200 Managed | 409 unavailable |
| DELETE /employer/jobs/{id} | E own | V, retain history | 204 | 404 absent |
| POST /jobs/{id}/applications | C self | MP coverLetter, resume? PDF else profile copy, complete profile | 201 Application | 409 duplicate, incomplete or unavailable |
| GET /candidate/applications | C own | paging | 200 Page<Application or AnonymousHistory> | 400 paging |
| POST /candidate/applications/{id}/withdraw | C own | V, Pending | 200 Application | 409 final or read-only |
| GET /employer/jobs/{id}/applications | E owns job including archive | paging | 200 Page<ApplicantSummary or AnonymousHistory> | 404 foreign |
| GET /employer/applications | E own jobs including archives | paging | 200 Page<ApplicantSummary or AnonymousHistory> | 400 paging |
| GET /employer/applications/{id} | E owns related job | - | 200 Review | 404 foreign |
| PATCH /employer/applications/{id} | E owns related job | V, {status} per transition rules | 200 Application | 409 invalid transition |
| GET /applications/{id}/resume | C submitter or E owns job | authorized retained snapshot only | 200 PDF attachment | 404 absent or foreign |
| PUT /candidate/saved/{jobId} | C own | open job | 201 Saved or 200 existing | 404 unavailable |
| DELETE /candidate/saved/{jobId} | C own | allow unavailable | 204 | 404 missing |
| GET /candidate/saved | C own | paging | 200 Page<Saved> | 400 paging |
| GET /admin/users | A all current | paging | 200 Page<User> | 400 paging |
| POST /admin/users/{id}/suspend | A active C/E | - | 204 | 403 admin, 409 state |
| POST /admin/users/{id}/reinstate | A suspended C/E | - | 204 | 403 admin, 409 state |
| DELETE /admin/users/{id} | A C/E | - revoke and anonymize | 204 | 403 admin |
| GET /admin/jobs | A across owners | paging incl. closed and expired | 200 Page<Managed> | 400 paging |
| DELETE /admin/jobs/{id} | A existing posting | remove from circulation | 204 | 404 absent |

## P2 internal storage boundary

The same 38 business operations remain public. The API checks roles and ownership before fetching a PDF. Existing no-store and safe problem responses remain in effect. A changed profile during application staging returns 409. An unavailable encrypted store yields a generic 500 for dependent requests. There is no plaintext retry.

The separate [internal contract](../specs/002-pndc-extension/contracts/resumes.md) uses certificate authentication. The workload can fetch private /swagger/v1/swagger.json and /health/ready. The importer can only PUT and GET individual PDF keys. Neither identity belongs in browser configuration.
