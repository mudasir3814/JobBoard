# US8 · Saved jobs, T135–T145

Use two candidates, one employer and two open synthetic jobs. In Postman set the current bearer token privately. Saved routes are relative to /api/v1. PUT and DELETE have no request body.

1. AC-5.1. With the first candidate select Save job on a card and again on its detail page. Check GET /candidate/applications remains empty. PUT /candidate/saved/{jobId} again returned 200. Saving the second job returned 201. A fresh sign-in retained both entries.
2. AC-5.3. GET /candidate/saved returned 200 for the owner and 403 for the employer. The second candidate could neither see nor remove the first entry (404).
3. AC-5.2 and EC-03. Apply to the first job and remove its posting as administrator. On Saved jobs the unavailable entry offered only removal. Removing it retained the other card and the application ID. PUT on the unavailable job returned 404. DELETE on the remaining entry returned 204. Reload and sign in to see the empty list.
4. AC-5.4. FiftyConcurrentPairs issues two simultaneous PUTs per job across 50 jobs. Each pair returned 201 and 200 and PostgreSQL contained 50 links. The erasure test also checked that the final bookmark releases an otherwise unreferenced job tombstone.

Observed in Chrome at 360, 768 and 1440 px, Newman, xUnit and Vitest on 2026-12-23.
