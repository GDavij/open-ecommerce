using Core.API.Storefront;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class StorefrontCheckoutIdentityTests
{
    [Fact]
    public void Customer_id_is_stable_for_the_same_email()
    {
        var first = StorefrontCheckoutOrchestrator.CustomerIdFor("  Maria@Example.com ");
        var second = StorefrontCheckoutOrchestrator.CustomerIdFor("maria@example.com");
        first.ShouldBe(second);
        first.ShouldNotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("01310-100", 1310100)]
    [InlineData("01310100", 1310100)]
    [InlineData("", 0)]
    public void Zip_code_keeps_the_numeric_cep(string cep, int expected)
    {
        StorefrontCheckoutOrchestrator.ZipCodeFor(cep).ShouldBe(expected);
    }
}
