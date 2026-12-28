# Milestone acceptance and verification gates

All gates pending. Each implementation task requires a named contributor, requirement link, relevant automated checks and the following repository checks from root on a guarded synthetic environment. Record commit, environment, commands, outcomes, failures and skips in new docs/pndc/Pn.md evidence. A blocked, skipped or failing required check keeps the task open.

    dotnet build backend/JobBoard.slnx
    dotnet test backend/JobBoard.slnx --no-build
    npm.cmd --prefix frontend run build
    npm.cmd --prefix frontend run test -- --run

Include both C# applications in the solution from P2. Review staged paths, attribution, secrets, documentation, contracts and all eight principles. No prior outcome substitutes for execution.

## G1 — P1 analytics

- Check empty, one job, repeated skills, ties, cancellation, one worker and multicore. Compare full counts and rankings to a hand-counted fixture. No worker accesses EF. Peak active workers never exceed the cap. Demonstrate overlapping workers on multicore.
- Warm up both paths, alternate order over at least five timed pairs on identical small and large deterministic synthetic datasets. Exclude I/O. Report input size, seed, CPU, build mode, worker limit, observed peak, raw times, median, CPU time and sequential/parallel median ratio. No speedup threshold.
- Repeat 50 application pairs (201/409), 50 simultaneous save pairs (201/200), 50 decision pairs (200/409), withdrawal race and database winner checks. Confirm default pool 32 and explicit override.

## G2 — P2 service and encryption

- Record governance decision first. Demonstrate two separately stoppable processes, private-only binding, authenticated HTTP and denial for missing or untrusted identity. Public OpenAPI and frontend contracts remain equivalent.
- Upload synthetic PDF A, apply, replace with B and submit alternate C to another posting. Verify exact immutable bytes for authorized users, no plaintext PDFs in active storage and no reads by unrelated users, administrators without permission or revoked sessions.
- Check concurrent writes, nonce uniqueness across restart, key rotation, tampered content or metadata, wrong object key and missing key. Return no bytes on failure. Rehearse migration interruption, rerun, missing source, count and byte reconciliation and rollback.
- Simulate timeout, lost acknowledgement, rollback, service restart and erasure during outage. Verify bounded attempts, no duplicate or broken references, no orphan after grace and reconciliation, no live file deletion, preserved anonymous history and unaffected public discovery and logos.

## G3 — P3 observability

- Recreate stack from provisioning. A download must show a common trace ID with linked API server, outbound client and resume server spans in Jaeger. Inspect telemetry for private data.
- Generate successful and controlled failing traffic. Show both targets and all panels listed in architecture. Reconcile counts with known traffic over the same interval.
- Provision per-service availability alerts for down or absent target for 30 seconds and error alerts for over 5% 5xx across at least 20 requests in two minutes. Test both rules with disposable fixtures. Capture firing and resolved messages in local mail after recovery, including timestamps and service. Verify no external delivery.

## G4 — P4 final demonstration

- Repeat G1–G3 and common checks on the final revision. Run Postman and manual guest, candidate, employer and administrator journeys for US1–US8 including denials, anonymous history and responsive states on mobile, tablet and desktop.
- Record actual versus expected results, trace screenshots, encrypted round trips, dashboard and delivered alerts. Verify viva instructions on a clean setup. Every instructor row must link to passing evidence. Report any original open human or attribution gates separately without closing them.
