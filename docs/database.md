# PostgreSQL 17

The [full model](../specs/001-job-board/data-model.md) and [migration verification](verification/schema.md) describe fields, Identity dependents, audit columns, constraints and indexes. Use the README guarded InitialCreate migration locally. Normal startup does not apply migrations.

```mermaid
erDiagram
  AspNetUsers ||--o| Candidates : owns
  AspNetUsers ||--o| Companies : owns
  Companies ||--o{ Jobs : publishes
  Categories o|--o{ Jobs : classifies
  Candidates ||--o{ Applications : submits
  Jobs ||--o{ Applications : receives
  Candidates ||--o{ SavedJobs : saves
  Jobs ||--o{ SavedJobs : references
```

All ordinary postings require categories, including removed jobs. Only erased employer tombstones can lose their category. Salaries are nonnegative ordered monthly PKR values. Application and bookmark pairs are independently unique. Version checks guard concurrent updates. One live role is permitted per user.

Suspension invalidates sessions and temporarily hides listings. Posting removal freezes linked applications. Account erasure strips Identity dependents and personal data, removes private file references and stores only anonymous history for the surviving party. Restricted FKs retain the necessary keys. PendingFiles tracks retries until unused files are gone. After the last retained link disappears, eligible tombstones are pruned. See [tests](verification/files.md).
