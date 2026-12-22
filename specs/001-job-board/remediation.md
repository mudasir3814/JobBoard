# Job Board remediation record

All entries below are resolved in planning documents only. They do not certify an implementation, authorize M1 or mark any work complete. Paths are relative to specs/001-job-board.

| ID | Severity | Correction and evidence to check | Changed artifacts |
|---|---|---|---|
| I01 | High | BR-07 uses 0 <= minimum salary <= maximum salary. EC-12 retains inclusive overlap. | spec.md, tasks.md |
| D01 | High | T008 prepares the mount before T009 starts a fresh isolated probe. Preserve existing volumes. | tasks.md, quickstart.md |
| D02 | High | T011-T015 separate tool and project pins, generate both ecosystems' locks, then reproduce locked installs. | tasks.md, quickstart.md, research.md |
| D03 | High | T029-T033 isolate readiness and fault fixtures from business APIs. G1 verifies healthy and unavailable responses. | tasks.md, plan.md, quickstart.md, verification.md |
| S01 | High | Per-entity erasure allowlist, minimal restricted tombstones, credential revocation and durable cleanup in T018-T023 and T126-T127. | data-model.md, spec.md, tasks.md, verification.md |
| I02 | High | AnonymousHistory returns only opaque reference, date and status. Reject old ID access. | spec.md, data-model.md, contracts/api.md, contracts/frontend.md, plan.md, tasks.md, verification.md |
| I03 | High | Separate P, S, H, R and W records prove freezing and restoration without reversing terminal decisions. | spec.md, quickstart.md, verification.md, tasks.md |
| D04 | Medium | T025 checks actual connection and marker before test migration. T026 reuses the same guard. | tasks.md, quickstart.md, verification.md |
| D05 | Medium | T028 uses non-login test fixtures. T041 introduces Development-only authenticated provisioning. | plan.md, tasks.md, quickstart.md, verification.md |
| S02 | Medium | T039-T040 specify signing, claims, lifetime, state and version checks including rejection cases. | research.md, tasks.md, verification.md |
| S03 | Medium | T016 configures production headers at foundation time. T030 and T149 verify them. | research.md, plan.md, tasks.md, verification.md, quickstart.md |
| S04 | Medium | T052 introduces retries and orphan reconciliation, reused at T099 and T127. | research.md, plan.md, data-model.md, tasks.md, verification.md |
| A01 | Medium | Employer applicant lists use minimal ApplicantSummary or AnonymousHistory, with separate detail authorization. | contracts/api.md, contracts/frontend.md, tasks.md, verification.md |
| A02 | Medium | T017 standardizes item versions, strong ETags and refresh before explicit reconfirmation. | contracts/api.md, contracts/frontend.md, tasks.md, verification.md |
| A03 | Medium | T038 registration creates the candidate profile. T054 requires idempotent updates and controlled repair. | data-model.md, contracts/api.md, contracts/frontend.md, tasks.md, verification.md |
| T01 | Medium | Prepare independent cases, establish interfaces and doubles, then bind executable assertions. Distinguish expected failures from passes. | tasks.md, plan.md |
| T02 | Medium | T091 freezes the M4 dataset and methodology. T156 repeats them for M7 release comparison. | plan.md, tasks.md, verification.md |
| T03 | Medium | Ordered Compose configuration, initialization, target validation, migration, startup and test workflow. | quickstart.md, tasks.md, plan.md |
| L01 | Low | Separate current 16/16 document review from the superseded 15/16 result. | checklists/requirements.md, tasks.md |
| L02 | Low | Use portable ASCII separators in UTF-8 to avoid shell rendering artifacts. | spec.md, tasks.md |
| L03 | Low | Remove database table fragments and repetitive task wording without losing fields or checks. | tasks.md |
| L04 | Low | Name contracts, interfaces, tests, hooks, services and routes by domain. | tasks.md |
| L05 | Low | Add within-milestone commit examples. Only actual work determines authorship. | tasks.md |

## Post-remediation review

| ID | Status | Documentation resolution | Artifacts |
|---|---|---|---|
| N01 | Resolved | ERD and FK rules distinguish employer-erasure tombstones from ordinary postings, including ordinary deletion. T021-T024 cover mapping and checks. | data-model.md, tasks.md |
| N02 | Resolved | GET /categories returns unpaginated Category[] as a reference-data exception. T067 verifies the array shape. | contracts/api.md, tasks.md |
| N03 | Resolved | T106 verifies candidate confirmation and persisted snapshots. T118 verifies employer receipt and access. T119 requires both for AC-4.1. | tasks.md, verification.md |
| N04 | Resolved | Startup expectations distinguish the M1 shell from the M4 public homepage. | quickstart.md |

## Source verification

The earlier review mistook PowerShell output conversion for source corruption. Direct Git comparison showed valid Unicode less-than-or-equal signs and arrows in the committed document. I01 and L02 standardize portable spelling without changing the business rule.

## Verification boundary

Keep T001-T164 unchecked and all G1-G7 gates pending. The independent readiness probe is outside the 38 approved business operations. Run the next consistency review before authorizing implementation.
