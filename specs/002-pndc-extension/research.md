# Design rationale

The December audit and [original plan](../001-job-board/plan.md) establish one API, local storage, PostgreSQL and request logs. [Race evidence](../../docs/verification/races.md) covers asynchronous contention. [M6](../../docs/verification/M6.md) records pool exhaustion and recovery. [M7](../../docs/verification/M7.md) records earlier builds and suites with outstanding human gates. Preserve their scope and status.

- Job.RequiredSkills and CategoryId already support a CPU histogram. A CLI mode avoids a public compute endpoint. Task.WhenAll on database calls would measure I/O.
- ResumeSnapshot already separates copies. Extracting PDFs alone keeps logos and relational ownership local. A second database, broker, gateway and general shared library add no required behavior.
- Use the platform AES-GCM implementation and mutual TLS for internal HTTP. Separate data keys from TLS credentials and JWT signing material. Avoid custom cryptographic implementations.
- Export directly to Jaeger and expose internal Prometheus scrape targets. Grafana can evaluate alerts and send to a loopback-restricted local mail capture container over the private network. No extra collector or external mail delivery required.
- During implementation check target framework, package support, transitive conflicts, OS support, OTLP ingestion, metric names, alert provisioning and container interoperability against official release documentation. Record the tested versions, lockfiles and image digests before acceptance.
