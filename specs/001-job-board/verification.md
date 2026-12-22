# Verification matrix

Each row pairs the same numbered FR and AC in [spec.md](spec.md). For every row, run an xUnit HTTP integration test through WebApplicationFactory against an isolated migrated PostgreSQL 17 database, and a Vitest/React Testing Library test of the corresponding screen outcome. Group rows by the responsible contributor in the proposal. Use distinct accounts, synthetic files, independent fixtures and controlled time.

| Requirement | Scenario | Expected verification |
|---|---|---|
| FR-1.1 | AC-1.1 | Accounts - Registration, duplicate email and role allowlist |
| FR-1.2 | AC-1.2 | Accounts - Valid and invalid login, logout replay and dashboard redirect |
| FR-1.3 | AC-1.3 | Accounts - Company profile creation and updates, optional logo and wrong owner |
| FR-1.4 | AC-1.4 | Accounts - Candidate CRUD, optional education and resume replacement |
| FR-1.5 | AC-1.5 | Accounts - Reject public administrator role |
| FR-2.1 | AC-2.1 | Jobs - Publish all four types, required terms, salary and deadline boundaries |
| FR-2.2 | AC-2.2 | Jobs - Owned list and distinct counts including withdrawals |
| FR-2.3 | AC-2.3 | Jobs - Edit, close and delete independently, preserve history |
| FR-2.4 | AC-2.4 | Jobs - Anonymous and signed-in browse and details |
| FR-2.5 | AC-2.5 | Jobs - Foreign edit, close and delete leave row unchanged |
| FR-3.1 | AC-3.1 | Discovery - Mixed-case fragments in each search field and literal wildcard characters |
| FR-3.2 | AC-3.2 | Discovery - Exact filters, touching salary bounds and inclusive posting days |
| FR-3.3 | AC-3.3 | Discovery - Three sort orders and deterministic ties |
| FR-3.4 | AC-3.4 | Discovery - 25 records split 12/12/1 with back navigation |
| FR-3.5 | AC-3.5 | Discovery - Combined filters and reset preserving keyword |
| FR-3.6 | AC-3.6 | Discovery - Exclude all unavailable states at local midnight |
| FR-4.1 | AC-4.1 | Applications - T106 verifies required profile, letter, confirmation and persisted profile/override PDFs. T118 verifies employer receipt and access. T119 requires both sets of evidence |
| FR-4.2 | AC-4.2 | Applications - Paired concurrent inserts and retry after withdrawal |
| FR-4.3 | AC-4.3 | Applications - Private history matches persisted decision |
| FR-4.4 | AC-4.4 | Applications - Pending withdrawal and stale decision race |
| FR-4.5 | AC-4.5 | Applications - Only applicants for owned job |
| FR-4.6 | AC-4.6 | Applications - Relevant profile and snapshot access after replacement |
| FR-4.7 | AC-4.7 | Applications - Full transition matrix and final-state rejection |
| FR-4.8 | AC-4.8 | Applications - Earlier form after closure, suspension and expiry |
| FR-4.9 | AC-4.9 | Applications - Foreign list, detail, attachment and status denial |
| FR-5.1 | AC-5.1 | Saves - Save open job without applying or completing profile |
| FR-5.2 | AC-5.2 | Saves - Remove unavailable entry, application unchanged |
| FR-5.3 | AC-5.3 | Saves - Private page across sessions |
| FR-5.4 | AC-5.4 | Saves - Concurrent saves yield one pair |
| FR-6.1 | AC-6.1 | Administration - Current accounts without credentials |
| FR-6.2 | AC-6.2 | Administration - Suspend, reinstate, erase and protect admins |
| FR-6.3 | AC-6.3 | Administration - Review all employers and states |
| FR-6.4 | AC-6.4 | Administration - Remove fake posting and verify archive access |
| FR-6.5 | AC-6.5 | Administration - Old token denied immediately and after reinstatement |

## Stage-specific assertions

- G1 uses only the readiness and test-host cases in quickstart.md. Before migration prove target rejection and no writes on guard failure. Apply to verified test target twice. Repeat fixture initialization and verify no duplicate records.
- M2 reject unsigned, incorrectly signed, disallowed algorithm, wrong issuer or audience, expired, premature, missing claim, invalid subject, stale role or session version and revoked tokens. Exercise logout with multiple sessions and the 15-minute boundary. Repeat state checks after M6 suspension, reinstatement and deletion. Verify header policy during G1 and G7.
- Verify registration creates one empty profile. Repeat identical current-version PUT without mutation. Missing profile returns 409 and cannot create a new row. Test controlled repair and deleted-user refusal. For every V route test missing, stale and current versions from detail and list views, refresh and explicit reconfirmation.
- Exercise cleanup failure, retry and safe orphan reconciliation starting at M2, snapshot rollback at M5 and erasure at M6. Check raw affected rows against data-model.md. Assert exact AnonymousHistory fields and no original ID access. Verify active employer-only summaries separately.
- Use the five independent fixtures in quickstart.md steps 5-6. Record state before, during and after suspension. Distinguish ordinary job removal from account erasure. Never test suspension only on an already terminal record.

## Comparable performance runs

T091 captures the M4 discovery baseline. T156 repeats it for M7 release regression. Freeze a synthetic dataset of at least 1,000 postings, fixture clock, expected match counts, seed and checksum, query order and measurement settings in docs/verification/search.md. Reuse the same snapshot, browser, hardware, network, concurrency and cache policy. Measure all five groups below in both runs. Compare success rates and timing distributions. Record differences and rerun if conditions drift.

## Additional gates

- Unit-test validation, ownership policies, clock boundaries, availability and transition tables using xUnit. Exercise EC-01 through EC-16 individually, including stale versions and partial failures. Test rollback, interrupted confirmation and cleanup retries.
- NFR-01-03 and SC-04: exercise every protected endpoint as anonymous, wrong role, unrelated owner, suspended and deleted actor. Repeat ten moderation trials. Verify no private payloads or unintended writes. Verify inert text, CORS restrictions, direct invalid input and sanitized errors.
- Test every file format at the exact limit and one byte over, empty and mismatched content, denied download and failed replacement. Confirm removed files disappear from storage and logs contain no identifiers or secrets.
- NFR-07 and SC-03: run 50 independent simultaneous pairs each for applying and saving using separate connections. Query persisted counts and verify one pair each. Race a withdrawal against a decision and require one winner.
- NFR-04 and SC-05: record the spec's local environment fields and 100 individual action-to-usable-content timings per group (load, search, filter, sort, pagination). Count timeouts as misses. Require at least 95 within three seconds in each group. Inspect query plans for representative filters.
- NFR-05-06 and NFR-09: exercise all eight stories in current Chrome, Firefox and Edge at 360/768/1440 px. Check contrast, focus, keyboard-only dialogs, feedback, empty lists, skeletons, failure recovery and no clipping.
- SC-01 and SC-02: observe ten first-time candidates and ten employers with prepared company profiles. Require nine unaided candidate completions within five minutes, eight clarity ratings of 4/5 or higher and nine employer publications within three minutes. Compare all expected discovery matches once each.
- NFR-08 and SC-06: record FR, AC, task, owner, test path, environment, command, actual outcome and sanitized evidence in docs/verification. Check generated OpenAPI against contracts and run the Postman scenarios. Track skipped checks explicitly. No results claimed at planning time.
