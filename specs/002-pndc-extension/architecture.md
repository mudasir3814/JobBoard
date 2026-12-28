# Proposed architecture decision — private PDF service

T171 review 2026-12-28. Requester confirmed team approval under Principle III. Three logical tiers and database ownership remain intact. No amendment needed. Live cutover requires separate approval. The [001 plan](../001-job-board/plan.md) explicitly excludes distributed services and uses one API. PN04 and instructor R4.1 require a scoped successor decision for 002. Preserve 001 verbatim.

## Governance

Proposed interpretation of [principle III](../../.specify/memory/constitution.md) for team review before P2:

> The application tier may include one independently deployed private resume API. JobBoard.Api remains the sole browser-facing business API, authority for role and ownership checks and sole application client of PostgreSQL. The private API owns PDF content protection and storage only.

Three logical tiers still satisfy III under this interpretation. Record team approval or rejection and rationale in the extension review history. If the team requires a single application process under III, propose the quoted text as a formal amendment before P2. Document impact on III, IV, VI and VIII, migration below, costs, approval, version/date and aligned AGENTS instructions under existing governance. The approved interpretation resolves the entry gate. No constitution or 001 amendment has been applied.

## Boundaries

    React -> HTTPS JobBoard.Api -> PostgreSQL
                     |          -> existing local company logos
                     +-> private mutual TLS HTTP -> ResumeService -> encrypted volume
    both processes -> OTLP -> Jaeger
    Prometheus -> scrape both -> Grafana queries Prometheus -> local SMTP capture

Only the main API receives end-user JWTs. Revalidate active session, role, resource ownership and input before remote operations. No browser route, CORS access, public service port, shared storage mount or database credentials for the PDF service. Keep PDF volumes exclusive to it. Keep health and metrics on restricted operational listeners. Limit evaluator UIs to loopback. Keep internal APIs off public Swagger.

## P1 computation

Read one stable visible-job projection asynchronously using JobDiscovery availability, no tracking and cancellation. Materialize CategoryId and RequiredSkills into immutable values before starting workers. Dispose the scope. Normalize trimmed skills with invariant case, ignore blanks, count once per posting. Rank top five per category by count descending then ordinal skill. Sort categories by ID. Sequential and parallel modes use equivalent rules. Use Parallel.ForEach with partition-local counts, deterministic merge and maximum degree min(requested positive bound, logical CPUs, 4). No shared mutable dictionary or worker DbContext. Print actual peak active workers and process CPU time alongside elapsed time.

## P2 consistency and recovery

Use [internal contracts](contracts/resumes.md). Preserve the profile requirement even for an alternate PDF. Stage a new immutable object before the relational write. Avoid holding database locks during HTTP. Recheck session, ownership, profile key/version, deadline, eligibility and duplicates under existing locks before committing references. Reject a changed source and discard the staged object safely. Do not acknowledge success before durable storage and database commit.

On uncertain commit, re-read authoritative references before deletion. If uncertain leave for reconciliation. Keep PendingFileRemoval in PostgreSQL, enqueue retired keys in the same transaction as replacement or erasure. Keep existing anonymous-history field clearing and revocation independent of storage availability. Cleanup.Run checks references before DELETE, retains failures across restart and reconciles aged unreferenced PDFs via private paged inventory. Maintain the existing one-hour grace period and bound staging lifetime below it. Never attach old orphan keys or delete still-referenced files. Keep logo cleanup local.

### Migration and rollback rehearsal

1. On a synthetic copy, pause writes and cleanup. Make a restricted encrypted backup of the matching database and files. Inventory profile keys, snapshot keys, pending removals and orphans separately. Exclude logos. Stop on missing referenced content.
2. Run a one-off operator import using read-only legacy input and the authenticated interface. Preserve keys. Validate PDF bytes, compare decrypted output with original in memory and checkpoint verified keys privately. Resume safely after interruption. Stop on mismatches.
3. Reconcile counts, references and denials before switching the API client. Rehearse restoration of matching database, files and configuration before reopening writes. Never revive erased records. After new writes, freeze and reconcile current changes before rollback. Never silently read legacy plaintext on errors.
4. Remove legacy plaintext from active storage after signed verification under the agreed retention policy. Restrict backups and expire them on schedule. Retain previous decryption keys until all live objects and retained backups are covered. Test rotation and restore.

## P3 operations

Use OpenTelemetry server and HTTP client instrumentation, W3C trace context and distinct service names. Export OTLP directly to Jaeger, sample all synthetic demo requests. Use route templates and bounded labels. Exclude headers, payloads, personal data, file keys, query strings and raw URLs from telemetry. Keep existing problem traceId semantics.

Compose overlay reuses existing db. Add two application containers, Jaeger, Prometheus, Grafana and local-only mail capture. Provision targets, dashboards, rules and contact point from files. Show target up, dependency readiness, requests/sec, p95 latency, 5xx ratio, process CPU and working set per service. Retain existing database readiness semantics and expose PDF dependency status separately. Show no-data explicitly. Use scrape health plus readiness for outages. Verify delivery with external SMTP forwarding disabled.
