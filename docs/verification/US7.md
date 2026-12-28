# US7 · Administration, T120–T134

Verified locally 2026-12-23 with Chrome automation at 360, 768 and 1440 px, Newman against the HTTPS API, PostgreSQL and disposable accounts. Use a provisioned administrator and synthetic profiles only.

1. AC-6.1 and AC-6.3. Sign in, open Manage accounts and Inspect postings. Check identity, role, access, posting terms, employer and availability. Both lists returned 200. The account contract contained only id, email, role and state. Administrator targets were protected. The admin resume request returned 403.
2. AC-6.2 and AC-6.5. Confirm employer suspension. Replay the token and sign in again. Both returned 401. Public detail returned 404 and Pending withdrawal returned 409. Reinstate and sign in again. The eligible posting returned 200. Candidate suspension and reinstatement each returned 204 and the suspended session returned 401.
3. EC-14. Use quickstart steps 5–6. Five independent submissions froze. After reinstatement Pending withdrawal succeeded, Shortlisted returned to Pending and Hired, Rejected and Withdrawn refused changes. Closed and removed postings stayed unavailable. The integration suite also advanced a deadline into the past during suspension.
4. AC-6.4. Confirm Remove on a disposable listing. Public detail returned 404 and submission returned 409. Removal blocked changes to existing applications.
5. Erase each role separately. Both counterparts returned only historyRef, applicationDate and status. Former resume access returned 404 and the deleted session returned 401. The offline storage test persisted a failed deletion through host recreation and removed the snapshot while retaining the live profile PDF.

Both builds succeeded. 69 xUnit and 38 Vitest cases passed, including ten revocation and removal trials. See M6.md for the commands.
