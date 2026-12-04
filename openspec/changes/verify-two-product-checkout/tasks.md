# Tasks

- [x] Review the public baseline, current local source and existing checkout contract.
- [x] Carry forward the validated unit test correction in the isolated delivery checkout.
- [x] Verify payment refusal with two products, stock restored, cart saved, and zero order or observed order event.
- [x] Verify a successful retry with two products, stock decremented, empty cart, persisted order and order events.
- [x] Record the isolated setup and results and obtain independent verification.

## Verification

The isolated ASP.NET TestServer run passed one test and skipped none. It used dedicated PostgreSQL and RabbitMQ with demo product fixtures, a test account, and the local payment authorizer. The compensated and paid attempts used the same customer and cart. The paid attempt verified that Wolverine observation detects both order events. It did not exercise a live payment provider or establish whether an individual event traversed the broker.

Earlier runs reproduced an unrouted brand creation command and a zero-row update for the second cart item. The passing run exercised the same public catalogue and cart endpoints after those fixes. The laboratory provisioned Stock and Customers from their EF models because the published baseline has incomplete clean-start migrations there. The Stock migration warning remains in that run's startup log. The repeatable clean-start path is a separate delivery checkpoint.

The independent rerun verified the laboratory isolation, rebuilt the integration test and passed one test, with zero failures or skips. It independently observed both reservations and corresponding releases by reservation ID, product and quantity, the unchanged cart and stock after refusal, and the two order events on the paid retry. It left the dedicated lab running for the backend suite.

The complete solution passed 374/374 across 11 test projects with the isolated checkout test enabled and without forcing `ASPNETCORE_ENVIRONMENT` for the entire test process. The first full run forced `Development`, which enabled development-only Web Push keys in a Shipping test that expects no keys. The Shipping project passed separately in its test environment (42/42), and the corrected full run passed with the TestServer selecting its own environment.
