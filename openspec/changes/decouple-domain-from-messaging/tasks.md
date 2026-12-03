## 1. Design ports
- [x] 1.1 List every request-client usage in HumanResources and group by question asked
- [x] 1.2 Define ports in the Application/Domain contracts layer (`ICollaboratorAccessBridge`)

## 2. Implement
- [x] 2.1 Messaging adapters in Infrastructure (`CollaboratorAccessBridge`)
- [x] 2.2 Remove request-client parameters from `Collaborator`
- [x] 2.3 Update handlers to depend on `ICollaboratorAccessBridge`

## 3. Verify
- [x] 3.1 Domain project has no messaging reference
- [x] 3.2 Handler tests use substituted ports; `dotnet test` green (96 passing)
