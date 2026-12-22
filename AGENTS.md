# Job Board repository instructions

Read `.specify/memory/constitution.md` before planning, coding or reviewing changes.
It governs this four-person university project. Keep these instructions aligned with it.

## Protect existing work

- Never modify or delete `my-project/`, anything inside it, or `my-project.zip`.
  Keep formatters, generators, cleanup and other bulk operations away from both paths.
- Work on feature branches. Use focused commits linked to tasks and preserve actual
  authorship and co-authorship across all four contributors.
- Inspect staged files. Exclude credentials, secrets, personal data and generated builds.

## Follow GitHub Spec Kit

1. Use `$speckit-specify` for requirements and testable acceptance criteria.
   Use `$speckit-clarify` when behavior or permissions are unclear.
2. Use `$speckit-plan` for the technical design and check all eight principles.
3. Use `$speckit-tasks` to map requirements to files, tests and documentation.
4. Only scaffold or implement when requested and the preceding artifacts exist.
   Use `$speckit-implement` and preserve requirement and task links in changes and tests.
   Update specifications before changing agreed behavior.

## Apply the project constraints

- Keep React, Vite, Tailwind CSS and Lucide React in the presentation tier. Build an
  original, accessible interface with reusable components. Verify mobile, tablet and
  desktop layouts and validation, loading, empty and error states.
- Use C# and ASP.NET Core Web API with REST controllers, services and DTOs. Keep entities
  and Entity Framework Core access to PostgreSQL behind the API. Justify extra layers.
- Use ASP.NET Core Identity for password hashing and JWT for authentication. Keep secrets
  external. Validate requests, upload size, type and content on the server.
- Enforce role and ownership checks for employer postings, candidate applications and
  administrator moderation. Test denied access. Enforce one application per candidate
  and job in PostgreSQL and handle concurrent conflicts.
- Keep code readable. Synchronize README setup and run steps, models, decisions,
  endpoint documentation and OpenAPI/Swagger with changes.

## Verify before completion

Automate acceptance checks for every major feature. Run both builds and the xUnit and
Vitest suites before closing each implementation task. Use commands from the actual
project configuration. Record commands and outcomes. Keep tasks open for blocked,
skipped or failing required checks. Never report unexecuted checks as passed.

Document Postman and manual end-to-end verification with synthetic inputs, roles,
steps and expected outcomes. Record actual outcomes when executed. Check traceability,
documentation, attribution and constitution compliance before merge.
