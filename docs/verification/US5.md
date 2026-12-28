# US5 • T094–T106 • 2026-12-23

Candidate side of AC-4.1, AC-4.2, AC-4.3, AC-4.4 and AC-4.8. Both builds passed. xUnit 57/57 and Vitest 30/30. Employer receipt is deferred to T118 and G5 under N03.

## Reproduction and evidence

Use the README local services and two fresh synthetic accounts. Complete the employer company and publish four open roles. Chrome automation used API setup for these fixtures, then exercised the following UI.

1. Sign in as Candidate. Enter full name, headline and skills, leaving education and experience blank. Save and upload a synthetic PDF. Profile saved.
2. Discover the first job by title and choose Apply now. Submit a letter with the profile resume. Repeat with a different PDF on job two. Each request returned 201, displayed confirmation and appeared as Pending in My applications.
3. Use a third job for withdrawal. Confirm withdrawal and verify Withdrawn. Application forms and candidate history fit 360, 768 and 1440 px. Replace the profile PDF with a third document. Retain the first two applications for US6.
4. In Postman use the candidate bearer with /api/v1. POST /jobs/{id}/applications on job four with multipart coverLetter and no resume returned 201. GET /candidate/applications returned 200. POST /candidate/applications/{id}/withdraw with quoted If-Match version 1 returned 200. Resubmitting job three returned 409. The collection ran locally through Newman without exporting credentials.

ApplicationsContractTests verified 50 simultaneous pairs on separate HTTP requests. Every pair produced one 201 and one 409. Exactly 50 rows and 50 snapshots plus the profile PDF remained. Profile replacement left the two selected snapshots byte-identical in isolated storage. Other checks covered invalid and oversized PDFs, missing fields, foreign access, stale tags, final withdrawal, and job closure, deletion, removal, expiry and employer suspension. RTL verified interrupted confirmation recovery and anonymous rendering.
