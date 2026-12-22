# Frontend contract

Use nested React Router layouts. Public discovery remains accessible to every role. AuthContext holds session in memory, checks /auth/me on entry to protected navigation and redirects expired users to sign-in with a validated local return path. Wrong role returns to the authorized dashboard with an explanation. Clear private queries and downloads on logout or 401. Check authorization again on the server.

| # | Route | Page and primary behavior |
|---|---|---|
| 1 | / | Homepage with keyword entry, recent jobs and registration links |
| 2 | /jobs | Listings with URL filters, result count, sort and paging |
| 3 | /jobs/:id | Terms, company, deadline, candidate save and apply or sign-in |
| 4 | /login | Email and password, generic failure, role landing |
| 5 | /register | Candidate or employer only, inline feedback |
| 6 | /candidate | Dashboard with profile gaps, applications and saves |
| 7 | /candidate/profile | Edit profile and replace resume |
| 8 | /candidate/apply/:id | Cover letter, profile resume or alternate PDF, confirmation |
| 9 | /candidate/applications | Status, resume, eligible withdrawal and read-only history |
| 10 | /candidate/saved | Saved cards, unavailable labels and removal |
| 11 | /employer | Dashboard with owned job counts and applicant shortcuts |
| 12 | /employer/company | Company details and logo replacement |
| 13 | /employer/jobs | Manage postings, applicant count, edit, close or delete |
| 14 | /employer/jobs/new or /employer/jobs/:id/edit | Shared editor with salary and deadline validation |
| 15 | /employer/applicants | Applicant list, job filter and archived history |
| 16 | /employer/applicants/:id | Profile, submission, authorized download and allowed decisions |
| 17 | /admin | Dashboard links to user and listing moderation |
| 18 | /admin/users | Account states, suspend, reinstate and delete ordinary accounts |
| 19 | /admin/jobs | Inspect postings and confirm removal |

Role prefix determines guard and sidebar. Shared top navigation exposes discovery and account actions. Use an original ink-blue header, warm ivory canvas, teal actions and high-contrast text badges. Pair Lucide icons with labels. Use consistent spacing, type scale and visible focus. Desktop filter rail and tables collapse into a filter drawer and labeled cards on small screens. Verify 360, 768 and 1440 px.

Share JobCard, SearchBar, FilterPanel, DataTable, Pager, StatusBadge, ConfirmDialog, FieldError, Toast and Skeleton. Reset page on filter changes, preserve keyword when clearing, cancel stale searches and synchronize browser history. Display monthly PKR and Karachi deadline dates. Show allowed file types and limits before selection. Keep non-sensitive form values on failure. Disable pending actions, announce outcomes, focus the first error and restore focus after keyboard-accessible dialogs. Give empty lists a next action, failed loads a retry, conflicts a refresh and interrupted submissions a link to check history. Never infer success from a timeout.

## Shared record handling

- On registration load the provisioned candidate profile after login. Save editable fields with the loaded version. For profile_missing show a support message without attempting creation. A retry after a successful update must not duplicate data.
- Store per-resource ETags. For a row quote its decimal version, never the list tag. On 428 or 409 stale_version refresh that item or list, keep safe draft text, show changes and require a new decision. Never retry destructive actions automatically.
- Screen 15 uses employer-only ApplicantSummary rows with the applicant's name, role title, status and submission date. Only authorized non-anonymous entries can open screen 16. Screens 9 and 15 render AnonymousHistory as a neutral label, history reference, date and status only. Remove obsolete details and file links on refresh or access loss. Honor readOnly for removed postings and suspension, including Pending withdrawals. No new routes.
