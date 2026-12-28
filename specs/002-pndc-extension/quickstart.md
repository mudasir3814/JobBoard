# Future evaluation sequence

These are planned checks. No new command is available until its milestone is implemented.

1. Follow [001 setup](../001-job-board/quickstart.md) on an isolated synthetic environment. Confirm guarded test database, local certificates, separate external key material and private disposable storage. Never use personal PDFs.
2. Run the [common gate](acceptance.md). Proposed P1 entry point from root: dotnet run --project backend/JobBoard.Api -- --analytics-demo. Record both modes on identical input.
3. P2 starts backend/JobBoard.ResumeService and backend/JobBoard.Api independently under configured identities. Exercise [private operations](contracts/resumes.md) through candidate upload, submission and owner download. Rehearse the [migration](architecture.md) on a copy.
4. After P3 provisioning, validate docker compose -f compose.yaml -f compose.pndc.yaml config --quiet then start that project with up -d. Use only isolated volumes. Follow G3 and record local notification timestamps. Restore healthy services and stop with down without volume deletion.
5. Repeat G4 from a clean checkout. Store sanitized evidence under docs/pndc/ and link actual source locations. Document exact tested environment and commands there.
