## Why
The solution targets `net6.0` (end of support) and `global.json` pins SDK 6.0.0, so it does not build with the installed .NET 10 SDK. Every other modernisation depends on a buildable, supported baseline.

## What Changes
- Retarget all projects from `net6.0` to `net10.0` (LTS) and replace the `global.json` pin with SDK 10.x using `rollForward: latestFeature`.
- Upgrade Microsoft packages (EF Core, Npgsql EF provider, DI abstractions, Extensions.Azure) to their .NET 10 compatible releases.
- Replace the deprecated `FluentValidation.AspNetCore` with `FluentValidation` + `FluentValidation.DependencyInjectionExtensions`.
- Upgrade Swashbuckle (or move to built-in OpenAPI) so Swagger works on .NET 10.
- Upgrade test infrastructure packages that are free and compatible (xunit runner, Test SDK, coverlet).
- Out of scope: swapping MassTransit, MediatR or FluentAssertions (separate changes), adding authentication changes, behaviour changes.

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `platform-runtime`: dependency baseline and SDK pin change.

## Impact
All `.csproj` files, `global.json`, `Dockerfile` base images, `docker-compose.yml` build, EF migrations snapshots (regenerate only if the provider requires it). Depends on nothing. Blocks every other change.
