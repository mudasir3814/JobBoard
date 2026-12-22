# Phase 0 decisions

## Compatibility baseline

The planning machine reported SDK 11.0.101 and ASP.NET Core and .NET runtimes 10.0.16 and 11.0.1. Node, npm, psql and dotnet-ef were not found on PATH. No PostgreSQL service was detected. Inventory does not prove restore compatibility.

| Decision | Rationale | Alternative considered |
|---|---|---|
| C# 14, net10.0, serviced [SDK 10 LTS](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), ASP.NET Core Web API, Identity EF stores, JwtBearer, EF Core Design, dotnet-ef and MVC.Testing 10.0.x | Pin SDK 10 via global.json for consistent tooling and align Microsoft packages | Depending on the host's only SDK 11 would vary team builds |
| [PostgreSQL 17.x](https://www.postgresql.org/support/versioning/) and [Npgsql EF 10.0.x](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.0) | Same provider for development and relational tests | In-memory substitutes miss constraints and ILIKE |
| [Swashbuckle 10.x](https://www.nuget.org/packages/Swashbuckle.AspNetCore.SwaggerGen/10.0.1), [xunit.v3 3.2.2](https://www.nuget.org/packages/xunit.v3/3.2.2) with compatible VSTest adapter | Generate OpenAPI from controllers and verify actual HTTP responses | Hand-maintained runtime schemas drift |
| [Node 24 LTS](https://nodejs.org/en/blog/release/v24.11.0), bundled npm, JavaScript, [React and React DOM 19.2.x](https://react.dev/blog/2025/10/01/react-19-2), [Vite 8 and plugin-react 6](https://vite.dev/blog/announcing-vite8.html) | Stable client tooling for a single-page app | Server rendering adds a second server runtime |
| [Tailwind and Vite plugin 4.3.x](https://github.com/tailwindlabs/tailwindcss/releases), [Lucide React 1.x](https://lucide.dev/guide/react/), [React Router 7](https://reactrouter.com/upgrading/v6), [Axios 1](https://github.com/axios/axios/releases) | Shared styling, accessible icon labels, nested routes and a single request policy | Per-page styling and HTTP setup duplicate state |
| [Vitest 4.1.x](https://vitest.dev/blog/vitest-4-1), [React Testing Library 16.3.x](https://github.com/testing-library/react-testing-library/releases), DOM Testing Library 10 and jsdom 27 | Exercise accessible interactions with the Vite toolchain | Snapshot-only tests miss behavior |

Follow the first-restore and locked-restore sequence in quickstart.md. Keep tool and application dependencies separate. At M1 resolve supported, patched stable builds in these lines, verify peer ranges, restore/build/test on each development machine and commit package-lock.json, NuGet lock files and tool manifest. No preview packages. No dependency resolution occurred during planning.

## Session and trust decisions

Use Identity UserManager and password checks with lockout, unique normalized emails, roles assigned only by trusted code, and generic sign-in errors. A Development-only provisioning step creates the admin. Use HTTPS and [JWT bearer validation](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication) with a secret-store signing key, fixed algorithm (HS256 only, random key of at least 256 bits), issuer, audience, signature and lifetime checks. Issue 15-minute tokens with subject, role, unique token ID and current sessionVersion. Require signed tokens with exp, iat, sub, jti, role and sessionVersion. Check nbf when present, reject future issuance and use zero clock skew with a controlled UTC clock. No sensitive profile data. Keep only in React memory. Reauthenticate after reload or expiry. No refresh tokens or persistent browser storage.

Each protected request checks active account, role and sessionVersion against PostgreSQL before authorization. Logout increments version for all sessions. Suspension, reinstatement and deletion also increment it, so old tokens never revive. Recheck actor and owner state under lock before committing sensitive writes. Reject on lookup failure. A stateless token alone leaves a revocation window.

Only explicit Authorization headers authenticate requests. No ambient authentication cookies. Restrict CORS to configured frontend origins, no credentialed wildcard, no GET side effects. Escape text, forbid raw HTML, allow only HTTP(S) profile URLs, apply a restrictive production content security policy and keep tokens out of URLs and logs. In-memory credentials still require XSS prevention.

In M1 configure production headers on the UI host and applicable API responses. Use a same-origin production UI policy with default-src and script-src restricted to self, object-src and frame-ancestors set to none, base-uri restricted to self, and connect-src limited to the approved API. Add nosniff, no-referrer and HTTPS HSTS in production. Verify actual headers in M1 and M7. Keep development tooling exceptions out of production.

## Local files and consistency

Follow [OWASP upload guidance](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html). Inject IFileStorage over a non-executable directory outside wwwroot and the repo. Enforce streaming byte limits, extension, MIME, signature and structural PDF/image validation. Reject corrupt, mismatched and empty content. Use random opaque keys, exclusive creation, bounded image dimensions and generated download names. Authorize every read through controllers, serve PDFs as attachments with no-store and nosniff. Serve only active company logos with verified MIME and revalidation.

Write a validated new object before changing references. Copy the selected resume to a unique immutable snapshot before application commit. Rollback discards new files. Commit replacement before removing an old file. From M2 track pending removals durably and retry failures at startup and after changes, reconcile unreferenced staged files after a grace period. Revoke access immediately and verify actual erasure before marking cleanup complete. Avoid shared mutable paths, public resume URLs and cloud dependencies.

## Query choice

Compose Npgsql-translated filters and projected pages. [PostgreSQL trigram indexes](https://www.postgresql.org/docs/17/pgtrgm.html) support substring discovery without a separate search service. Compare execution plans with representative terms including short matches. Numbered offset pages support direct navigation at demonstration scale. A constant tie-breaker stabilizes unchanged data, while live changes require a fresh query.
