using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NetArchTest.Rules;
using Shouldly;
using Xunit;

namespace Core.Architecture.Tests;

public class PersistenceRulesTests
{
    private static readonly Dictionary<string, Assembly> Modules = new()
    {
        ["Core.Modules.Stock"] = typeof(Core.Modules.Stock.DependencyInjection).Assembly,
        ["Core.Modules.UserAccess"] = typeof(Core.Modules.UserAccess.DependencyInjection).Assembly,
        ["Core.Modules.HumanResources"] = typeof(Core.Modules.HumanResources.DependencyInjection).Assembly,
        ["Core.Modules.Customers"] = typeof(Core.Modules.Customers.DependencyInjection).Assembly,
        ["Core.Modules.Ordering"] = typeof(Core.Modules.Ordering.DependencyInjection).Assembly,
        ["Core.Modules.Finance"] = typeof(Core.Modules.Finance.DependencyInjection).Assembly,
        ["Core.Modules.Audit"] = typeof(Core.Modules.Audit.DependencyInjection).Assembly,
        ["Core.Modules.Shipping"] = typeof(Core.Modules.Shipping.DependencyInjection).Assembly,
        ["Core.Modules.Invoicing"] = typeof(Core.Modules.Invoicing.DependencyInjection).Assembly
    };

    public static IEnumerable<object[]> ContextNamespaces()
    {
        foreach (var moduleName in Modules.Keys.OrderBy(name => name))
        {
            yield return new object[] { moduleName, moduleName + ".Infrastructure.Contexts" };
        }
    }

    [Theory]
    [MemberData(nameof(ContextNamespaces))]
    public void DbContext_ShouldNotBeUsedOutsideItsModule(string owner, string contextNamespace)
    {
        var outsiders = Modules
            .Where(pair => pair.Key != owner)
            .Select(pair => pair.Value)
            .ToArray();

        var result = Types.InAssemblies(outsiders)
            .ShouldNot()
            .HaveDependencyOn(contextNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"{contextNamespace} is referenced outside {owner}: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }
}
