# Feature Specification — PNDC extension

Planning draft · 2026-12-28 · Baseline e06e1d3 · Implementation requires separate approval.

[001](../001-job-board/spec.md) remains authoritative for all public behavior, actors, access rules, data retention and error contracts. This extension proposes one internal service boundary for the instructor's distributed systems requirement. See [architecture](architecture.md) for the decision awaiting review.

## User Scenarios & Testing

### User Story 1 — Compare job analytics (Priority P1)

As an evaluator I can compare sequential and bounded parallel analysis of the same public postings. Given a fixed input, when both modes run, then all category counts and skill frequencies match and both timings are shown. Independently test with a hand-counted sample and a large synthetic corpus.

### User Story 2 — Protect resumes across processes (Priority P2)

As a candidate I can replace my resume and apply without changing the file already submitted. Given two employers, when they request the snapshot, then only the owner of that job may retrieve it as an employer. The candidate retains existing access. Independently test two running processes, including a storage outage, account removal and recovery.

### User Story 3 — Observe a request and respond to outages (Priority P3)

As a local operator I can follow an authorized download across both processes. Given healthy services, when private storage stops, then a dashboard shows the outage, a local receiver records an alert and restoration produces a recovery notification. Test with synthetic traffic.

### User Story 4 — Prove course coverage (Priority P4)

As an examiner I can reproduce the four demonstrations and check the eight original workflows. Given a clean evaluation environment, when I follow the guide, then every instructor item links to source, automated checks and recorded results.

### Edge Cases

Empty input, equal counts, one CPU, cancellation, corrupt ciphertext, unknown key version, interrupted migration, lost write acknowledgements, stale sessions, deletion during outages, missing telemetry and recovery after restart must have explicit outcomes in [acceptance](acceptance.md).

## Requirements

### Functional Requirements

| ID | Required behavior |
|---|---|
| PN01 | Preserve the C# REST API, frontend, authentication, access rules, asynchronous I/O and existing database race guarantees. |
| PN02 | Compute deterministic per-category job counts and top skill frequencies sequentially and in bounded CPU parallel mode with isolated worker state. |
| PN03 | Report reproducible measured timings, observed concurrency and result equality, including slowdown if observed. |
| PN04 | Run private resume operations in one independently executable internal C# API, reachable only by authenticated service calls. |
| PN05 | Protect every private profile PDF and submission copy with authenticated AES-256-GCM, unique nonces, external versioned keys and verified transport. |
| PN06 | Migrate existing files reversibly with integrity checks. Preserve immutable snapshots, authorization, anonymous history, erasure and eventual cleanup. |
| PN07 | Bound waits and retries. Recover ambiguous and partial operations without duplicate records, inaccessible successful writes or plaintext fallback. |
| PN08 | Correlate both processes in one visualized distributed trace without sensitive payloads. |
| PN09 | Provide a reproducible local Compose stack with live health, throughput, latency, errors and runtime utilization for both services. |
| PN10 | Deliver automatic firing and resolved notifications locally without external recipients. |
| PN11 | Verify original and extended workflows and publish reproducible evidence, a viva guide and source map. |

### Key Entities

Read-only job projection, analytics summary, immutable encrypted PDF object, existing file references and pending removals, trace spans, metric series and alert events. No new user roles.

## Success Criteria

### Measurable Outcomes

- SC1 — Exact result equality on every benchmark run with a demonstrated worker bound and recorded times.
- SC2 — Every migrated synthetic PDF returns identical authorized bytes. Zero unauthorized reads, duplicate submissions or lost pending deletions in the fault matrix.
- SC3 — One linked two-process trace, live panels for both services and a delivered firing/recovery pair for each tested rule.
- SC4 — All seven instructor areas and eight original stories have passing current evidence before sign-off.

## Assumptions

Local semester demonstration with synthetic data and a multicore host. No new frontend screen, database schema, cloud account or public storage route. [Acceptance](acceptance.md) defines release gates.
