<!--
Sync Impact Report (remove after review before committing)
Version change: unratified template -> 1.0.0
Modified principles: none. All eight principles are new.
Added principles: Spec-Driven Development, Technology Stack, Architecture, Security,
User Interface, Testing and Quality, Git and Collaboration, Documentation.
Added sections: Core Principles, Roles and Resource Boundaries, Development and Review,
Governance.
Removed sections: none.
Deferred placeholders: none.
-->
# Job Board Constitution

## Core Principles

### I. Spec-Driven Development

The team MUST use GitHub Spec Kit throughout development. Before coding, define numbered
requirements, measurable acceptance criteria, a technical plan and implementation tasks.
Each task MUST reference its requirements and identify affected code and verification.
Link changes and tests back to those identifiers so an evaluator can trace a requirement
through implementation to evidence. Update the specification first when behavior changes.

### II. Technology Stack

The team MUST use the following shared stack to keep local setup and evaluation reproducible.

- Build the frontend with React, Vite, Tailwind CSS and Lucide React.
- Build the backend in C# with ASP.NET Core Web API.
- Persist data in PostgreSQL through Entity Framework Core.
- Use ASP.NET Core Identity for accounts and JWT for API authentication.
- Describe the API with OpenAPI and expose interactive documentation through Swagger.
- Use xUnit for backend tests, Vitest for frontend tests and Postman for API verification.

### III. Architecture

Maintain three client-server tiers. React MUST handle presentation and call the API.
The API MUST enforce business rules and mediate all database access. PostgreSQL MUST
enforce persistent data constraints. Keep HTTP handling in modular controllers, business
logic in services, persistence models in entities and public contracts in DTOs.
Use RESTful resource URLs, standard HTTP methods, meaningful status codes and consistent
error responses. Any additional architectural layer MUST address a documented requirement
and explain its cost to the four-person team.

### IV. Security

The API MUST validate inputs, authenticate protected requests and check both role and
resource ownership on the server. Use ASP.NET Core Identity for password hashing.
Never hardcode credentials or authentication secrets. Load them from external configuration.
Validate uploads on the server against documented size limits, allowed types and actual
file content before storage. Restrict downloads to authorized users.

Prevent duplicate applications with a database uniqueness constraint on candidate and job.
Handle concurrent duplicates as a documented conflict. A retry MUST never create a second
application. These controls protect candidate data even when clients bypass the interface.

### V. User Interface

The team MUST create an original, professional, modern job board using reusable React
components and consistent typography, spacing, colors and interaction patterns.
Verify desktop, tablet and mobile layouts. Provide clear inline validation, loading
feedback, useful empty states and actionable error messages. Each workflow MUST support
keyboard navigation, visible focus, labeled controls, readable contrast and feedback
that does not rely on color alone.

### VI. Testing and Quality

Every major feature MUST have automated tests covering its acceptance criteria, including
relevant failure and access-denial cases. Before marking any implementation task complete,
run and verify both backend and frontend builds and the xUnit and Vitest suites.
Record commands, results and failures. A failed, blocked or skipped required check keeps
the task open. Never claim a test passed unless it ran and passed.

Document repeatable manual Postman and end-to-end checks with setup, role, synthetic data,
steps, expected outcomes and actual results when run. Manual checks complement automation.

### VII. Git and Collaboration

Use feature branches and meaningful, focused commits. Preserve accurate authorship for all
four team members, including co-author attribution for shared work. Link contributions
to tasks so individual work can be evaluated. Never commit credentials, personal data
or generated build files. Never modify or delete the existing `my-project/` directory,
its contents or `my-project.zip`. Exclude both from bulk edits, generation and cleanup.

### VIII. Documentation

Maintain a README with prerequisites, installation, safe configuration examples, database
setup, execution and test instructions. Document models, relationships, constraints,
API endpoints, permissions and architectural decisions with their rationale.
Update affected documentation and OpenAPI contracts in the same change as implementation.
Use descriptive names, focused functions and comments explaining non-obvious decisions
so university evaluators can follow the code.

## Roles and Resource Boundaries

Feature specifications MUST identify the actor, resource and permitted operations.

- Employers post jobs and manage their own postings. Limit application access to authorized
  actions on their jobs.
- Candidates search jobs and apply. Scope access to their own application records.
- Administrators moderate users and postings through explicitly authorized operations.

Define public access and moderation exceptions explicitly. Deny unspecified protected
operations. Include cross-account and wrong-role checks for protected workflows.

## Development and Review

1. Specify user scenarios and acceptance criteria. Clarify material ambiguities before planning.
2. Check the technical plan against all eight principles. Record data constraints, API
   contracts, UI states and test coverage applicable to the feature.
3. Break the plan into traceable tasks before implementation. Include verification and
   documentation work in the task list.
4. Before merge, reviewers MUST check requirement links, build and test evidence, manual
   verification instructions, documentation, attribution and the scope of changed files.
   Resolve violations before merge.

## Governance

This constitution governs repository practice. Keep `AGENTS.md` consistent with it.
Review compliance during planning and before merge. A conflicting plan MUST be revised
or the constitution amended before affected implementation proceeds.

Propose amendments in writing with rationale, affected principles, impact on existing
work and migration steps. Record team approval in the review history before adoption.
Update the version, amendment date and affected guidance together. Preserve the original
ratification date. Use MAJOR for incompatible changes or principle removals, MINOR for
new principles or materially expanded guidance and PATCH for editorial clarifications.

**Version**: 1.0.0 | **Ratified**: 2026-12-22 | **Last Amended**: 2026-12-22
