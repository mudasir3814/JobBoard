# T163 · Verification index

The following assignments come from verification.md. They describe responsibility, not Git authorship. MR is Mudasir Mujtaba Rana, AM is Muhammed Ahmed Waheed Muraad, MB is Muhammed Musaab Bin Ahmed and SW is Muhammed Shayan Waseem. Check actual attribution with `git shortlog -s HEAD` and task changes with `git log --oneline -- backend frontend docs`. The current history shows one author identity. Individual participation by four people cannot be inferred from that history. No co-authors were added.

| Requirement | Scenario | Owner | Integration suite | Story evidence |
|---|---|---|---|---|
| FR-1.1 | AC-1.1 | MR | AuthenticationContractTests | [US1](US1.md) |
| FR-1.2 | AC-1.2 | MR | AuthenticationContractTests | [US1](US1.md) |
| FR-1.5 | AC-1.5 | MR | AuthenticationContractTests | [US1](US1.md) |
| FR-1.3 | AC-1.3 | MR | ProfilesContractTests | [US2](US2.md) |
| FR-1.4 | AC-1.4 | MR | ProfilesContractTests | [US2](US2.md) |
| FR-2.1 | AC-2.1 | AM | JobManagementContractTests | [US3](US3.md) |
| FR-2.2 | AC-2.2 | AM | JobManagementContractTests | [US3](US3.md) |
| FR-2.3 | AC-2.3 | AM | JobManagementContractTests | [US3](US3.md) |
| FR-2.5 | AC-2.5 | AM | JobManagementContractTests | [US3](US3.md) |
| FR-2.4 | AC-2.4 | AM | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.1 | AC-3.1 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.2 | AC-3.2 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.3 | AC-3.3 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.4 | AC-3.4 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.5 | AC-3.5 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-3.6 | AC-3.6 | MB | JobDiscoveryContractTests | [US4](US4.md) |
| FR-4.1 | AC-4.1 | SW | ApplicationsContractTests | [US5](US5.md) |
| FR-4.2 | AC-4.2 | SW | ApplicationsContractTests | [US5](US5.md) |
| FR-4.3 | AC-4.3 | SW | ApplicationsContractTests | [US5](US5.md) |
| FR-4.4 | AC-4.4 | SW | ApplicationsContractTests | [US5](US5.md) |
| FR-4.8 | AC-4.8 | SW | ApplicationsContractTests | [US5](US5.md) |
| FR-4.5 | AC-4.5 | SW | ApplicantReviewContractTests | [US6](US6.md) |
| FR-4.6 | AC-4.6 | SW | ApplicantReviewContractTests | [US6](US6.md) |
| FR-4.7 | AC-4.7 | SW | ApplicantReviewContractTests | [US6](US6.md) |
| FR-4.9 | AC-4.9 | SW | ApplicantReviewContractTests | [US6](US6.md) |
| FR-6.1 | AC-6.1 | MR | ModerationContractTests | [US7](US7.md) |
| FR-6.2 | AC-6.2 | MR | ModerationContractTests | [US7](US7.md) |
| FR-6.3 | AC-6.3 | MR | ModerationContractTests | [US7](US7.md) |
| FR-6.4 | AC-6.4 | MR | ModerationContractTests | [US7](US7.md) |
| FR-6.5 | AC-6.5 | MR | ModerationContractTests | [US7](US7.md) |
| FR-5.1 | AC-5.1 | SW | SavedJobsContractTests | [US8](US8.md) |
| FR-5.2 | AC-5.2 | SW | SavedJobsContractTests | [US8](US8.md) |
| FR-5.3 | AC-5.3 | SW | SavedJobsContractTests | [US8](US8.md) |
| FR-5.4 | AC-5.4 | SW | SavedJobsContractTests | [US8](US8.md) |

Run the complete suite for cross-cutting scenarios. WorkflowTests verifies both parties' decisions and OpenApiTests exercises every contract path. The story records include earlier manual evidence. [API inventory](../api.md) covers 38 operations.

| Quality | Evidence |
|---|---|
| NFR-01, NFR-03, SC-04 | [Security](security.md) |
| NFR-02 | [Files](files.md) |
| NFR-04, SC-05 | [Performance](performance.md) |
| NFR-05, NFR-06, NFR-09 | [Browser matrix](browsers.md), Accessibility and Feedback tests |
| NFR-07, SC-03 | [Races](races.md) |
| NFR-08, SC-06 | This index, README and [release status](M7.md). Evidence incomplete until human checks finish |
| SC-01, SC-02 | [Participant protocol](usability.md), pending |

Interface inventory from contracts/frontend.md

| UI | Route | Check |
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
