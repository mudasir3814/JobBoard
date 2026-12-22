# T005 stable registry selections

Node 24.24.0, npm 11.21.3. React and DOM 19.2.9, Vite 8.4.5, plugin-react 6.4.0, Tailwind and Vite plugin 4.3.5, Lucide React 1.95.0, React Router 7.18.8, Axios 1.22.0, Vitest 4.1.12, Testing Library React 16.3.3 and DOM 10.4.2, jsdom 27.4.0.

SDK 10.0.405, Microsoft web and EF packages and dotnet-ef 10.0.16, Npgsql EF 10.0.4, Swashbuckle 10.3.1, xunit.v3 3.2.2, VSTest adapter 3.1.5, Microsoft.NET.Test.Sdk 18.13.0. PostgreSQL 17 index sha256:1b1eb5b6a5814539681da4115da7c68dba070af277f94e0a771b05d3b2ff4b3a. Check peer and advisory results on restore.

M1 restores pinned Microsoft.Bcl.Cryptography 10.0.16 explicitly after initial NuGet advisory GHSA-jhxf-6qff-p2jg on transitive 10.0.2. Repeated transitive audit reported no vulnerable packages in the solution. npm install and ci reported no vulnerabilities. PostgreSQL server 17.12 verified in the container.
