# T152–T155 · Browser matrix

Windows local HTTPS, compiled Vite client, separate synthetic accounts per run. Widths are CSS pixels, height 900. Each row represents eight distinct story checks. The runner used Enter for links, buttons and confirmation dialogs, form filling, file selection, and programmatic focus. It checked field labels and document scroll width at 19 distinct routes. This is functional keyboard coverage, not a screen reader evaluation or an exhaustive visual review of every focus order.

| Browser | Width | US1 | US2 | US3 | US4 | US5 | US6 | US7 | US8 |
|---|---:|---|---|---|---|---|---|---|---|
| Chrome 158.0.8127.109 | 360 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Chrome 158.0.8127.109 | 768 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Chrome 158.0.8127.109 | 1440 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Edge 159.0.4402.78 | 360 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Edge 159.0.4402.78 | 768 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Edge 159.0.4402.78 | 1440 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Firefox 162.0.1 | 360 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Firefox 162.0.1 | 768 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |
| Firefox 162.0.1 | 1440 | Pass | Pass | Pass | Pass | Pass | Pass | Pass | Pass |

Use installed Chrome and Edge channels and Playwright Core's Firefox build. Versions identify the actual binaries tested. No claim of independent release-channel certification.

1. Register both ordinary roles. Sign in to all three dashboards. Check names, credential labels and role-specific navigation.
2. Save a company and a candidate profile with synthetic PDF.
3. Publish a remote job and verify it appears under Manage jobs.
4. From home, search by the unique title, open results and inspect the posting.
5. Submit a letter, confirm Pending and later check Hired on the candidate history.
6. Open Applicants, inspect the matching candidate and confirm Hire.
7. Suspend and reinstate the employer, then confirm posting removal.
8. Save on detail, revisit the private list and remove the card to reach the empty state.

The first Chrome tablet run raced the transition to details. Waiting for the Apply link before saving resolved it. Firefox exposed HTTP 400 on a bodyless PUT. The server now reads at most one byte when a body may be present, retaining rejection of nonempty requests. See SavedJobsContractTests.

The theme keeps ink on ivory, a high-contrast mint outline on the dark rail, wrapping badges and fixed mobile table columns. The shared list uses a reduced-motion-aware loading placeholder and neutral retry copy. Accessibility.test.jsx checks named inputs, focus and textual history states. Feedback.test.jsx covers timeout and retry. Applications.test.jsx checks retained letter text on interruption.
