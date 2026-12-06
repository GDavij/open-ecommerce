## Why

The normal Compose file uses fixed global container names and host ports. A clean acceptance run must coexist with existing local data and services. An empty Stock database rejects the current migration snapshot, and Customers has no migrations.

## What Changes

- Provision a uniquely named Podman pod with private runtime parameters and protected, disposable databases.
- Generate an isolated Keycloak realm import with a loopback issuer and exact Web and Linux callbacks.
- Create the current Stock and Customers models in empty, positively identified lab databases.
- Document offline frontend builds, start, verification, shutdown and the existing-database migration boundary.

## Scope

This change adds local acceptance tooling. Canonical Stock and Customers migration repair requires an inventory of deployed schemas and history. The application bootstrap and versioned realm remain outside this change.
