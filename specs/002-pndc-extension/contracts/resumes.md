# Proposed private HTTP contract

Separate internal HTTPS listener. Require trusted mutual TLS and allow only the Job Board workload identity or a temporary authorized migration identity limited to import and verification. Validate server identity. Never forward browser tokens. Use opaque existing PDF key syntax, no paths. Main API validates uploads and ownership, service enforces PDF limits and content validation before storage. Reuse 001 limits. No personal metadata in responses.

| Operation | Successful result | Failure behavior |
|---|---|---|
| PUT /internal/v1/resumes/{key} with PDF | 201 after atomic publish, 204 for identical retry | 409 for different content, no overwrite, 400/413/415 for invalid input |
| GET /internal/v1/resumes/{key} | 200 authenticated PDF bytes, no-store | 404 absent, safe failure on integrity or key errors |
| DELETE /internal/v1/resumes/{key} | 204 even if absent | transient failure leaves removal pending |
| GET /internal/v1/resumes?before=...&cursor=... | bounded page of aged keys and next cursor | fail closed on invalid cursor |
| GET /health/ready on private operations listener | 200 for usable key material and writable volume | 503 otherwise |

Reject untrusted callers before file access. Use one stable generated key per logical write, atomic create, compare existing content on repeat. Proposed total five-second budget including at most one delayed retry for transient transport or 503 failures on replayable operations. Propagate cancellation. No retry for authorization, conflict, validation or integrity errors. Reconcile ambiguous outcomes. Preserve [public status and problem contracts](../../001-job-board/contracts/api.md), including safe 500 for unexpected dependency failures. Never expose internal addresses or keys.
