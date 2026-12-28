# PNDC extension tasks

P1 and P2 verified. P3 and P4 pending. T165 onward is a separate backlog. US labels refer to [extension stories](spec.md). Follow [plan](plan.md) and [acceptance](acceptance.md) for each item. Work in order with setup and foundational checks within each milestone. Draft tests first and close related tasks only after common checks pass. Record actual owners and reviewers at execution. P1 is independently demonstrable. Stop after T180 until further approval.

## P1 — Parallel processing

Entry requires P1 implementation approval. Independently verify US1 using G1.

- [X] T165 [US1] PN01 Record baseline, environment and races in docs/pndc/P1.md. (entry gate)
- [X] T166 [US1] PN02 Define equality, cancellation and cap tests in backend/JobBoard.Tests/Unit/JobAnalyticsTests.cs. (after T165)
- [X] T167 [US1] PN02 Implement deterministic sequential and partition-local reduction in backend/JobBoard.Api/Analytics/JobAnalytics.cs and verify rankings. (after T166)
- [X] T168 [US1] PN02 PN03 Add detached inputs and timed comparison in backend/JobBoard.Api/Analytics/AnalyticsDemo.cs and backend/JobBoard.Api/Program.cs. Verify normal startup. (after T167)
- [X] T169 [US1] PN01 Test both pool settings in backend/JobBoard.Tests/Unit/ConfigurationTests.cs and repeat four integration races. (after T168)
- [X] T170 [US1] PN03 PN01 Publish commands in README.md and G1 measurements and outcomes in docs/pndc/P1.md. (after T169)

## P2 — Resume microservice and encryption

Entry requires G1 and governance review before extraction. Independently verify US2 using G2.

- [X] T171 [US2] PN04 Record team decision in specs/002-pndc-extension/architecture.md and dependency compatibility in docs/pndc/P2.md. Resolve any required amendment before coding. (entry gate)
- [X] T172 [US2] PN04 PN05 PN06 PN07 Define identity, encryption, lifecycle and outage tests in backend/JobBoard.Tests/Integration/ResumeServiceTests.cs. (after T171)
- [X] T173 [US2] PN04 Add backend/JobBoard.ResumeService/JobBoard.ResumeService.csproj to backend/JobBoard.slnx. Configure private HTTPS, workload identity and readiness in backend/JobBoard.ResumeService/Program.cs. Test denied calls. (after T172)
- [X] T174 [US2] PN05 Implement authenticated envelopes and durable nonce reservation in backend/JobBoard.ResumeService/Storage/EncryptedResumeStore.cs. Verify external 256-bit keys, 96-bit nonce, 128-bit tag, version binding, rotation and integrity per data-model.md. (after T173)
- [X] T175 [US2] PN04 PN05 Implement validated immutable PUT, GET, DELETE and inventory in backend/JobBoard.ResumeService/Controllers/ResumesController.cs. Verify private OpenAPI and replay behavior. (after T174)
- [X] T176 [US2] PN07 PN04 Add authenticated backend/JobBoard.Api/FileStorage/ResumeClient.cs and register in backend/JobBoard.Api/Program.cs. Test cancellation, total timeout and bounded replay. (after T175)
- [X] T177 [US2] PN06 PN07 Adapt backend/JobBoard.Api/Services/ResumeSnapshot.cs, Apply.cs, CandidateProfile.cs and ApplicantReview.cs in that directory. Verify transactional rechecks and ownership. (after T176)
- [X] T178 [US2] PN06 PN07 Adapt backend/JobBoard.Api/FileStorage/Cleanup.cs and backend/JobBoard.Api/Services/AccountErasure.cs. Verify restart, orphan reconciliation, anonymous history and unchanged logos. (after T177)
- [X] T179 [US2] PN05 PN06 Add operator import in backend/JobBoard.ResumeService/Migration/ResumeImport.cs. Rehearse isolated cutover, byte checks, restart and rollback per architecture.md. (after T178)
- [X] T180 [US2] PN01 PN04 PN05 PN06 PN07 Record G2 in docs/pndc/P2.md and update README.md, docs/api.md and docs/deployment.md. Verify public contract parity. (after T179)

## P3 — Distributed tracing and monitoring

Entry requires G2. Independently verify US3 using G3.

- [ ] T181 [US3] PN08 PN09 Verify package and container compatibility in docs/pndc/P3.md. Define privacy and telemetry checks in scripts/Test-PndcTelemetry.ps1. (entry gate)
- [ ] T182 [US3] PN08 PN09 Instrument backend/JobBoard.Api/Program.cs and backend/JobBoard.ResumeService/Program.cs. Verify propagation, names, private metrics and sanitized labels. (after T181)
- [ ] T183 [US3] PN09 PN08 Add backend/JobBoard.Api/Dockerfile, backend/JobBoard.ResumeService/Dockerfile and compose.pndc.yaml with isolated networks, persistent storage and local tools. Check Jaeger spans and private ports. (after T182)
- [ ] T184 [US3] PN09 Configure infra/pndc/prometheus.yml and infra/pndc/grafana/dashboard.json with provisioning. Verify panels against synthetic traffic. (after T183)
- [ ] T185 [US3] PN10 Provision infra/pndc/grafana/alerts.yaml and local SMTP capture in compose.pndc.yaml. Verify both rule types fire and resolve. (after T184)
- [ ] T186 [US3] PN08 PN09 PN10 Recreate stack and record G3 traces, metrics and notifications in docs/pndc/P3.md. Document setup and shutdown in README.md. (after T185)

## P4 — Final PNDC verification

Entry requires G3. Independently verify US4 using G4.

- [ ] T187 [US4] PN01 PN11 Add synthetic role scenarios in docs/pndc/JobBoard.postman_collection.json and record original US1–US8 manual outcomes in docs/pndc/P4.md. (entry gate)
- [ ] T188 [US4] PN11 Repeat common checks and G1–G3 on final revision. Capture sanitized results and limitations in docs/pndc/P4.md. (after T187)
- [ ] T189 [US4] PN11 Write docs/pndc/viva.md with commands, inputs, expected outputs, recovery, paths, classes, methods and final line numbers. Rehearse from clean setup. (after T188)
- [ ] T190 [US4] PN11 Link evidence in specs/002-pndc-extension/traceability.md. Review G4, baseline preservation, attribution and outstanding gates in docs/pndc/P4.md. (after T189)
