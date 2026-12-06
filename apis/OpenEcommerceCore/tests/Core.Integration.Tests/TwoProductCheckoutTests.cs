using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Wolverine;
using Wolverine.Tracking;
using Xunit;

namespace Core.Integration.Tests;

public class TwoProductCheckoutTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string CheckoutPath = "/api/ordering/v1/Orders/checkout";

    [IsolatedCheckoutFact]
    public async Task PaymentRefusal_ReleasesBothReservations_AndAllowsSuccessfulRetry()
    {
        using var client = factory.CreateClient();
        using var token = await client.GetFromJsonAsync<JsonDocument>("/api/system/v1/dev-token");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", token!.RootElement.GetProperty("token").GetString());

        var customerId = Guid.NewGuid();
        var label = customerId.ToString("N");
        var brandId = await CreateFixture(client, "/api/stock/v1/Brands", new { name = $"Checkout acceptance {label}" });
        var first = await CreateProduct(client, brandId, $"Checkout acceptance A {label}", quantity: 1);
        var second = await CreateProduct(client, brandId, $"Checkout acceptance B {label}", quantity: 2);
        FixtureProduct[] products = [first, second];
        var before = await ReadInventory(client, products);

        foreach (var product in products)
        {
            using var added = await client.PostAsJsonAsync("/api/ordering/v1/Cart/items", new
            {
                customerId,
                productId = product.Id,
                productName = product.Name,
                unitPrice = product.Price,
                quantity = product.Quantity
            });
            added.StatusCode.ShouldBe(HttpStatusCode.OK, "POST cart item");
        }

        var originalCart = await ReadCart(client, customerId);
        originalCart.Items.Select(item => (item.ProductId, item.Quantity)).ShouldBe(
            products.Select(product => (product.Id, product.Quantity)), ignoreOrder: true);

        var (refused, refusalActivity) = await Checkout(client, customerId, "Decline", HttpStatusCode.BadRequest);
        refused.Success.ShouldBeFalse();
        refused.Status.ShouldBe("PaymentDeclined");
        refused.OrderId.ShouldBeNull();
        refused.FailureReason.ShouldBe("Payment authorization declined by payment provider.");

        var reserved = refusalActivity.FindEnvelopesWithMessageType<StockReservedIntegrationEvent>()
            .Select(envelope => (StockReservedIntegrationEvent)envelope.Message!).ToArray();
        reserved.Select(item => (item.ProductId, item.Quantity)).ShouldBe(
            products.Select(product => (product.Id, product.Quantity)), ignoreOrder: true);
        reserved.Select(item => item.ReservationId).Distinct().Count().ShouldBe(products.Length);

        var released = refusalActivity.FindEnvelopesWithMessageType<StockReservationReleasedIntegrationEvent>()
            .Select(envelope => (StockReservationReleasedIntegrationEvent)envelope.Message!);
        released.Select(item => (item.ReservationId, item.ProductId, item.Quantity)).ShouldBe(
            reserved.Select(item => (item.ReservationId, item.ProductId, item.Quantity)), ignoreOrder: true);
        refusalActivity.FindEnvelopesWithMessageType<OrderPlacedIntegrationEvent>().ShouldBeEmpty();
        refusalActivity.FindEnvelopesWithMessageType<OrderPaidIntegrationEvent>().ShouldBeEmpty();
        (await ReadInventory(client, products)).ShouldBe(before);
        var preservedCart = await ReadCart(client, customerId);
        preservedCart.Id.ShouldBe(originalCart.Id);
        preservedCart.Subtotal.ShouldBe(originalCart.Subtotal);
        preservedCart.Items.ShouldBe(originalCart.Items, ignoreOrder: true);
        (await ReadOrders(client, customerId)).ShouldBeEmpty();

        var (paid, paymentActivity) = await Checkout(client, customerId, "CreditCard", HttpStatusCode.OK);
        paid.Success.ShouldBeTrue();
        paid.Status.ShouldBe("Paid");
        paid.OrderId.ShouldNotBeNull();
        var stored = (await ReadOrders(client, customerId)).ShouldHaveSingleItem();
        stored.Id.ShouldBe(paid.OrderId.Value);
        stored.CustomerId.ShouldBe(customerId);
        stored.PaymentStatus.ShouldBe("Captured");
        stored.TotalAmount.ShouldBe(originalCart.Subtotal);
        stored.Items.Select(item => (item.ProductId, item.Quantity)).ShouldBe(
            products.Select(product => (product.Id, product.Quantity)), ignoreOrder: true);

        var after = await ReadInventory(client, products);
        for (var index = 0; index < products.Length; index++)
        {
            after[index].Units.ShouldBe(before[index].Units - products[index].Quantity);
            after[index].Available.ShouldBe(before[index].Available - products[index].Quantity);
            after[index].Reserved.ShouldBe(before[index].Reserved);
        }

        (await ReadCart(client, customerId)).Items.ShouldBeEmpty();
        var placed = paymentActivity.FindSingleTrackedMessageOfType<OrderPlacedIntegrationEvent>();
        placed.OrderId.ShouldBe(stored.Id);
        placed.CustomerId.ShouldBe(customerId);
        var captured = paymentActivity.FindSingleTrackedMessageOfType<OrderPaidIntegrationEvent>();
        captured.OrderId.ShouldBe(stored.Id);
        captured.CustomerId.ShouldBe(customerId);
    }

    private async Task<(CheckoutOrderResponse Result, ITrackedSession Activity)> Checkout(
        HttpClient client, Guid customerId, string paymentMethod, HttpStatusCode expectedStatus)
    {
        CheckoutOrderResponse? result = null;
        async Task Submit(IMessageContext _)
        {
            using var response = await client.PostAsJsonAsync(CheckoutPath, new
            {
                customerId,
                shippingStreet = "Rua da Consolação 500",
                shippingNeighbourhood = "Consolação",
                shippingState = "SP",
                shippingCity = "São Paulo",
                shippingZipCode = 1310000,
                paymentMethod
            });
            response.StatusCode.ShouldBe(expectedStatus, $"POST checkout with {paymentMethod}");
            result = await response.Content.ReadFromJsonAsync<CheckoutOrderResponse>();
        }

        var activity = await factory.Services.TrackActivity(TimeSpan.FromSeconds(15)).ExecuteAndWaitAsync(Submit);
        return (result.ShouldNotBeNull(), activity);
    }

    private static async Task<FixtureProduct> CreateProduct(HttpClient client, Guid brandId, string name, int quantity)
    {
        const decimal price = 25m;
        var id = await CreateFixture(client, "/api/stock/v1/Products", new
        {
            brandId,
            name,
            ean = Random.Shared.NextInt64(1_000_000_000_000, 9_999_999_999_999).ToString(),
            price,
            stockUnitCount = 5,
            tagsIds = Array.Empty<Guid>(),
            measurements = Array.Empty<object>(),
            technicalDetails = Array.Empty<object>(),
            otherDetails = Array.Empty<object>()
        });
        return new FixtureProduct(id, name, price, quantity);
    }

    private static async Task<Guid> CreateFixture(HttpClient client, string route, object fixture)
    {
        using var response = await client.PostAsJsonAsync(route, fixture);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, $"POST {route}");
        using var json = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var resource = json!.RootElement.GetProperty("resource").GetString().ShouldNotBeNull();
        return Guid.Parse(resource[(resource.LastIndexOf('/') + 1)..]);
    }

    private static async Task<Inventory[]> ReadInventory(HttpClient client, FixtureProduct[] products)
    {
        using var catalog = await client.GetFromJsonAsync<JsonDocument>("/api/stock/v1/Catalog");
        var inventory = catalog!.RootElement.GetProperty("products").EnumerateArray()
            .ToDictionary(
                item => item.GetProperty("id").GetGuid(),
                item => new Inventory(item.GetProperty("stockUnitCount").GetInt32(),
                    item.GetProperty("reservedUnitCount").GetInt32(), item.GetProperty("availableStock").GetInt32()));
        return products.Select(product => inventory[product.Id]).ToArray();
    }

    private static async Task<ShoppingCartResponse> ReadCart(HttpClient client, Guid customerId) =>
        (await client.GetFromJsonAsync<ShoppingCartResponse>($"/api/ordering/v1/Cart?customerId={customerId}"))
            .ShouldNotBeNull();

    private static async Task<OrderResponse[]> ReadOrders(HttpClient client, Guid customerId) =>
        (await client.GetFromJsonAsync<OrderResponse[]>($"/api/ordering/v1/Orders?customerId={customerId}"))
            .ShouldNotBeNull();

    private sealed record FixtureProduct(Guid Id, string Name, decimal Price, int Quantity);
    private sealed record Inventory(int Units, int Reserved, int Available);
}

internal sealed class IsolatedCheckoutFactAttribute : FactAttribute
{
    public IsolatedCheckoutFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("OPEN_ECOMMERCE_ISOLATED_CHECKOUT") != "1")
            Skip = "Requires the dedicated checkout acceptance instance.";
    }
}
