# US6 • T107–T118 • 2026-12-23

Employer side of AC-4.1 and AC-4.5, AC-4.6, AC-4.7 and AC-4.9. Reuse the synthetic records from [T106](US5.md). The first two submissions used distinct PDF content and the profile PDF was subsequently replaced.

## Receipt and review walkthrough

1. Log in as the employer who published the postings. Open Manage jobs and select the applicant count on the first posting. Verify the job-specific list and open Review applicant. Confirm the professional headline, name, letter and submitted PDF. Repeat on job two. The Chrome flow verified both downloads against the original SHA-256 digests. Direct authenticated downloads as the submitter and owning employer also matched both originals. No digest, file or login is included here.
2. On job one use Postman to shortlist, repeat a decision with the old tag, then return to Pending with the latest tag. The stale request failed with 409. In Chrome confirm Shortlisted and then Hired. On job two confirm Rejected. Neither final view offered Shortlist. PATCH back to Pending returned 409 for each and rereading the records confirmed the final status.
3. Open Applicants to see the independent withdrawal. Sign out. As the original candidate, open My applications, verify Hired, Rejected and Withdrawn together and download the first submitted PDF. Its digest still matched the T106 original. Employer lists and details fit at 360, 768 and 1440 px.
4. The isolated PostgreSQL fixture separately verified two applicants on one posting, correct owner filtering, summary field names, archived records, read-only mutation denials and exact anonymous fields. Withdraw and shortlist raced the same version. One returned 200 and the other 409. The xUnit decision matrix checked every supported status and an unknown value from all five states.

## Postman results

The following checks ran with Newman using private local bearer values under /api/v1. Use the IDs from the submission receipts. PATCH uses JSON with a status property and the quoted decimal version in If-Match.

| Request | Actor | Observed |
|---|---|---|
| GET /employer/applications | Owner | 200 |
| GET /employer/jobs/{id}/applications | Owner | 200 |
| GET /employer/applications/{id} | Owner, foreign employer | 200, 404 |
| GET /applications/{id}/resume | Owner, submitting candidate | 200, 200 |
| GET /applications/{id}/resume | Foreign employer, other candidate, administrator | 404, 404, 403 |
| PATCH /employer/applications/{id} | Foreign employer, candidate | 404, 403 |
| PATCH /employer/applications/{id} | Owner shortlist, stale reject, current revert | 200, 409, 200 |

All 14 status assertions passed. T106 and this receipt check together satisfy N03.
