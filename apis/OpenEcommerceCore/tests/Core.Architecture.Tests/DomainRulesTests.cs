using System;
using System.Linq;
using System.Reflection;
using NetArchTest.Rules;
using Shouldly;
using Xunit;

namespace Core.Architecture.Tests;

public class DomainRulesTests
{
    private static readonly Assembly[] AllAssemblies = new[]
    {
        typeof(Core.Modules.Shared.DependencyInjection).Assembly,
        typeof(Core.Modules.Stock.DependencyInjection).Assembly,
        typeof(Core.Modules.UserAccess.DependencyInjection).Assembly,
        typeof(Core.Modules.HumanResources.DependencyInjection).Assembly,
        typeof(Core.Modules.Customers.DependencyInjection).Assembly,
        typeof(Core.Modules.Ordering.DependencyInjection).Assembly,
        typeof(Core.Modules.Finance.DependencyInjection).Assembly,
        typeof(Core.Modules.Audit.DependencyInjection).Assembly,
        typeof(Core.Modules.Shipping.DependencyInjection).Assembly,
        typeof(Core.Modules.Invoicing.DependencyInjection).Assembly,
        typeof(Program).Assembly
    };

    [Fact]
    public void ArchitectureRule_OE_DOMAIN_001_NoEntityNameShouldContainDtoOrEntity()
    {
        // Enforces OE-DOMAIN-001: Strict prohibition of Dto/DTO or Entity suffix in domain entity type names
        foreach (var assembly in AllAssemblies)
        {
            var entityTypesWithForbiddenSuffix = assembly.GetTypes()
                .Where(t => t.Namespace != null && t.Namespace.Contains(".Domain.Entities", StringComparison.OrdinalIgnoreCase))
                .Where(t => t.Name.Contains("Dto", StringComparison.OrdinalIgnoreCase) || t.Name.EndsWith("Entity", StringComparison.OrdinalIgnoreCase))
                .Select(t => t.FullName)
                .ToList();

            entityTypesWithForbiddenSuffix.ShouldBeEmpty(
                $"Assembly {assembly.GetName().Name} violates OE-DOMAIN-001 with forbidden entity naming: {string.Join(", ", entityTypesWithForbiddenSuffix)}");
        }
    }

    [Fact]
    public void ArchitectureRule_NoTypeNameShouldContainPayload()
    {
        // Enforces prohibition of 'Payload' naming across the entire solution; use Dto/DTO instead
        foreach (var assembly in AllAssemblies)
        {
            var typesWithPayload = assembly.GetTypes()
                .Where(t => t.Name.Contains("Payload", StringComparison.OrdinalIgnoreCase))
                .Select(t => t.FullName)
                .ToList();

            typesWithPayload.ShouldBeEmpty(
                $"Assembly {assembly.GetName().Name} violates naming rules with Payload types: {string.Join(", ", typesWithPayload)}");
        }
    }

    [Fact]
    public void HumanResourcesDomain_ShouldNotDependOn_InfrastructureOrMessagingFrameworks()
    {
        var result = Types.InAssembly(typeof(Core.Modules.HumanResources.DependencyInjection).Assembly)
            .That()
            .ResideInNamespace("Core.Modules.HumanResources.Domain")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Core.Modules.HumanResources.Infrastructure",
                "MassTransit",
                "Wolverine")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"HumanResources domain has illicit infrastructure dependencies: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    public static IEnumerable<object[]> DomainAssemblies()
    {
        yield return new object[] { "Core.Modules.Stock", typeof(Core.Modules.Stock.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.UserAccess", typeof(Core.Modules.UserAccess.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.HumanResources", typeof(Core.Modules.HumanResources.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Customers", typeof(Core.Modules.Customers.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Ordering", typeof(Core.Modules.Ordering.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Finance", typeof(Core.Modules.Finance.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Audit", typeof(Core.Modules.Audit.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Shipping", typeof(Core.Modules.Shipping.DependencyInjection).Assembly };
        yield return new object[] { "Core.Modules.Invoicing", typeof(Core.Modules.Invoicing.DependencyInjection).Assembly };
    }

    [Theory]
    [MemberData(nameof(DomainAssemblies))]
    public void Domain_ShouldNotDependOn_ItsInfrastructureOrMessagingFrameworks(string moduleName, Assembly assembly)
    {
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(moduleName + ".Domain")
            .ShouldNot()
            .HaveDependencyOnAny(
                moduleName + ".Infrastructure",
                "MassTransit",
                "Wolverine")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"{moduleName} domain has illicit infrastructure dependencies: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Theory]
    [MemberData(nameof(DomainAssemblies))]
    public void Domain_ShouldNotReferenceEntityFrameworkCore(string moduleName, Assembly assembly)
    {
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespaceMatching("^" + moduleName.Replace(".", "\\.") + "\\.Domain(\\..*)?$")
            .ShouldNot()
            .HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"{moduleName} domain still references EF Core: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void SharedDomain_ShouldNotReferenceEntityFrameworkCore()
    {
        var result = Types.InAssembly(typeof(Core.Modules.Shared.DependencyInjection).Assembly)
            .That()
            .ResideInNamespaceMatching(@"^Core\.Modules\.Shared\.Domain(\..*)?$")
            .ShouldNot()
            .HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"Shared domain still references EF Core: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }
}
