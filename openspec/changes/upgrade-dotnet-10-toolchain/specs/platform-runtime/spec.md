## MODIFIED Requirements

### Requirement: Current dependency baseline (as-is, not target)
The solution SHALL target `net10.0` with `global.json` pinning SDK 10.x (`rollForward: latestFeature`), use EF Core 10 with the matching Npgsql provider, `FluentValidation` with `FluentValidation.DependencyInjectionExtensions`, a .NET 10 compatible OpenAPI/Swagger package, and the free, supported test runner packages. MassTransit, MediatR and FluentAssertions are unchanged by this requirement.

#### Scenario: Solution builds on the installed SDK
- **WHEN** `dotnet build OpenEcommerceCore.sln` runs with SDK 10 on Arch Linux
- **THEN** the build succeeds with zero errors

#### Scenario: Existing tests still pass
- **WHEN** `dotnet test` runs for Stock and UserAccess test projects
- **THEN** all previously passing tests still pass

#### Scenario: Containers use supported images
- **WHEN** the Dockerfile builds the API
- **THEN** it uses the .NET 10 SDK and ASP.NET runtime images
