# T151 · NFR-07, SC-03 and EC-05

The integration host issues simultaneous HTTP requests with independent scoped EF contexts against PostgreSQL. No in-memory database is involved.

| Test | Observed |
|---|---|
| ApplicationsContractTests.FiftyPairedSubmissions | 50 pairs produced 50 distinct applications and independent snapshots |
| SavedJobsContractTests.FiftyConcurrentPairs | 100 requests launched together, one 201 and one 200 per job and 50 records |
| WorkflowTests.FiftyCompetingDecisionsPersistOneOutcome | 50 pairs of Hired and Rejected writes at the same version, each with one 200 and one 409. Fresh database reads agreed with the winner |
| ApplicantReviewContractTests | Withdrawal versus shortlist produced a single accepted update |

The existing pool default of 32 handled the burst. Explicit pool settings were left unchanged. WorkflowTests also refreshes both roles after suspension and compares history with employer counts.
