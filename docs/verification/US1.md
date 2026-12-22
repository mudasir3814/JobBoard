# US1 • T034–T047 • AC-1.1, AC-1.2, AC-1.5

Development, HTTPS localhost, PostgreSQL. Both builds passed, xUnit 34/34 and Vitest 12/12.
Provisioning ran twice successfully. T041 is limited by M2 approval to accounts and the required empty candidate profile. No category or job fixtures.

Reproduce with the README setup. The following checks passed in automated live Chrome using synthetic accounts and Swagger UI (the approved alternative to Postman).

1. In Swagger UI execute POST /api/v1/auth/register with a fresh .invalid email, random compliant password and Administrator. Observed 400.
2. At /register choose Candidate at 360 px, then Employer at 768 px with distinct synthetic addresses. Sign in after each registration. Each reached its own workspace. At 1440 px sign in with the privately configured Administrator and verify the administrator workspace.
3. In each case check no horizontal overflow or local/session storage entries. Use a second login via the HTTP API. GET /auth/me returned 200 before browser sign-out and 401 after. The browser returned to sign-in.
4. Automated contract tests also exercise duplicate email, denied passwords, extra fields, logout replay and inactive users. The invalid Deleted fixture originally violated account_state. Clearing its identity fields fixed the fixture without changing the constraint.
