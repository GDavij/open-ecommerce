## 1. Convert
- [x] 1.1 Count baseline: record number of passing tests before the change (96 passing)
- [x] 1.2 Replace `FluentAssertions` package with `Shouldly` in all test projects
- [x] 1.3 Convert `.Should().Be/BeTrue/NotBeNull/Contain/Throw...` assertions to Shouldly equivalents

## 2. Verify
- [x] 2.1 `dotnet test` shows the same passing count (96 passing)
- [x] 2.2 `grep -r FluentAssertions` returns nothing
