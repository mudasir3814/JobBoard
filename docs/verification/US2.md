# US2 • T048–T061 • AC-1.3 and AC-1.4

Executed on Windows with local HTTPS, real Chrome driven by Playwright, Swagger UI and synthetic data. Swagger was used in place of Postman under the M2 brief.

## Reproduction and observed results

1. Register and sign in as a fresh Candidate. Open Edit profile. Save a full name, professional headline and two comma-separated skills. Leave education and experience empty. Save succeeded.
2. Upload a synthetic PDF. Replace with invalid bytes named .pdf, then a second valid PDF. Observed 200, 400 and 200. Download completed as resume.pdf. Dashboard showed Profile complete. Reopen the editor, revise all text fields including education and experience, save and reopen. Every value matched.
3. Repeat as a fresh Employer with a company name, description and location, initially without website or logo. Save succeeded. Upload PNG, try invalid PNG bytes, then upload valid PNG again. Observed 200, 400 and 200. Logo rendered. Dashboard showed Profile complete. Change all fields including a synthetic HTTPS website, save and reopen. Every value matched.
4. On each editor, check 360, 768 and 1440 px widths. No horizontal document overflow. In Swagger UI authorize with the corresponding short-lived bearer and execute the candidate profile or company GET. Both returned 200. Use only throwaway accounts, clear authorization and sign out.
5. For manual API reproduction use /api/v1, login through POST /auth/login, then use Authorize. GET the parent to read its ETag. For every update send that quoted value as If-Match, taking the next tag from the response. First PUT /employer/company omits the header and returns 201. PUT /candidate/profile/resume and PUT /employer/company/logo each take a single multipart field named file. GET /candidate/profile/resume requires the owner. GET the returned logoUrl anonymously for an active company.

## Automated checks

ProfilesContractTests covers preconditions, unchanged saves, owner isolation, invalid fields, private downloads, stale replacements, inactive logos and missing candidate profiles. ProfilesRulesTests checks PDF, PNG, JPG, JPEG and WebP at 5,000,000 or 2,000,000 bytes respectively, one byte over, empty, truncated and mismatched MIME. CleanupTests simulates a failed removal and retries with a fresh service against the isolated database, preserving a referenced key. React tests check load recovery and explicit conflict confirmation. Application snapshots are outside M2.
