# Tasks

- [x] Map the current API/consumers and record the feature/domain design.
- [x] Extract one domain-independent authenticated transport and focused API services grouped by domain/resource.
- [x] Migrate production callers, domain integrations and test injection seams; remove the all-domain client.
- [x] Preserve request/response, fallback, account/demo identity and role restrictions with meaningful regressions.
- [x] Pass Flutter application analysis, default/demo tests, web compilation and all eleven required backend suites.
- [x] Record the implementation decision and sanitised evidence; commit this spec locally only.

Android build/device acceptance is independent of this refactor and remains unclaimed. Existing bootstrap/Franca drafts and unrelated generated files stay outside the commit.

## Verified result

- Removed the 1,333-line all-domain client. Twelve domain/platform modules contain 29 focused resource services over shared `ApiTransport`; all 27 production client callers and nine domain-specific integrations are migrated. Domain-specific telemetry/push/SignalR live under Shipping; tenant state lives under Administration. API callers keep only relevant domain/resource dependencies.
- All 73 public resource method bodies, four private response mappings, seven authentication/HTTP methods and the driver-request helper match the original non-comment tokens/string contents after allowing transport delegation, formatting and optional trailing commas. See `evidence/verification.json`.
- 125/125 Flutter tests pass in both default and demo-enabled modes (24 additional regressions). Coverage includes all twelve API areas, request methods/routes/body fields and units, HR employment serialization, rejection/failure defaults, authorization-header ownership, shared transport and logout, plus existing profile-switch/in-flight identity and roster/widget behaviour. Architecture guards reject UI/other-domain dependencies; the final relative-import-aware guard update passed its focused 2/2 rerun.
- Application analysis is clean. Both normal and demo release web builds pass, including conditional platform adapters. Full-test-tree analysis encountered the five pre-existing dead-code/unused-import warnings; those unrelated tests are not rewritten by this refactor. Android Gradle/build/device acceptance is not claimed.
- 365/365 backend tests pass across eleven projects using the existing isolated verification databases and in-memory broker. PostgreSQL was temporarily started through Podman, readiness checked, and returned to its previous stopped state. No other app-stack service was started. Test-generated OpenAPI ordering/format churn was proven schema-equivalent and removed.
- Gabriel's Podman service-runtime preference is recorded in codebase rules and the architecture guide. Both existing Podman Compose configurations validate (`config --services`) without starting the full stack. This is configuration verification, not a containerised API startup/health acceptance or a completed zero-to-system bootstrap.
- `docs/frontend-architecture.md` documents the hybrid feature/domain structure and dependency direction. Existing shared wire models, StatefulWidget state, native normal account sign-in and the separate bootstrap/Franca package remain explicit future work. No new state-management package or backend API change.
- Commit this completed spec locally only; no remote push, production deployment, SDK/IDE/device modification, unrelated process shutdown or live external provider call.
