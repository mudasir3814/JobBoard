# HTTP contract

Base /api/v1 over HTTPS. JSON camelCase except multipart (MP), binary and empty 204. UUID path parameters. Swagger UI at /swagger in Development, publish OpenAPI with operation schemas, bearer requirements and examples matching these rows. Each row inherits common validation and errors below.

P public, U any active user, C candidate, E employer, A administrator. "Own" derives from authenticated subject, never request identity. Check current role and state on every protected call. Owner checks traverse job to company to employer. Historical access follows [data model](../data-model.md). Reject writes to read-only history. Except for GET /categories, lists return Page<T> = {items:T[],page:int,pageSize:int,total:int}. Paginated lists accept positive page (default 1) and pageSize (default 12, maximum 100). Empty results are 200. Clamp beyond last to last or 1. GET /categories is unpaginated reference data. It takes no paging parameters and returns the complete Category[] array, or [] when empty, without a page envelope.

**Common errors** Return application/problem+json {type:URI,title:string,status:int,code:string,traceId:string,errors?:field-to-string-array map}. No secrets, stack traces or private existence details. All operations support 400 invalid input or ID, 429 throttled and 500 unexpected failure. Protected routes add 401 missing, expired or revoked session and 403 wrong role. Return 404 for absent, hidden or non-owned resources. Writes add 409 stale version, duplicate or state conflict and 415 unsupported body. MP adds 413 over limit and 400 invalid content. Send strong ETag with versioned resources. V means required If-Match of displayed version (quoted decimal bigint) on writes (428 missing, 409 stale). All input properties required unless marked ?. Fields, enums and constraints inherit [data-model.md](../data-model.md). Reject unlisted write fields. Omitted optional text in full PUT clears it.

## Payload dictionary

- User = {id,email,role,state}. Token = {accessToken,expiresAt,user:User}. Login = {email,password}. Register = Login plus role.
- Candidate = {fullName?,headline?,skills:string[],education?,experience?,hasResume:bool,version}. Company = {name?,description?,website?,location?,logoUrl?,version}. Candidate registration atomically creates an empty profile, so load it before editing. ProfileInput uses corresponding editable fields only, excluding hasResume, logoUrl and version.
- Terms = {title,description,categoryId,location,jobType,minSalary,maxSalary,requiredSkills:string[],deadlineDate}. Job = Terms plus {id,companyName,logoUrl?,categoryName,postedAt,availability,version}. Managed = Job plus {applicantCount,employerId}. Category = {id,name}.
- Query = {q?,categoryId?,location?,jobType?,minSalary?,maxSalary?,postedFrom?,postedTo?,sort?,page?,pageSize?}. Dates YYYY-MM-DD, inclusive Karachi days, reject inverted bounds or unknown enum. Sort newest (default), salary or deadline.
- Application = {id,jobId?,title?,status,submittedAt,availability,readOnly,version}. Review = Application plus {candidate?:professional Candidate fields,coverLetter?,resumeAvailable:bool}. No profile file link. These shapes apply only before account erasure. Saved = {jobId,availability,job?:Job}. File = one MP field file. Empty input indicated by dash.

- ApplicantSummary = {id,jobId,title,fullName,status,submittedAt,readOnly,version}. Only the active job owner receives this list projection. No contact information, letter or file content. Load authorized details separately.
- AnonymousHistory = {historyRef:opaque UUID,status,applicationDate:YYYY-MM-DD in Asia/Karachi}. This exact allowlist replaces the ordinary item on either side after account erasure. No original IDs, version, timestamps, name, profile, title, contact, file or action links. The reference is display-only. Direct reads or mutations using former IDs return 404. Lists use OpenAPI oneOf for each item.

## Conditional writes

For each V operation use the current resource's strong ETag. List items expose version as a decimal string matching the value inside the double quotes. Quote it once for If-Match. Use the affected item, never a collection tag. Profile file changes use the parent version. Return the current ETag on detail reads and successful versioned writes with a body. A missing precondition returns 428. A stale one returns 409 stale_version with no mutation. Reload the detail or parent list, retain safe edits, show differences and require renewed confirmation. Never retry a conflict automatically. Create without a version only where explicitly supported.

## Accounts and profiles

| Method and path | Access | Input and checks | Success | Specific failure |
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

An absent candidate profile never triggers creation by GET or PUT. Return profile_missing for a missing parent, including resume access. A missing file on an existing parent remains 404. Follow the restricted repair procedure in data-model.md, then refetch. No public repair route.

## Job discovery and management

| Method and path | Access | Input and checks | Success | Specific failure |
|---|---|---|---|---|
| GET /categories | P | No parameters (unpaginated) | 200 Category[] | 500 failure |
| GET /jobs | P open only | Query | 200 Page<Job> | 400 invalid filters |
| GET /jobs/{id} | P open only | - | 200 Job | 404 unavailable |
| GET /employer/jobs | E own | paging, exclude deleted or removed | 200 Page<Managed> | 400 paging |
| GET /employer/jobs/{id} | E own | - | 200 Managed | 404 removed |
| POST /employer/jobs | E own company | Terms, complete company, current or future date | 201 Managed | 409 incomplete |
| PUT /employer/jobs/{id} | E own | Terms, V, no reopening | 200 Managed | 409 unavailable |
| POST /employer/jobs/{id}/close | E own | V, open only | 200 Managed | 409 unavailable |
| DELETE /employer/jobs/{id} | E own | V, retain history | 204 | 404 absent |

## Applications and saves

| Method and path | Access | Input and checks | Success | Specific failure |
|---|---|---|---|---|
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

After posting removal alone, continue to serve authorized read-only records. During suspension, return readOnly for the candidate and reject employer access. Account erasure always takes precedence.

## Moderation

| Method and path | Access | Input and checks | Success | Specific failure |
|---|---|---|---|---|
| GET /admin/users | A all current | paging | 200 Page<User> | 400 paging |
| POST /admin/users/{id}/suspend | A active C/E | - | 204 | 403 admin, 409 state |
| POST /admin/users/{id}/reinstate | A suspended C/E | - | 204 | 403 admin, 409 state |
| DELETE /admin/users/{id} | A C/E | - revoke and anonymize | 204 | 403 admin |
| GET /admin/jobs | A across owners | paging incl. closed and expired | 200 Page<Managed> | 400 paging |
| DELETE /admin/jobs/{id} | A existing posting | remove from circulation | 204 | 404 absent |
