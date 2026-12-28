# G1 schema evidence

- Docker Compose probe jobboard-probe-fedcd91714e445fdb863eb581aac3d2a used a new disposable volume. Both restricted logins found pg_trgm and could not connect to the other database. Only jobboard_test had guard.test_target. Stopped probe without removing its volume.
- Repeated checks on jobboard-m1. PostgreSQL 17.12. All five TargetTests passed before migrations, including rejected development and production substitutes.
- Reviewed generated SQL for 14 RESTRICT foreign keys, pair uniqueness, salary and erased-category checks and three trigram indexes.
- Development local migration mode applied 20261222115540_InitialCreate. The second invocation reported the database was up to date. MigrationTests passed on the marked test database, comparing applied IDs across two calls and checking for pending changes.
- SchemaTests verified duplicate pairs, allowed distinct pairs, normalized email and single-role uniqueness, referenced category restrictions, invalid salaries and type, status, foreign keys, ordinary deletion versus erasure, repeat fixture counts, version increment and retained links. Synthetic data used rollback transactions only.
