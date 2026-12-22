# US4 • T079–T092 • public discovery

Follow the [development setup](../../README.md) and optional synthetic seed. These checks used the 2026-12-22 fixture anchor. Use the first fixture posting day for a fresh dataset. All inputs are synthetic.

## Browser reproduction and results

Chrome 158 via Playwright on the production bundle. At each width (360, 768 and 1440 px) the following sequence passed without horizontal document overflow on the homepage, filtered list or detail.

1. Visit / anonymously. Six recent jobs appeared. Search for oRbIt and Lahore. Five cards appeared.
2. Clear filters. The keyword remained and 25 jobs matched. At 360 and 768 open the Filters drawer, press Shift+Tab from Close filters, verify focus wrapped to Apply filters, press Escape, then reopen.
3. Choose Lahore, Engineering, Full-time, PKR 50000 for both salary bounds and 2026-12-22 for both posted dates. Apply filters. One result touched the salary boundary. Open its detail, inspect required skills and return. The URL restored the one-result list.
4. Clear filters again. In the desktop run traverse all three pages. Observed 12, 12 and 1 cards with 25 distinct links. Previous restored page two in the same order. Check the page number before counting cards because the total remains 25 throughout navigation.
5. Switch between highest salary, nearest deadline and newest. Each selection returned to page one. The first rendered link matched the API and sort direction was verified. Search for a unique non-match. No matching jobs appeared and Reset search restored listings.
6. Sign in separately as Candidate, Employer and Administrator. Each reached its own dashboard, navigated to listings, opened public details and returned to its dashboard before sign-out.

## HTTP verification

Swagger UI Try it out ran both public GET operations without authentication. GET /api/v1/jobs returned 200 with 12 items. GET /api/v1/jobs/{id} using a visible card UUID returned 200 and the same ID. Swagger was the authorized API runner for this milestone. No Postman execution is claimed.

To reproduce in Postman, select No Auth. GET https://localhost:7043/api/v1/jobs?q=orbit&page=3 and expect total 25, page 3, pageSize 12 and one item. Append its id to /api/v1/jobs/ and expect the public fields and a quoted version ETag. Try minSalary=80001&maxSalary=80000 for 400. An absent UUID returns 404.

## Acceptance coverage

AC-2.4 and AC-3.1–3.6 are covered by the browser steps and JobDiscoveryContractTests on jobboard_test. The suite checks all three search fields, literal SQL wildcards, individual and combined filters, salary overlap, midnight posting dates, tied UUID order, out-of-range page clamping, invalid queries and the detail property allowlist. Unavailable details return 404 and listings exclude closed, expired, deleted, removed and inactive-owner rows. React tests exercise retry, loading, empty results, stale responses, keyword preservation and query updates. No candidate or employer identifiers are included in public job DTOs.
