using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ApprovalDouble;
using Microsoft.AspNetCore.Builder;
using LogisticsDouble;
using Microsoft.AspNetCore.Mvc.Testing;
using PaymentDouble;
using ScenarioControl;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class ScenarioForcingTests
{
    [Fact]
    public void Feature_flag_wins_over_the_database_row()
    {
        var decision = ScenarioForcing.Resolve("payment", true, "approve", "decline", "Development");
        decision.Forced.ShouldBeTrue();
        decision.Source.ShouldBe("feature-flag");
        decision.Approved.ShouldBeFalse();
        decision.CallsNetwork.ShouldBeFalse();
    }

    [Fact]
    public void Database_row_forces_when_no_flag_is_set()
    {
        var decision = ScenarioForcing.Resolve("logistics", true, "dispatch", null, "Testing");
        decision.Forced.ShouldBeTrue();
        decision.Source.ShouldBe("database");
        decision.Approved.ShouldBeTrue();
        decision.TrackingNumber.ShouldStartWith("QA-LOG-");
    }

    [Fact]
    public void Production_refuses_forcing()
    {
        var decision = ScenarioForcing.Resolve("approval", true, "decline", "decline", "Production");
        decision.Forced.ShouldBeFalse();
        decision.Source.ShouldBe("refused-outside-local");
    }

    [Fact]
    public void Sqlite_row_round_trips()
    {
        var path = Path.Combine(Path.GetTempPath(), $"oe-scenario-{Guid.NewGuid():N}.db");
        var store = new SqliteScenarioControl(path);
        store.Set(ScenarioServices.Payment, true, "decline");
        var decision = store.Resolve(ScenarioServices.Payment, null, "Development");
        decision.Forced.ShouldBeTrue();
        decision.Scenario.ShouldBe("decline");
        decision.Source.ShouldBe("database");
        File.Delete(path);
    }
}

public class ScenarioDoubleJourneyTests
{
    [Fact]
    public async Task Checkout_shipment_and_approval_follow_the_local_doubles()
    {
        var database = Path.Combine(Path.GetTempPath(), $"oe-scenario-{Guid.NewGuid():N}.db");
        var store = new SqliteScenarioControl(database);
        store.Set(ScenarioServices.Payment, true, "decline");
        store.Set(ScenarioServices.Logistics, true, "dispatch");
        store.Set(ScenarioServices.Approval, true, "decline");

        var payment = await Start(PaymentHost.Build(Args(database)));
        var logistics = await Start(LogisticsHost.Build(Args(database)));
        var approval = await Start(ApprovalHost.Build(Args(database)));
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ScenarioDoubles:Database", database);
            builder.UseSetting("ScenarioDoubles:Payment", payment.Url);
            builder.UseSetting("ScenarioDoubles:Logistics", logistics.Url);
            builder.UseSetting("ScenarioDoubles:Approval", approval.Url);
        });

        try
        {
            (await payment.Client.GetAsync("/healthz")).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await logistics.Client.GetAsync("/healthz")).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await approval.Client.GetAsync("/healthz")).StatusCode.ShouldBe(HttpStatusCode.OK);

            var client = factory.CreateClient();
            var tokenResponse = await client.GetAsync("/api/system/v1/dev-token");
            tokenResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
            using var tokenJson = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                tokenJson.RootElement.GetProperty("token").GetString());

            (await client.PostAsync("/api/system/v1/Database/reset", null)).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await client.PostAsync("/api/system/v1/Database/seed", null)).StatusCode.ShouldBe(HttpStatusCode.OK);

            var product = await ReadFirstAvailableProduct(client);
            var customerId = Guid.NewGuid();
            await AddItem(client, customerId, product);

            var declined = await Checkout(client, customerId, null);
            declined.StatusCode.ShouldBe(HttpStatusCode.BadRequest, declined.Body);
            declined.Status.ShouldBe("PaymentDeclined");
            declined.FailureReason.ShouldBe("Forced by scenario double (database): decline");

            store.Set(ScenarioServices.Payment, true, "approve");
            var paid = await Checkout(client, customerId, null);
            paid.StatusCode.ShouldBe(HttpStatusCode.OK, paid.Body);
            paid.Status.ShouldBe("Paid");
            var shipment = await WaitForShipment(client, paid.OrderId);
            shipment.GetProperty("trackingNumber").GetString().ShouldStartWith("QA-LOG-");

            var flaggedCustomer = Guid.NewGuid();
            await AddItem(client, flaggedCustomer, product);
            var flagged = await Checkout(client, flaggedCustomer, "decline");
            flagged.StatusCode.ShouldBe(HttpStatusCode.BadRequest, flagged.Body);
            flagged.FailureReason.ShouldBe("Forced by scenario double (feature-flag): decline");

            var managerId = Guid.NewGuid();
            var denied = await client.PostAsJsonAsync($"/api/finance/v1/FinanceAuthorizations/{Guid.NewGuid()}/approve", new
            {
                amount = 25m,
                buyingManagerId = managerId,
                buyingManagerName = "Local Buyer"
            });
            var deniedBody = await denied.Content.ReadAsStringAsync();
            denied.StatusCode.ShouldBe(HttpStatusCode.OK, deniedBody);
            using (var deniedJson = JsonDocument.Parse(deniedBody))
            {
                deniedJson.RootElement.GetProperty("status").GetString().ShouldBe("Denied");
                deniedJson.RootElement.GetProperty("denialReason").GetString()
                    .ShouldBe("Forced by scenario double (database): decline");
            }

            var approveRequest = new HttpRequestMessage(
                HttpMethod.Post,
                $"/api/finance/v1/FinanceAuthorizations/{Guid.NewGuid()}/approve")
            {
                Content = JsonContent.Create(new
                {
                    amount = 25m,
                    buyingManagerId = managerId,
                    buyingManagerName = "Local Buyer"
                })
            };
            approveRequest.Headers.Add(ScenarioServices.ApprovalHeader, "approve");
            var approved = await client.SendAsync(approveRequest);
            var approvedBody = await approved.Content.ReadAsStringAsync();
            approved.StatusCode.ShouldBe(HttpStatusCode.OK, approvedBody);
            using (var approvedJson = JsonDocument.Parse(approvedBody))
                approvedJson.RootElement.GetProperty("status").GetString().ShouldBe("Approved");

            var catalogResponse = await client.GetAsync("/api/system/v1/qa-integrations");
            using var catalog = JsonDocument.Parse(await catalogResponse.Content.ReadAsStringAsync());
            var names = catalog.RootElement.EnumerateArray()
                .Select(item => item.GetProperty("service").GetString())
                .ToArray();
            names.ShouldContain("payment-double");
            names.ShouldContain("logistics-double");
            names.ShouldContain("approval-double");
            foreach (var item in catalog.RootElement.EnumerateArray())
                item.GetProperty("callsNetwork").GetBoolean().ShouldBeFalse();
        }
        finally
        {
            await payment.App.StopAsync();
            await logistics.App.StopAsync();
            await approval.App.StopAsync();
            await payment.App.DisposeAsync();
            await logistics.App.DisposeAsync();
            await approval.App.DisposeAsync();
            if (File.Exists(database))
                File.Delete(database);
        }
    }

    [Fact]
    public async Task Feature_flags_force_payment_logistics_and_finance_without_a_database_row()
    {
        var database = Path.Combine(Path.GetTempPath(), $"oe-scenario-flags-{Guid.NewGuid():N}.db");
        _ = new SqliteScenarioControl(database);

        var payment = await Start(PaymentHost.Build(Args(database)));
        var logistics = await Start(LogisticsHost.Build(Args(database)));
        var approval = await Start(ApprovalHost.Build(Args(database)));
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ScenarioDoubles:Database", database);
            builder.UseSetting("ScenarioDoubles:Payment", payment.Url);
            builder.UseSetting("ScenarioDoubles:Logistics", logistics.Url);
            builder.UseSetting("ScenarioDoubles:Approval", approval.Url);
        });

        try
        {
            var client = factory.CreateClient();
            var tokenResponse = await client.GetAsync("/api/system/v1/dev-token");
            tokenResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
            using var tokenJson = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                tokenJson.RootElement.GetProperty("token").GetString());

            (await client.PostAsync("/api/system/v1/Database/reset", null)).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await client.PostAsync("/api/system/v1/Database/seed", null)).StatusCode.ShouldBe(HttpStatusCode.OK);

            var product = await ReadFirstAvailableProduct(client);
            var declinedCustomer = Guid.NewGuid();
            await AddItem(client, declinedCustomer, product);
            var declined = await Checkout(client, declinedCustomer, "decline");
            declined.StatusCode.ShouldBe(HttpStatusCode.BadRequest, declined.Body);
            declined.FailureReason.ShouldBe("Forced by scenario double (feature-flag): decline");

            var paidCustomer = Guid.NewGuid();
            await AddItem(client, paidCustomer, product);
            var paid = await Checkout(client, paidCustomer, "approve", "dispatch");
            paid.StatusCode.ShouldBe(HttpStatusCode.OK, paid.Body);
            paid.Status.ShouldBe("Paid");
            var shipment = await WaitForShipment(client, paid.OrderId);
            shipment.GetProperty("trackingNumber").GetString().ShouldStartWith("QA-LOG-");
            shipment.GetProperty("carrierName").GetString().ShouldBe("Scenario Logistics Double");

            var managerId = Guid.NewGuid();
            var denied = await SendApproval(client, managerId, "decline");
            denied.Status.ShouldBe("Denied");
            denied.DenialReason.ShouldBe("Forced by scenario double (feature-flag): decline");

            var approved = await SendApproval(client, managerId, "approve");
            approved.Status.ShouldBe("Approved");
            approved.DenialReason.ShouldBeNull();
        }
        finally
        {
            await payment.App.StopAsync();
            await logistics.App.StopAsync();
            await approval.App.StopAsync();
            await payment.App.DisposeAsync();
            await logistics.App.DisposeAsync();
            await approval.App.DisposeAsync();
            if (File.Exists(database))
                File.Delete(database);
        }
    }

    private static string[] Args(string database) =>
    [
        "--environment", "Development",
        "--urls", "http://127.0.0.1:0",
        $"--ScenarioDoubles:Database={database}"
    ];

    private static async Task<RunningDouble> Start(WebApplication app)
    {
        await app.StartAsync();
        var url = app.Urls.Single();
        return new RunningDouble(app, new HttpClient { BaseAddress = new Uri(url) }, url);
    }

    private static async Task AddItem(HttpClient client, Guid customerId, CatalogProduct product)
    {
        var added = await client.PostAsJsonAsync("/api/ordering/v1/Cart/items", new
        {
            customerId,
            productId = product.Id,
            productName = product.Name,
            unitPrice = product.Price,
            quantity = 1
        });
        added.StatusCode.ShouldBe(HttpStatusCode.OK, await added.Content.ReadAsStringAsync());
    }

    private static async Task<CheckoutResult> Checkout(
        HttpClient client,
        Guid customerId,
        string? paymentFlag,
        string? logisticsFlag = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/ordering/v1/Orders/checkout")
        {
            Content = JsonContent.Create(new
            {
                customerId,
                shippingStreet = "Rua da Consolação",
                shippingNeighbourhood = "Consolação",
                shippingState = "SP",
                shippingCity = "São Paulo",
                shippingZipCode = 1310000,
                paymentMethod = "CreditCard"
            })
        };
        if (paymentFlag is not null)
            request.Headers.Add(ScenarioServices.PaymentHeader, paymentFlag);
        if (logisticsFlag is not null)
            request.Headers.Add(ScenarioServices.LogisticsHeader, logisticsFlag);

        var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        return new CheckoutResult(
            response.StatusCode,
            body,
            json.RootElement.TryGetProperty("status", out var status) ? status.GetString() : null,
            json.RootElement.TryGetProperty("failureReason", out var reason) ? reason.GetString() : null,
            json.RootElement.TryGetProperty("orderId", out var orderId) && orderId.ValueKind == JsonValueKind.String
                ? orderId.GetGuid()
                : Guid.Empty);
    }

    private static async Task<ApprovalResult> SendApproval(HttpClient client, Guid managerId, string approvalFlag)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/finance/v1/FinanceAuthorizations/{Guid.NewGuid()}/approve")
        {
            Content = JsonContent.Create(new
            {
                amount = 25m,
                buyingManagerId = managerId,
                buyingManagerName = "Local Buyer"
            })
        };
        request.Headers.Add(ScenarioServices.ApprovalHeader, approvalFlag);
        var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        using var json = JsonDocument.Parse(body);
        return new ApprovalResult(
            json.RootElement.GetProperty("status").GetString(),
            json.RootElement.TryGetProperty("denialReason", out var reason) && reason.ValueKind == JsonValueKind.String
                ? reason.GetString()
                : null);
    }

    private static async Task<JsonElement> WaitForShipment(HttpClient client, Guid orderId)
    {
        string lastBody = string.Empty;
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var response = await client.GetAsync("/api/shipping/v1/Shipments");
            lastBody = await response.Content.ReadAsStringAsync();
            response.StatusCode.ShouldBe(HttpStatusCode.OK, lastBody);
            using var json = JsonDocument.Parse(lastBody);
            foreach (var shipment in json.RootElement.EnumerateArray())
            {
                if (shipment.GetProperty("orderId").GetGuid() == orderId)
                    return shipment.Clone();
            }

            await Task.Delay(200);
        }

        throw new InvalidOperationException($"No shipment for order {orderId}. Last body: {lastBody}");
    }

    private static async Task<CatalogProduct> ReadFirstAvailableProduct(HttpClient client)
    {
        using var catalog = JsonDocument.Parse(await (await client.GetAsync("/api/stock/v1/Catalog")).Content.ReadAsStringAsync());
        foreach (var product in catalog.RootElement.GetProperty("products").EnumerateArray())
        {
            if (product.GetProperty("availableStock").GetInt32() > 0)
                return new CatalogProduct(
                    product.GetProperty("id").GetGuid(),
                    product.GetProperty("name").GetString() ?? string.Empty,
                    product.GetProperty("price").GetDecimal(),
                    product.GetProperty("availableStock").GetInt32());
        }

        throw new InvalidOperationException("Seeded catalogue has no available stock.");
    }

    private sealed record RunningDouble(WebApplication App, HttpClient Client, string Url);
    private sealed record CheckoutResult(HttpStatusCode StatusCode, string Body, string? Status, string? FailureReason, Guid OrderId);
    private sealed record ApprovalResult(string? Status, string? DenialReason);
    private sealed record CatalogProduct(Guid Id, string Name, decimal Price, int Available);
}
