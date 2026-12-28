# PNDC requirements traceability

All extension results pending. Audit ratings describe the starting point only. See [spec](spec.md), [tasks](tasks.md) and [gates](acceptance.md). P4 T187–T190 covers PN11 and all rows.

| Instructor area | Baseline evidence | Requirements | Tasks | Required proof |
|---|---|---|---|---|
| 1 C# REST | Program.cs, OpenApiTests | PN01 PN04 | T165 T173 T175 T180 | G2 and G4 public contract comparison and two C# hosts |
| 2 Concurrency and parallelism | Apply.cs, Save.cs, CandidateHistory.cs and race tests | PN01 PN02 PN03 | T165–T170 | G1 counts, timing, cap, database winners and pool checks |
| 3.1 Authentication and authorization | Session.cs, ActiveAccount.cs, SessionTests | PN01 PN04 PN06 | T171–T173 T176–T178 T180 | G2 identity denials, ownership, revocation and erasure |
| 3.2 Encryption | LocalFileStorage.Write raw bytes, HTTPS configured | PN05 PN06 PN07 | T172–T180 | G2 transport, ciphertext, rotation, migration and recovery |
| 4.1 Microservices | One current API and PostgreSQL Compose service | PN04 PN06 PN07 | T171–T180 T183 | G2 and G3 separate processes, authenticated traffic and independent outage |
| 5.1 Distributed tracing | ProblemMiddleware local identifier | PN08 | T181–T183 T186 | G3 linked Jaeger trace |
| 5.2 Monitoring and alerts | DatabaseReadiness and elapsed logs | PN09 PN10 | T181–T186 | G3 metrics, dashboards, alert and recovery receipts |

Use docs/pndc/P1.md through P4.md as future evidence locations. Link test methods and exact source lines at final review. Preserve [001 verification](../001-job-board/verification.md) separately.
