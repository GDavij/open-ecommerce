## 1. Baseline evidence
- [x] 1.1 Record current state: confirm `dotnet build` fails with the SDK 6.0.0 pin and capture the error
- [x] 1.2 Install nothing: .NET 10.0.14 SDK, runtime and ASP.NET runtime are already installed via pacman

## 2. Retarget
- [x] 2.1 Replace `global.json` with SDK 10.x and `rollForward: latestFeature`
- [x] 2.2 Change `TargetFramework` to `net10.0` in all projects
- [x] 2.3 Fix `ProjectReference` paths that use Windows backslashes if they break on Linux

## 3. Packages
- [x] 3.1 Upgrade EF Core, EF Design, Relational and Npgsql EF provider to .NET 10 compatible versions
- [x] 3.2 Replace `FluentValidation.AspNetCore` with `FluentValidation` + `FluentValidation.DependencyInjectionExtensions` and update registrations
- [x] 3.3 Upgrade Swashbuckle to 6.6.2 (compatible with net10.0)
- [x] 3.4 Upgrade `Azure.Storage.Blobs` (12.23.0), `Microsoft.Extensions.Azure` (1.8.0), `JWT` (10.1.1)
- [x] 3.5 Upgrade `Microsoft.NET.Test.Sdk` (17.12.0), `xunit` (2.9.2), `xunit.runner.visualstudio` (2.8.2), `coverlet.collector` (6.0.2)

## 4. Verify
- [x] 4.1 `dotnet build` clean, no new warnings treated as errors
- [x] 4.2 `dotnet test` green for all 5 test projects (105 passing)
- [x] 4.3 Update Dockerfile base images to .NET 10 SDK and ASP.NET runtime
