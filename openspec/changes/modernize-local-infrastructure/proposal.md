## Why
The compose file mounts host paths under `/var/coreapi/...` (needs root, not portable), uses unversioned `azurite` and `rabbitmq:3-management`, has no health checks and `depends_on` ignores readiness. A recruiter or contributor cannot run it with one command on a clean machine.

## What Changes
- Use named volumes instead of host paths.
- Pin image versions (PostgreSQL 17, a current RabbitMQ 4 management image, Azurite tag) after verifying tags.
- Add health checks and `depends_on: condition: service_healthy`; add RabbitMQ as an API dependency.
- Make the API container run on a .NET 10 image and expose a documented port.
- Keep secrets out of the repo: `.env.example` only, with a README quickstart.
- Out of scope: Kubernetes manifests, authentication changes.

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `platform-runtime`: local infrastructure requirement.

## Impact
`docker-compose.yml`, `Dockerfile`, `.env.example`, README quickstart. Depends on `upgrade-dotnet-10-toolchain`.
