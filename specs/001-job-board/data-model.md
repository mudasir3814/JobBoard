# Data model and integrity

PostgreSQL 17 via one IdentityDbContext and Npgsql migrations. UUID primary key id unless stated. All domain rows including users carry createdAt and updatedAt timestamptz in UTC and version bigint incremented on change for optimistic concurrency. Required unless marked ? or explicitly cleared by the erasure policy below. Use text for strings, text[] for skill sets, boolean flags, numeric(14,2) for monthly PKR. Trim input, reject blank required text and empty skill entries. File keys are unique opaque text references outside the web root.

```mermaid
erDiagram
  AspNetUsers ||--o| CompanyProfile : owns
  AspNetUsers ||--o| CandidateProfile : owns
  AspNetUsers ||--o{ AspNetUserRoles : has
  AspNetRoles ||--o{ AspNetUserRoles : grants
  AspNetUsers ||--o{ AspNetUserClaims : has
  AspNetUsers ||--o{ AspNetUserLogins : has
  AspNetUsers ||--o{ AspNetUserTokens : has
  AspNetRoles ||--o{ AspNetRoleClaims : has
  CompanyProfile ||--o{ Job : publishes
  JobCategory |o--o{ Job : classifies
  CandidateProfile ||--o{ JobApplication : submits
  Job ||--o{ JobApplication : receives
  CandidateProfile ||--o{ SavedJob : saves
  Job ||--o{ SavedJob : referenced
```

## Identity and ownership

ApplicationUser maps to AspNetUsers. Use Identity UUID user and role keys. Require unique normalized email for live accounts and unique normalized username. Email doubles as username. Identity manages passwordHash, securityStamp, concurrencyStamp, confirmation flags, optional phone, lockoutEnd?, failure count and two-factor fields. Add state (Active, Suspended, Deleted) and sessionVersion bigint default 0. Deleted users have no login credentials or contact data.

- AspNetRoles(id, name, normalizedName unique, concurrencyStamp). Seed Candidate, Employer and Administrator. AspNetUserRoles(userId FK, roleId FK) composite PK and unique userId for one role per live account.
- AspNetUserClaims and AspNetRoleClaims use integer PK id, respective userId or roleId FK and claimType, claimValue text. AspNetUserLogins uses composite text PK (loginProvider,providerKey), providerDisplayName? and userId FK. AspNetUserTokens uses composite PK (userId FK,loginProvider,name), value? text. Keep standard Identity schema even for unused login options. Remove user-side dependents explicitly on erasure.
- CompanyProfile uses userId as PK/FK to employer. name, description, location, website? and logoKey?. First three nonblank before publishing. Validate website as absolute HTTP(S).
- CandidateProfile uses userId as PK/FK to candidate. fullName?, headline?, skills (default empty), education?, experience?, resumeKey?. Require name, headline, at least one skill and valid profile resume at application time, even with an override.
- Create an empty CandidateProfile with candidate registration so saved jobs always have a valid parent before profile completion. Load its version before editing. A missing row is an integrity error. Only a controlled maintenance repair may restore an empty row after confirming an active Candidate, no existing row and no recoverable content under a transaction lock. Never recreate erased accounts. Allow nullable profile content for incomplete profiles and erased tombstones. Require company core fields on normal profile saves. Prevent clearing mandatory company fields on an existing publisher.

## Posting and association tables

| Entity | Columns beyond common fields | Constraints |
|---|---|---|
| JobCategory | name text, normalizedName text | unique normalizedName, restrict deletion while referenced |
| Job | companyId FK CompanyProfile, categoryId? FK JobCategory, erasedAt? timestamptz, title, description, location, jobType, minSalary, maxSalary, requiredSkills text[], deadlineDate date, postedAt timestamptz, state, closedAt?, removedAt? timestamptz | minSalary >= 0 and maxSalary >= minSalary, nonempty skills, jobType in full-time, part-time, internship, remote |
| JobApplication | candidateId FK CandidateProfile, jobId FK Job, coverLetter?, resumeKey?, status, historyRef? UUID unique, anonymizedAt? timestamptz | UNIQUE(candidateId,jobId), require letter and independent snapshot until erased, createdAt is submission time |
| SavedJob | candidateId FK CandidateProfile, jobId FK Job | UNIQUE(candidateId,jobId) |
| PendingFileRemoval | storageKey text unique, attempts integer | internal cleanup only, clear after verified deletion |

The optional category end in the ERD exists only for erased job tombstones. Enforce a RESTRICT foreign key to JobCategory and a database check allowing exactly two cases:

- Ordinary posting: erasedAt is null and categoryId is present and valid. This includes expired, closed, removed and ordinarily deleted postings.
- Erased tombstone: erasedAt is set, state is Deleted and categoryId is null. Only the employer account-erasure transaction sets this timestamp. Deleted state alone never permits a missing category.

## Lifecycle and transactions

- Publish Open with a deadline on or after today's Karachi date. Store the calendar date, derive the exclusive UTC cutoff from next local midnight in Asia/Karachi. Never convert that date as UTC midnight. Persist Open, Closed, Deleted or Removed. Derive expiry at read and submission time. Edit open jobs only, never change postedAt. Closed and expired postings stay reviewable. Deleted or moderator-removed postings disappear from public and management lists, preserving authorized read-only applications. Saved unavailable jobs remain removable.
- Suspension hides jobs and freezes candidate history for that employer. Reinstatement removes only the suspension condition. Require active account for all protected actions. No implicit administrator file access.
- Status is checked text default Pending. Pending and Shortlisted can switch to each other or become Hired or Rejected. Only the submitting candidate may change Pending to Withdrawn. No outgoing transitions from any final state. Enforce read-only overrides first. Count distinct submissions including withdrawals.
- Use short transactions with consistent lock order (involved users sorted by UUID, profiles, job, application). Recheck versions, ownership, deadline, profile and availability after locking. A stale decision or withdrawal returns 409. A unique collision rolls back the insert. Return conflict for duplicate application or fetch the existing save. Never recreate withdrawn applications.
- Use RESTRICT for historical FKs. Account erasure follows the field policy below. Deleting or moderating a posting alone never triggers account erasure.

## Account erasure policy (BR-06)

In one locked transaction revoke sessions, disable access, remove personal content and enqueue physical file removal. Reject credentials and tokens for both missing and Deleted users. Never serialize internal tombstones. Remove rows with no remaining links in dependent-first order. Where links require tombstones, retain only the following internal data plus row version and technical audit timestamps. Use explicit state-dependent nullability and checks in the initial migration. Live records retain all normal validation.

| Record | Retain internally | Erase or disable |
|---|---|---|
| ApplicationUser | UUID, Deleted state, incremented sessionVersion only while required by FKs | Null username, normalized username, email, normalized email, phone, password hash, security and concurrency stamps and lockout date. Reset confirmation flags, two-factor, lockout flags and failure count. Remove all user claims, logins, tokens and role memberships. Preserve shared roles and role claims. |
| CandidateProfile | userId FK only when needed for history | Null name, headline, education, experience and resume key. Empty skills. Queue profile PDF. |
| CompanyProfile | userId FK only when needed by historical jobs | Null name, description, website, location and logo key. Queue logo. |
| Job of erased employer | id, companyId, erasedAt and Deleted state only for linked applications or unavailable saves | Clear title, description, location, category, type, both salaries, skill list, posted date, deadline and lifecycle dates. Exclude from management and discovery. Unrelated jobs and shared categories remain unchanged. |
| JobApplication involving erased account | Internal PK and pair FKs, status, application date, erasure time and fresh random historyRef unrelated to public IDs | Null letter and resume key, queue snapshot, clear precise submission time by reducing createdAt to the start of its Karachi calendar day. Never return original IDs or joined profile or posting content. Remove when neither party remains. |
| SavedJob | Other candidates' unavailable saves remain removable via job key only | Delete erased candidate's saves. Never expose a deleted user or company key. |
| PendingFileRemoval | Unique opaque key, attempts and technical metadata until verified removal | No filenames or owner data. Remove queue entry after success. |

Before commit collect every affected key. Prevent reads immediately even on unlink failure. Reuse the M2 retry worker and verify physical disappearance separately. Do not erase a surviving candidate's independent profile file. No audit payloads with personal data. If an erased profile tombstone exists, the active-account repair path must never touch it.

## Search and indexes

Share one active query for listings, details and submission checks. Require Open, unexpired and active employer. Apply literal escaped ILIKE substring over title OR company name OR description. AND exact category, location and type, inclusive salary overlap (job maximum >= requested minimum and job minimum <= requested maximum), and posting dates converted to half-open UTC bounds from Karachi days. Skip absent bounds.

Order by postedAt descending, maxSalary descending or deadlineDate ascending, each followed by id ascending. Count and project one page in a consistent read snapshot with AsNoTracking, Skip and Take. Use 12 by default. Never materialize all jobs. Index FKs, (companyId,postedAt), (jobId,status), (candidateId,createdAt) on applications and saves as applicable. Add partial Open indexes (postedAt DESC,id), (maxSalary DESC,id), (deadlineDate,id), (categoryId,location,jobType). Use pg_trgm GIN on title, description and company name. Verify with EXPLAIN ANALYZE on synthetic data before adding further indexes.
