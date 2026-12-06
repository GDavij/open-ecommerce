# api-xml-documentation Specification

## Purpose
Specification of standard C# XML code documentation comments across public API controllers, endpoints, input commands, and response models to power interactive Swagger documentation and Bruno API Client specifications.

## Requirements

### Requirement: XML Documentation File Generation
All API and module projects SHALL enable `<GenerateDocumentationFile>true</GenerateDocumentationFile>` in their build configuration and suppress missing comment compiler warnings with `<NoWarn>$(NoWarn);1591</NoWarn>`.

#### Scenario: Build Artifacts Generation
- **WHEN** `dotnet build` is executed
- **THEN** an XML documentation file matching `$(AssemblyName).xml` is generated in `bin/Debug/net10.0/` for each project

### Requirement: Swagger XML Integration
The API runtime SHALL discover and include all `*.xml` files present in `AppContext.BaseDirectory` during Swagger/OpenAPI initialization.

#### Scenario: OpenAPI Schema Enrichment
- **WHEN** `/swagger/v1/swagger.json` is generated
- **THEN** endpoint summaries, descriptions, parameter explanations, and HTTP response codes defined in C# XML comments are embedded into the OpenAPI specification
- **AND** Bruno API Client import exhibits rich descriptive metadata for all 53+ endpoints

### Requirement: Controller Endpoint Coverage
All HTTP action methods across all 7 modules (`Stock`, `UserAccess`, `HumanResources`, `Customers`, `Ordering`, `Finance`, `Audit`) SHALL feature structured `/// <summary>`, `/// <param>`, and `/// <response>` XML doc comments.
