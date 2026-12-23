# T149 · NFR-01, NFR-03 and SC-04

Reviewed Program, ActiveAccount, ProblemMiddleware, SecurityHeaders, frontend/public/_headers and the controller role boundaries. HTTPS production responses specify one-year HSTS, nosniff, no-referrer and a self-only script and connection policy with object and framing disabled. Apply the same headers on the static host. Production headers were reviewed locally, without publishing.

- AuthenticationContractTests and SessionTests exercise registration, denied roles, logout and live session checks. ModerationContractTests checks ten separate suspensions and ten posting removals. Old sessions stayed invalid on reinstatement. Administrator file access returned 403.
- Ownership checks in Jobs, Profiles, Applications, ApplicantReview and SavedJobs contract suites denied unrelated callers. Cross-origin preflight checks cover the configured origin and a different origin. CORS allows the listed API verbs, authorization, content type and version header only.
- The API limits each address to 120 requests per minute. ProblemMiddleware records request identifier, status, elapsed time and exception type. No application logging of request bodies, credentials or private bytes is required. Keep hosting and proxy logs equally restricted.
- React renders candidate and job text as content. Accessibility.test.jsx includes a literal markup regression. The server rejects extra JSON fields. ReadinessTests checks safe error responses and throttling.

Run the commands in M7.md. Use only synthetic accounts and keep exported evidence free of session values.
