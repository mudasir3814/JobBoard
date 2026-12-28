# Employer job management • T063–T077

FR-2.1, FR-2.2, FR-2.3 and FR-2.5. Run the README setup, development seed and both servers. Use synthetic accounts only.

## Browser walkthrough and actual outcomes

Chrome automation exercised the compiled Vite bundle. The following steps passed.

1. Create a fresh Employer via /register. Sign in and choose Create job. The missing company screen linked to the profile editor. Save a company name, description and location with no website or logo. Manage jobs showed the empty state.
2. Publish four jobs with distinct titles, a description, Engineering, Lahore, Design and Testing skills, monthly PKR 50000–80000, and a future date. Select full-time, part-time, internship and remote in turn. A maximum of 100 with minimum 50000 showed an error before the first successful save. Four cards appeared. The editor and list had no horizontal document overflow at 360, 768 and 1440 px.
3. Edit the remote title. In a second request change the same posting using the original version. Submit the first draft. The refreshed posting appeared alongside the retained draft. Confirm changes and verify the revised title.
4. Cancel the internship closure once, then confirm. Closed appeared. Delete the part-time posting via confirmation. Three postings remained and the dashboard count matched. No applicant workflow is needed to reproduce these steps.

## Postman reproduction

Use /api/v1 under the local HTTPS origin. POST /auth/login separately for two synthetic employers with complete companies. Keep bearer values private and use the owner unless specified. The local in-memory Postman collection ran through Newman. All 13 assertions passed.

| Request | Observed |
|---|---|
| GET /categories | 200, array. Use the first id |
| POST /employer/jobs | 201, capture id and version |
| GET /employer/jobs | 200, newest posting had zero applicants |
| GET /employer/jobs/{id} | 200, expected title |
| PUT /employer/jobs/{id} with second employer | 404 |
| PUT /employer/jobs/{id} with owner | 200 |
| DELETE /employer/jobs/{id} with old tag | 409 |
| POST /employer/jobs/{id}/close | 200, Closed |
| DELETE /employer/jobs/{id} | 204 |
| GET /employer/jobs/{id} | 404 |

For POST and PUT send the full body below with a real category UUID and future date. Change the title on PUT. Supply the quoted decimal If-Match from the last successful response on edit, close and delete, except for the deliberate stale check.

```json
{"title":"API verification","description":"Test","categoryId":"<category UUID>","location":"Lahore","jobType":"remote","minSalary":0,"maxSalary":100,"deadlineDate":"2030-01-01","requiredSkills":["Testing"]}
```

## Database checks

JobManagementContractTests verified two distinct synthetic applicants (Pending and Withdrawn) and one save count as two applicants. Both unmodified application rows, the save and the non-null category survived closure and soft deletion. Details and list excluded the archived posting. Two simultaneous edits using the same version produced one 200 and one 409. Anonymous, candidate and unrelated employer detail and mutation attempts returned 401, 403 and 404 respectively. Mandatory terms, unknown fields, invalid categories, salary bounds, paging, expiration and stale writes were exercised against jobboard_test. JobManagementRulesTests covered the instant before and at Karachi midnight and incomplete companies. History display and applicant actions remain outside M3.
