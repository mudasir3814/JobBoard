# Data and state changes

No new PostgreSQL tables. Existing Job.CategoryId and Job.RequiredSkills feed ephemeral aggregates. CandidateProfile.ResumeKey, JobApplication.ResumeKey and PendingFileRemoval.StorageKey retain their meanings. Preserve the [001 model](../001-job-board/data-model.md) including anonymous history and erasure rules.

Each PDF key identifies one immutable object. Its authenticated envelope carries format version, key version, 96-bit nonce, ciphertext and 128-bit authentication tag. Bind object key and format/key versions as associated data. Use a platform AES-GCM implementation with a fresh nonce per encryption under each external 256-bit data key. For the single storage writer reserve nonces durably before use with a per-key monotonic counter, never roll back the counter or reuse a key after uncertain counter recovery. Rotate to a fresh key before restoring writes after such a recovery. Retain read keys for older versions. Reject malformed envelopes, missing keys and failed authentication before releasing any bytes.

State transitions: staged → referenced → pending removal → absent. A failed stage can become an orphan for reconciliation. The API owns reference state. Storage owns atomic file publication and deletion. Migration checkpoints are restricted operator data. Metrics and traces contain no business records.
