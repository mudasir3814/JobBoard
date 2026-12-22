# Candidate profile maintenance • T054

A 409 profile_missing requires support. Never repair on login, GET, PUT or upload.
Stop concurrent maintenance. Confirm backups and recovery options first. Restore recoverable content through authorized maintenance rather than creating an empty record.

For a confirmed integrity gap, begin a PostgreSQL transaction, lock the affected AspNetUsers row and its Identity role membership FOR UPDATE, and recheck Active state, Candidate membership and absence of CandidateProfile. Abort on any discrepancy including suspension or deletion. Only after confirming no recoverable data, insert one empty profile with the same user ID, empty skills, null optional fields, UTC audit times and version 1. Verify the row and role again before commit. Roll back on any conflict. Record a non-identifying outcome and verify the owner can load the profile.
