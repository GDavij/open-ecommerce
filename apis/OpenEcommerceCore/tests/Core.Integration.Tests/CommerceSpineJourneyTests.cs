using System;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class CommerceSpineJourneyTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CommerceSpineJourneyTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Spine_SeedCatalogue_DeclineKeepsStock_ThenPaidCheckoutDecrementsIt()
    {
        var client = _factory.CreateClient();
        var tokenResponse = await client.GetAsync("/api/system/v1/dev-token");
        tokenResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var tokenJson = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
        var token = tokenJson.RootElement.GetProperty("token").GetString();
        token.ShouldNotBeNullOrWhiteSpace();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        (await client.PostAsync("/api/system/v1/Database/reset", null)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await client.PostAsync("/api/system/v1/Database/seed", null)).StatusCode.ShouldBe(HttpStatusCode.OK);

        var before = await ReadFirstAvailableProduct(client);
        before.Available.ShouldBeGreaterThan(0);

        var customerId = Guid.NewGuid();
        var cart = new
        {
            customerId,
            productId = before.Id,
            productName = before.Name,
            unitPrice = before.Price,
            quantity = 1
        };
        var added = await client.PostAsJsonAsync("/api/ordering/v1/Cart/items", cart);
        added.StatusCode.ShouldBe(HttpStatusCode.OK, await added.Content.ReadAsStringAsync());

        var declined = await client.PostAsJsonAsync("/api/ordering/v1/Orders/checkout", new
        {
            customerId,
            shippingStreet = "Rua da Consolação",
            shippingNeighbourhood = "Consolação",
            shippingState = "SP",
            shippingCity = "São Paulo",
            shippingZipCode = 1310000,
            paymentMethod = "Decline"
        });
        var declinedBody = await declined.Content.ReadAsStringAsync();
        declined.StatusCode.ShouldBe(HttpStatusCode.BadRequest, declinedBody);
        using (var declinedJson = JsonDocument.Parse(declinedBody))
        {
            declinedJson.RootElement.GetProperty("success").GetBoolean().ShouldBeFalse();
            declinedJson.RootElement.GetProperty("status").GetString().ShouldBe("PaymentDeclined");
        }

        var afterDecline = await ReadProduct(client, before.Id);
        afterDecline.Available.ShouldBe(before.Available);

        var paid = await client.PostAsJsonAsync("/api/ordering/v1/Orders/checkout", new
        {
            customerId,
            shippingStreet = "Rua da Consolação",
            shippingNeighbourhood = "Consolação",
            shippingState = "SP",
            shippingCity = "São Paulo",
            shippingZipCode = 1310000,
            paymentMethod = "CreditCard"
        });
        var paidBody = await paid.Content.ReadAsStringAsync();
        paid.StatusCode.ShouldBe(HttpStatusCode.OK, paidBody);
        Guid orderId;
        using (var paidJson = JsonDocument.Parse(paidBody))
        {
            paidJson.RootElement.GetProperty("success").GetBoolean().ShouldBeTrue();
            paidJson.RootElement.GetProperty("status").GetString().ShouldBe("Paid");
            orderId = paidJson.RootElement.GetProperty("orderId").GetGuid();
        }

        var orderResponse = await client.GetAsync($"/api/ordering/v1/Orders/{orderId}");
        orderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        using (var orderJson = JsonDocument.Parse(await orderResponse.Content.ReadAsStringAsync()))
        {
            orderJson.RootElement.GetProperty("paymentStatus").GetString().ShouldBe("Captured");
            orderJson.RootElement.GetProperty("items").GetArrayLength().ShouldBe(1);
        }

        var afterPaid = await ReadProduct(client, before.Id);
        afterPaid.Available.ShouldBe(before.Available - 1);

        var shipment = await WaitForShipment(client, orderId);
        shipment.GetProperty("trackingNumber").GetString().ShouldNotBeNullOrWhiteSpace();
        shipment.GetProperty("orderId").GetGuid().ShouldBe(orderId);

        var issued = await client.PostAsJsonAsync("/api/invoicing/v1/FiscalInvoices", new
        {
            orderId,
            originState = "SP",
            destinationState = "SP",
            customerTaxId = "12345678901",
            customerName = "Local Customer",
            issuerCnpj = "00000000000191",
            items = new[]
            {
                new
                {
                    productId = before.Id,
                    productName = before.Name,
                    ncm = "84713012",
                    quantity = 1,
                    unitPrice = before.Price
                }
            }
        });
        var issuedBody = await issued.Content.ReadAsStringAsync();
        issued.StatusCode.ShouldBe(HttpStatusCode.Created, issuedBody);
        Guid invoiceId;
        using (var issuedJson = JsonDocument.Parse(issuedBody))
        {
            issuedJson.RootElement.GetProperty("orderId").GetGuid().ShouldBe(orderId);
            IsPending(issuedJson.RootElement.GetProperty("status")).ShouldBeTrue();
            var accessKey = issuedJson.RootElement.GetProperty("accessKey").GetString();
            accessKey.ShouldNotBeNull();
            accessKey.Length.ShouldBe(44);
            accessKey.All(char.IsDigit).ShouldBeTrue();
            invoiceId = issuedJson.RootElement.GetProperty("id").GetGuid();
        }

        var transmitted = new HttpRequestMessage(HttpMethod.Post, $"/api/invoicing/v1/FiscalInvoices/{invoiceId}/transmit");
        transmitted.Headers.Add("X-Open-Ecommerce-QA", "false");
        var transmittedResponse = await client.SendAsync(transmitted);
        var transmittedBody = await transmittedResponse.Content.ReadAsStringAsync();
        transmittedResponse.StatusCode.ShouldBe(HttpStatusCode.OK, transmittedBody);
        using (var transmittedJson = JsonDocument.Parse(transmittedBody))
        {
            IsRejected(transmittedJson.RootElement.GetProperty("status")).ShouldBeTrue();
            transmittedJson.RootElement.GetProperty("sefazProtocol").ValueKind.ShouldBe(JsonValueKind.Null);
            transmittedJson.RootElement.GetProperty("cancellationReason").GetString()
                .ShouldBe("No SEFAZ endpoint is configured.");
        }

        var qaIssued = await client.PostAsJsonAsync("/api/invoicing/v1/FiscalInvoices", new
        {
            orderId,
            originState = "SP",
            destinationState = "SP",
            customerTaxId = "12345678901",
            customerName = "Local Customer",
            issuerCnpj = "00000000000191",
            items = new[]
            {
                new
                {
                    productId = before.Id,
                    productName = before.Name,
                    ncm = "84713012",
                    quantity = 1,
                    unitPrice = before.Price
                }
            }
        });
        var qaIssuedBody = await qaIssued.Content.ReadAsStringAsync();
        qaIssued.StatusCode.ShouldBe(HttpStatusCode.Created, qaIssuedBody);
        Guid qaInvoiceId;
        using (var qaIssuedJson = JsonDocument.Parse(qaIssuedBody))
            qaInvoiceId = qaIssuedJson.RootElement.GetProperty("id").GetGuid();

        var qaTransmit = new HttpRequestMessage(HttpMethod.Post, $"/api/invoicing/v1/FiscalInvoices/{qaInvoiceId}/transmit");
        qaTransmit.Headers.Add("X-Open-Ecommerce-QA", "true");
        var qaResponse = await client.SendAsync(qaTransmit);
        var qaBody = await qaResponse.Content.ReadAsStringAsync();
        qaResponse.StatusCode.ShouldBe(HttpStatusCode.OK, qaBody);
        using (var qaJson = JsonDocument.Parse(qaBody))
        {
            IsAuthorized(qaJson.RootElement.GetProperty("status")).ShouldBeTrue();
            qaJson.RootElement.GetProperty("sefazProtocol").GetString().ShouldBe("QA-NOT-A-SEFAZ-PROTOCOL");
        }

        var catalogResponse = await client.GetAsync("/api/system/v1/qa-integrations");
        var catalogBody = await catalogResponse.Content.ReadAsStringAsync();
        catalogResponse.StatusCode.ShouldBe(HttpStatusCode.OK, catalogBody);
        using (var catalog = JsonDocument.Parse(catalogBody))
        {
            var services = catalog.RootElement.EnumerateArray().ToDictionary(
                item => item.GetProperty("service").GetString() ?? string.Empty,
                item => item);
            services.Keys.ShouldContain("nfe-sefaz");
            services.Keys.ShouldContain("nfse-nacional");
            services.Keys.ShouldContain("payment");
            services.Keys.ShouldContain("fiscal-ocr");
            services.Keys.ShouldContain("broker");
            services.Keys.ShouldContain("blob");
            foreach (var item in services.Values)
            {
                item.GetProperty("callsNetwork").GetBoolean().ShouldBeFalse();
                var target = item.GetProperty("officialTestTarget").GetString() ?? string.Empty;
                target.Contains("amazonaws", StringComparison.OrdinalIgnoreCase).ShouldBeFalse();
                target.Contains("textract", StringComparison.OrdinalIgnoreCase).ShouldBeFalse();
            }

            services["nfe-sefaz"].GetProperty("officialTestTarget").GetString()
                .ShouldBe("https://homologacao.nfe.fazenda.sp.gov.br/ws/nfeautorizacao4.asmx");
            services["nfe-sefaz"].GetProperty("mockResult").GetString().ShouldBe("QA-NOT-A-SEFAZ-PROTOCOL");
            services["fiscal-ocr"].GetProperty("mockResult").GetString().ShouldBe("QaMock");
            services["payment"].GetProperty("officialTestTarget").GetString().ShouldBe("local-authorizer");
        }

        var analysis = await client.PostAsJsonAsync("/api/invoicing/v1/FiscalInvoices/analyze-document", new
        {
            documentContent = "DANFE CHAVE DE ACESSO: 35261112345678000195550010000010421008251588 VALOR TOTAL: R$ 10,00",
            providerName = "QaMock"
        });
        var analysisBody = await analysis.Content.ReadAsStringAsync();
        analysis.StatusCode.ShouldBe(HttpStatusCode.OK, analysisBody);
        using (var analysisJson = JsonDocument.Parse(analysisBody))
        {
            analysisJson.RootElement.GetProperty("provider").GetString().ShouldBe("QaMock");
            analysisJson.RootElement.GetProperty("accessKey").GetString()
                .ShouldBe("35261112345678000195550010000010421008251588");
        }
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

    private static bool IsPending(JsonElement status) =>
        status.ValueKind == JsonValueKind.Number
            ? status.GetInt32() == 2
            : status.GetString() == "PendingAuthorization";

    private static bool IsRejected(JsonElement status) =>
        status.ValueKind == JsonValueKind.Number
            ? status.GetInt32() == 4
            : status.GetString() == "Rejected";

    private static bool IsAuthorized(JsonElement status) =>
        status.ValueKind == JsonValueKind.Number
            ? status.GetInt32() == 3
            : status.GetString() == "Authorized";

    private static async Task<CatalogProduct> ReadFirstAvailableProduct(HttpClient client)
    {
        using var catalog = JsonDocument.Parse(await (await client.GetAsync("/api/stock/v1/Catalog")).Content.ReadAsStringAsync());
        foreach (var product in catalog.RootElement.GetProperty("products").EnumerateArray())
        {
            if (product.GetProperty("availableStock").GetInt32() > 0)
                return Read(product);
        }

        throw new InvalidOperationException("Seeded catalogue has no available stock.");
    }

    private static async Task<CatalogProduct> ReadProduct(HttpClient client, Guid id)
    {
        using var catalog = JsonDocument.Parse(await (await client.GetAsync("/api/stock/v1/Catalog")).Content.ReadAsStringAsync());
        foreach (var product in catalog.RootElement.GetProperty("products").EnumerateArray())
        {
            if (product.GetProperty("id").GetGuid() == id)
                return Read(product);
        }

        throw new InvalidOperationException($"Product {id} disappeared from the catalogue.");
    }

    private static CatalogProduct Read(JsonElement product) => new(
        product.GetProperty("id").GetGuid(),
        product.GetProperty("name").GetString() ?? string.Empty,
        product.GetProperty("price").GetDecimal(),
        product.GetProperty("availableStock").GetInt32());

    private sealed record CatalogProduct(Guid Id, string Name, decimal Price, int Available);
}
