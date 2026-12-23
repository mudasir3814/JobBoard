# T150 · NFR-02 and EC-15

ProfilesRulesTests covers content inspection for PDFs and images. The server limits resumes to 5,000,000 bytes and logos to 2,000,000 bytes. Reject malformed, empty, oversized and disguised content before updating the database. Use PDF and PNG/JPEG/WebP fixtures with their corresponding MIME types.

ProfilesContractTests verifies owner-only resume access, replacement and public validated logos. ApplicationsContractTests and ApplicantReviewContractTests cover separate snapshot bytes, replacement, alternate uploads, rollback and denied downloads. A posting removal retains authorized history. Account erasure removes letter and file references, suppresses former IDs and queues the unlinked bytes. ModerationContractTests recreates the host after a simulated storage failure and checks the profile PDF survives while the queued snapshot disappears. CleanupTests verifies referenced files are excluded. All passed against the guarded database.
