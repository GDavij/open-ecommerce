## 1. Setup
- [x] 1.1 Create `Core.Architecture.Tests` (xUnit + Shouldly + NetArchTest.Rules)

## 2. Rules
- [x] 2.1 Module-to-module independence (Stock, UserAccess, HumanResources, Shared)
- [x] 2.2 Domain does not depend on Infrastructure or messaging
- [x] 2.3 DbContext usage limited to owning module
- [x] 2.4 Strict NO-DTO naming rule (`OE-DOMAIN-001`)

## 3. Verify
- [x] 3.1 Run tests: all 9 architecture rules pass 100% green
- [x] 3.2 Wire into solution test suite (`OpenEcommerceCore.sln`)
