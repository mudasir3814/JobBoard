# Feature Specification: Job Board

**Feature Branch**: No branch created by Spec Kit
**Created**: 2026-12-22
**Status**: Clarified for planning
**Input**: Job Board semester project proposal supplied on 2026-12-22, governed by constitution v1.0.0.

## Clarifications

### Session 2026-12-22

- Q: How are salaries compared? -> A: Monthly PKR only, with nonnegative ordered bounds and inclusive overlap.
- Q: When do postings expire? -> A: At midnight following the deadline date in Pakistan Standard Time (Asia/Karachi), unless already unavailable.
- Q: What must candidates provide? -> A: Full name, professional headline, skills and profile resume. Education and experience are optional. A separate application resume is allowed.
- Q: What must employers provide? -> A: Company name, description and location. Website and logo are optional.
- Q: What changes during employer suspension? -> A: Hide jobs, block applications and protected actions, preserve read-only candidate history and restore only eligible jobs on reinstatement.
- Q: Who can be moderated? -> A: Administrators can suspend, reinstate or delete candidates and employers only. Administrator registration is private.
- Q: Which uploads are accepted? -> A: Server-validated PDF resumes up to 5 MB and PNG, JPG, JPEG or WebP logos up to 2 MB. Restrict resume access and preserve submitted versions subject to deletion and retention rules.
- Q: How does discovery work? -> A: Case-insensitive partial matches across title, company name and description, combined filters, newest first and 12 jobs per stable page by default.
- Q: Which application changes are allowed? -> A: Start Pending, switch between Pending and Shortlisted, and treat Hired, Rejected and Withdrawn as final. Only Pending can be withdrawn. No resubmission.
- Q: What survives deletion? -> A: Job removal preserves authorized read-only history. Account deletion immediately revokes access, removes personal data and private files and leaves anonymized history for the other party.
- Q: How is performance evaluated? -> A: Document local conditions and timing methods, seed at least 1,000 jobs and target usable pages within three seconds.
- Q: What scope is fixed? -> A: Retain all 34 proposal identifiers, the four assignments and existing exclusions.

## User Scenarios & Testing *(mandatory)*

Employers publish opportunities, candidates discover and apply for jobs, and administrators moderate accounts and postings. Use independent synthetic examples for each scenario.

### User Story 1 - Access the right workspace (Priority: P1)

As a visitor, I want a personal account so I can use the tools for my role.

**Why this priority** - All protected workflows depend on identity.

**Independent Test** - Use two unused emails and an existing administrator.

**Acceptance Scenarios**

- **AC-1.1** Given a new email and password, when I register as Candidate or Employer, then one account with the selected role exists and a repeated registration is refused.
- **AC-1.2** Given an active account of each role, when I try an incorrect password, sign in correctly and then log out, then only correct credentials open the matching dashboard and revisiting a protected page after logout requires sign-in.
- **AC-1.5** Given a visitor, when I request Administrator during registration, then registration is refused and no privileged account exists.

### User Story 2 - Present a professional profile (Priority: P1)

As a candidate or employer, I want to maintain my details so the other party can evaluate fit.

**Why this priority** - Profiles identify both parties.

**Independent Test** - Use one account of each type with empty profiles and sample files.

**Acceptance Scenarios**

- **AC-1.3** Given an employer, when I create a company profile and edit each field, then reopening shows the latest name, description, website, location and logo.
- **AC-1.4** Given a candidate, when I create and revise my profile, then reopening shows my latest full name, professional headline, skills, education, experience and resume.

### User Story 3 - Publish and manage vacancies (Priority: P1)

As an employer, I want to publish openings and track interest so I can manage hiring.

**Why this priority** - Listings supply the marketplace.

**Independent Test** - Use two employers, an existing company and a job with two applications.

**Acceptance Scenarios**

- **AC-2.1** Given a company profile without a website or logo, when I publish a valid job for each supported type, then all four jobs appear with every supplied field and their posting date.
- **AC-2.2** Given two applicants for my job, when I open Manage jobs, then my posting shows two applicants and other employers' postings are absent.
- **AC-2.3** Given three of my open jobs, when I edit one title, close another and delete the third, then the first shows the update, the second shows Closed to me and the third leaves my managed list.
- **AC-2.5** Given a different employer's job, when I attempt to edit, close or delete it, then each action is denied and its contents and visibility stay unchanged.

### User Story 4 - Discover suitable openings (Priority: P1)

As a visitor, I want to narrow open jobs so I can find suitable work before registering.

**Why this priority** - Discovery connects candidates to openings.

**Independent Test** - Use 25 open jobs with known salaries, dates and distinct matches plus closed and expired examples.

**Acceptance Scenarios**

- **AC-2.4** Given a visitor and each signed-in role, when I follow homepage links to listings and an open job, then I see the company and all advertised terms without a sign-in prompt.
- **AC-3.1** Given mixed-case fragments unique to a title, company and description, when I search for each separately, then each result set contains exactly the matching open jobs.
- **AC-3.2** Given jobs differing in one property, when I filter separately by category, location, job type, salary range and date posted, then each result satisfies the chosen constraint and all qualifying jobs are accessible.
- **AC-3.3** Given unequal salaries and dates, when I select each sort, then results follow newest posting, highest salary or nearest deadline across pages as selected.
- **AC-3.4** Given 25 matches including tied posting dates, when I visit every page and step back, then pages show 12, 12 and 1 jobs newest first, all 25 appear once across the forward traversal and returning preserves the order.
- **AC-3.5** Given a keyword and multiple filters, when I combine them and then clear all filters, then only joint matches appear first and then all keyword matches return on page one.
- **AC-3.6** Given closed, expired, removed and suspended-employer jobs, when I browse or search, then none appears in active results.

### User Story 5 - Apply and track progress (Priority: P1)

As a candidate, I want to submit my materials and follow the outcome so I can manage my job search.

**Why this priority** - This is the primary candidate outcome.

**Independent Test** - Use an active candidate, an open job, a pending application elsewhere and unavailable jobs.

**Acceptance Scenarios**

- **AC-4.1** Given a complete required profile without education or experience, when I apply to two open jobs with letters using my profile resume for one and another valid resume for the other, then both show Pending and each employer receives the chosen version.
- **AC-4.2** Given two concurrent submissions by me for one job, when both finish and I retry, then only one application exists and duplicates receive an already-applied message.
- **AC-4.3** Given applications by me and another candidate, when I view My applications after a decision, then I see only mine with their current job and status.
- **AC-4.4** Given a Pending and a Shortlisted application, when I request withdrawal for each, then only Pending becomes Withdrawn and the second remains unchanged.
- **AC-4.8** Given an earlier form, when I submit after closure, removal, suspension or expiry, then submission fails with an explanation and no application is created.

### User Story 6 - Review applicants (Priority: P1)

As an employer, I want to assess applicants and communicate decisions through status changes.

**Why this priority** - Candidates need reliable outcomes.

**Independent Test** - Use two employers with separate postings and synthetic applicant files.

**Acceptance Scenarios**

- **AC-4.5** Given two applicants on my posting and one elsewhere, when I open its applicant list, then exactly the two associated applicants appear.
- **AC-4.6** Given an applicant for my job, when I open applicant details, then I see the relevant candidate profile, submitted cover letter and submitted resume.
- **AC-4.7** Given eligible applications, when I set Pending, Shortlisted, Rejected and Hired in permitted transitions, then each saved status agrees in employer and candidate views after refresh.
- **AC-4.9** Given an application to another employer, when I request its list entry, details, resume or status change directly, then no private information is shown and the decision stays unchanged.

### User Story 7 - Moderate users and listings (Priority: P1)

As an administrator, I want to remove abuse so users can trust the board.

**Why this priority** - Moderation limits harmful access and misleading listings.

**Independent Test** - Use a designated administrator, separate test accounts and sample listings in each state.

**Acceptance Scenarios**

- **AC-6.1** Given registered accounts, when I open user management, then the list shows each current account's identity, role and access state without passwords.
- **AC-6.2** Given candidate and employer accounts, when an administrator suspends, reinstates and then deletes each, then protected access stops, returns and immediately ends respectively. Attempts against another administrator leave that account unchanged.
- **AC-6.3** Given open, closed and expired postings, when I view job moderation, then I can inspect each posting, its owner and its state.
- **AC-6.4** Given a fake or inappropriate open posting, when I remove it, then it disappears from public discovery and direct attempts to apply fail.
- **AC-6.5** Given a user already signed in, when I suspend that user, then their next protected operation and new sign-in are denied while public browsing remains available.

### User Story 8 - Return to saved jobs (Priority: P2)

As a candidate, I want a private shortlist so I can revisit vacancies later.

**Why this priority** - Saving adds convenience to an independently usable application flow.

**Independent Test** - Use two candidates and three open jobs.

**Acceptance Scenarios**

- **AC-5.1** Given an open job, when I save it and sign in again, then it remains saved without creating an application.
- **AC-5.2** Given two saved jobs, when I remove one, then only that entry disappears and any application remains unchanged.
- **AC-5.3** Given different candidates' saved jobs, when I open the dedicated Saved jobs page, then all and only my saved entries appear.
- **AC-5.4** Given repeated simultaneous saves, when I reload the page, then one entry exists for that candidate and job.

### Edge Cases

- **EC-01** Reject missing job terms, negative salaries, minimum above maximum and a past deadline on publication. Point to each invalid field and keep valid entries.
- **EC-02** If a search has no matches, show an empty state and a clear-filters action. If a deletion empties the last page, show the nearest remaining page or the empty state.
- **EC-03** If a saved job closes or expires, label it unavailable, disable applying and allow removal.
- **EC-04** A missing letter, missing resume or invalid file blocks submission. A failed profile upload leaves the previous file intact.
- **EC-05** If withdrawal and a decision conflict, accept only the first valid change against the displayed state. Tell the second actor to refresh and show the current outcome.
- **EC-06** If confirmation is interrupted, allow the user to check the saved result before retrying. Never show success without confirmation.
- **EC-07** Try each protected action as a visitor, wrong role and unrelated account. Deny access without revealing private fields or changing records.
- **EC-08** Try every transition from each final state and verify no change. Switch Pending to Shortlisted and back, then verify either active state can reach either final decision.
- **EC-09** Delete or moderate a job with a pending application. Both parties see unavailable, read-only history and neither can change it.
- **EC-10** Delete each ordinary role separately. Verify no identifying details or files remain accessible, owned postings are unavailable and the counterpart sees anonymized history.
- **EC-11** Omit each mandatory company field in turn and verify publication fails. Repeat for each required candidate field at submission, including a missing profile resume even with a separate upload. Identify the missing field.
- **EC-12** For PKR 50,000-80,000 per month, a filter starting at 80,000 matches and one starting at 80,001 does not. Accept zero and equal bounds. Reject negative or reversed ranges.
- **EC-13** For an otherwise open job, accept an eligible submission just before midnight ending the deadline date in Karachi. Reject a different candidate at midnight and remove the job from active search.
- **EC-14** Suspend an employer with open jobs. Verify listings disappear, direct submissions fail and candidates can read but cannot withdraw existing applications. Reinstate and verify only still-eligible jobs return. Use a previously writable Pending record and separate Shortlisted, Hired, Rejected and Withdrawn records. Restore only eligible actions after reinstatement. Include a job that expired during suspension.
- **EC-15** For each allowed file type accept valid content at the size limit and reject one byte over, incorrect content and unsupported formats even when form checks are bypassed. Replace a profile resume and verify earlier submissions retain the selected version.
- **EC-16** Withdraw a Pending application and reapply to the same open job. Reject the attempt and retain one Withdrawn record.

## Requirements *(mandatory)*

### Functional Requirements

#### FR-1 Authentication and profiles

- **FR-1.1** Accept registration with a unique email, password and either Candidate or Employer role. Reject missing fields and duplicate emails.
- **FR-1.2** Allow active users to log in with valid credentials and log out, ending access through that sign-in.
- **FR-1.3** Let employers create and edit their own company profile. Require company name, description and location to publish. Website and company logo are optional.
- **FR-1.4** Let candidates create and edit their own profile. Require full name, professional headline, skills and a valid profile resume to apply. Education and experience are optional.
- **FR-1.5** Reject public requests for Administrator privileges.

#### FR-2 Job management

- **FR-2.1** Let employers publish jobs with title, description, category, location, job type (full-time, part-time, internship or remote), minimum and maximum salary, required skills and application deadline. Apply FR-1.3, BR-02 and BR-07 before publication.
- **FR-2.2** Show each employer their own postings and the number of distinct applicants per job.
- **FR-2.3** Allow owners to edit, close or delete their postings. Closing stops new applications.
- **FR-2.4** Let visitors and all registered roles browse open jobs and inspect full posting details without authentication.
- **FR-2.5** Deny employers any changes to other employers' postings.

#### FR-3 Search and filter

- **FR-3.1** Match partial keywords case-insensitively in job titles, company names or descriptions.
- **FR-3.2** Offer category, location, job type, salary range and date posted filters. Apply inclusive salary overlap under BR-07.
- **FR-3.3** Offer sorting by newest, salary and application deadline.
- **FR-3.4** Default to 12 jobs per page and newest first. Maintain consistent ordering across pages, including ties, while the result set is unchanged.
- **FR-3.5** Combine filters with search and provide a single action to clear all filters.
- **FR-3.6** Exclude closed, expired, deleted and removed jobs and postings of suspended employers from active results.

#### FR-4 Job applications

- **FR-4.1** Require the candidate profile in FR-1.4, an open job, a cover letter and either the profile resume or a separately supplied valid resume. Start each application as Pending.
- **FR-4.2** Limit each candidate to one application per job, including retries, concurrent submissions and attempts after withdrawal.
- **FR-4.3** Show candidates their own applications and current statuses.
- **FR-4.4** Allow candidates to withdraw only their own Pending applications while history is writable.
- **FR-4.5** Show employers applicants for their own jobs.
- **FR-4.6** Limit employer access to relevant applicant profiles, letters and submitted resumes for their jobs.
- **FR-4.7** Let the owning employer update application status to Pending, Shortlisted, Rejected or Hired under the decision rules.
- **FR-4.8** Reject submissions whenever BR-02 makes the job unavailable, even from an earlier form.
- **FR-4.9** Deny employers access to applications and files for jobs they do not own.

#### FR-5 Saved jobs

- **FR-5.1** Allow candidates to save jobs for later.
- **FR-5.2** Allow candidates to remove individual saved jobs.
- **FR-5.3** Show all of a candidate's saved jobs on a dedicated private page.
- **FR-5.4** Prevent duplicate saved entries for the same candidate and job.

#### FR-6 Administration

- **FR-6.1** Let administrators view registered users.
- **FR-6.2** Allow administrators to suspend, reinstate or delete candidates and employers only. Reject these operations on administrator accounts.
- **FR-6.3** Allow administrators to inspect job postings across employers.
- **FR-6.4** Allow administrators to remove inappropriate or fake postings.
- **FR-6.5** Block suspended users from all authenticated operations, including through existing sign-ins. Apply BR-08 to suspended employers.

### Business rules and role permissions

| Role | Workspaces and permitted actions |
| --- | --- |
| Visitor | Homepage, job listings, job details, login and registration |
| Candidate | Public discovery, candidate dashboard, own profile management, job application form, My applications and Saved jobs |
| Employer | Public discovery, employer dashboard, company profile, Manage jobs, create and edit job, applicant list and applicant details for owned postings |
| Administrator | Public discovery, admin dashboard, user management and job moderation |

- **BR-01** Each dashboard links to every listed role workspace. Deny unlisted protected actions, including direct access by another account of the same role. Moderation grants no general resume access.
- **BR-02** Display deadlines in Pakistan Standard Time (Asia/Karachi). A published job remains open through its deadline date and expires automatically at the start of the next local day. Closure, removal, deletion and employer suspension override availability. Recheck at submission.
- **BR-03** A new application is Pending. Withdrawal records Withdrawn separately from employer decisions. Withdrawal never frees another submission for that job. Count distinct submissions, including withdrawals, separately from saves.
- **BR-04** Employers may switch between Pending and Shortlisted. From either state they may choose Hired or Rejected. Hired, Rejected and Withdrawn are final. Reject further changes and preserve the displayed outcome.
- **BR-05** On job deletion or moderation removal, mark the job unavailable and keep existing applications read-only for both parties while active and authorized. Block status changes and withdrawal even if still Pending.
- **BR-06** Account deletion immediately revokes access, removes personal details and files, takes down owned postings and preserves only anonymized read-only history for the other party. This overrides ordinary history access. Show only an opaque history reference, original application date and status. Exclude original identifiers, identifying free text, contact details, profiles and file links.
- **BR-07** Display and filter salaries only in PKR per month. Require 0 <= minimum salary <= maximum salary on postings and filters. Ranges match when they share at least one amount.
- **BR-08** During employer suspension hide previously open jobs, block new applications and make candidate history read-only. On reinstatement restore only previously open jobs still eligible under BR-02. Never reopen closed, removed, deleted or expired postings.
- **BR-09** Keep each submitted resume unchanged when the profile changes. Remove it when required by account deletion or applicable retention requirements.

### Non-functional requirements

| ID | Proposal area | Acceptance condition |
| --- | --- | --- |
| NFR-01 | Security | Validate input on the server even when form checks are skipped. Reject invalid values without changes. Verify every protected action against role, account state and ownership. Credentials never appear in public content or errors. |
| NFR-02 | Security | Validate file size, type and content on the server. Accept only PDF resumes up to 5 MB and PNG, JPG, JPEG or WebP company logos up to 2 MB. Reject oversized, empty, disguised or unsupported uploads before acceptance. Show limits before selection. Only the candidate and authorized reviewing employer can read submitted resumes. A company logo may appear publicly. |
| NFR-03 | Security | Review common web risks before release. User text must remain inert when displayed, malformed input must not change unrelated records, and unauthorized cross-site actions must leave data unchanged. |
| NFR-04 | Performance | Under the evaluation conditions below, at least 95% of page visits and search, filter, sort and page changes in each group show usable results within three seconds. |
| NFR-05 | Usability | Deliver an original, modern, professional interface with consistent typography, controls and navigation. Verify labeled fields, visible keyboard focus, keyboard completion, readable contrast and status cues beyond color at all evaluation widths. |
| NFR-06 | Usability | Show progress during waits, explanatory empty states and actionable field or service errors. Retain valid non-sensitive entries after validation failure. |
| NFR-07 | Reliability | After retries, concurrent actions and refreshes, both parties see the same saved outcome. No duplicate records, partial submissions or false confirmations are permitted. |
| NFR-08 | Maintainability | Keep account, posting, discovery, application, saving and moderation responsibilities separately documented. Reviewers must be able to trace each changed rule to its owner, affected workflows and verification evidence. |
| NFR-09 | Compatibility | Complete every story in the current stable versions of Chrome, Firefox and Edge. Record versions and evaluation date. |

### Key Entities *(include if feature involves data)*

- **Account** identifies a user by email, role and access state. Visitors have no account requirement.
- **Candidate profile** belongs to one candidate and holds professional details and a personal resume.
- **Company profile** belongs to an employer and identifies the company on its many postings.
- **Job posting** belongs to one employer and carries advertised terms, posting date, deadline and availability.
- **Application** links one candidate to one job with a submitted letter, resume, submission time and current status. Each side may have many applications across different pairs.
- **Saved job** privately links one candidate to one posting independently of any application.
- **Uploaded file** is a company logo, profile resume or submitted resume. Its purpose determines who may see it.

### Proposal traceability and team responsibilities

The supplied semester project brief is the scope baseline. Each AC suffix identifies the same numbered FR. The following groups cover the proposal in its original order.

| Proposal group | Requirements | Stories | Responsible contributor | Outcomes |
| --- | --- | --- | --- | --- |
| Authentication and profiles | FR-1.1-1.5 | 1, 2 | Mudasir Mujtaba Rana | SC-01, SC-04 |
| Job management and employer dashboard | FR-2.1-2.5 | 3, 4 | Muhammed Ahmed Waheed Muraad | SC-02, SC-04 |
| Search, filters, sorting, pagination and listings | FR-3.1-3.6 | 4 | Muhammed Musaab Bin Ahmed | SC-02, SC-05 |
| Applications and resume uploads | FR-4.1-4.9 | 5, 6 | Muhammed Shayan Waseem | SC-01, SC-03, SC-04 |
| Saved jobs | FR-5.1-5.4 | 8 | Muhammed Shayan Waseem | SC-03 |
| Administration | FR-6.1-6.5 | 7 | Mudasir Mujtaba Rana | SC-04 |

The permissions table covers all 19 proposed screens. NFR-01 through NFR-09 cover the six quality areas across all stories.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-01** At least 9 of 10 first-time candidates given a resume and cover letter can register, find a specified job and confirm submission unaided within five minutes. At least 8 rate the experience clear or very clear on a five-point scale.
- **SC-02** At least 9 of 10 employers with a company profile publish a supplied vacancy within three minutes. All expected matches appear exactly once in the controlled discovery scenarios.
- **SC-03** Across 50 paired simultaneous attempts each for applying and saving, every candidate-job pair yields exactly one record of the requested kind. All accepted decisions agree across views on refresh.
- **SC-04** Every prohibited role and ownership case is denied without disclosure or changes. In ten moderation trials, all removed jobs stop accepting applications and all suspended accounts lose protected access by the next action.
- **SC-05** Meet NFR-04 with at least 95 successes in 100 observations per action group. Complete all eight stories in each supported browser at 360, 768 and 1440 pixels wide without hidden actions or horizontal page scrolling.
- **SC-06** Reviewers can locate a scenario and responsible contributor for all 34 requirements and record evidence for every quality requirement before release.

## Assumptions

### Scope and exclusions

The semester release covers public discovery, candidate and employer workflows and administrator moderation. Both priorities are required. Exclude real-time messaging, video interviews, AI-based job matching, automated resume parsing, premium listings, payment integration and native mobile applications.

### Dependencies and evaluation defaults

- Evaluation requires a designated administrator outside public registration, synthetic users and postings, representative files and a consistent clock.
- Assume one role per account and one company profile per employer. Use exact category, location and type, inclusive posting dates, descending maximum salary for salary sorting and nearest deadline first for deadline sorting. Clearing filters preserves keywords.
- For file boundary tests, use decimal MB (1,000,000 bytes).
- Seed at least 1,000 jobs locally before testing discovery. Record hardware, operating system, browser version, dataset size and open count, network conditions, concurrent users, cache state and repeatable queries. Keep conditions fixed per run.
- For SC-05, time each action from navigation or selection until usable content or a valid empty state appears. Exclude upload transfer time. Record individual durations, count failures as misses and report the percentage within three seconds separately for page loads, searches, filtering, sorting and page changes.
