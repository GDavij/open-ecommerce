using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.CartOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Services;
using Core.Modules.Shipping.Application.Commands;
using Wolverine;

namespace Core.API.Storefront;

public sealed class StorefrontCheckoutOrchestrator
{
    public const string IssuerCnpj = "12.345.678/0001-95";
    public const string UnclassifiedNcm = "00000000";

    private readonly IMessageBus _bus;

    public StorefrontCheckoutOrchestrator(IMessageBus bus)
    {
        _bus = bus;
    }

    public static Guid CustomerIdFor(string email)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return new Guid(hash.AsSpan(0, 16));
    }

    public static int ZipCodeFor(string? cep)
    {
        var digits = new string((cep ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length == 0)
            return 0;
        if (digits.Length > 8)
            digits = digits[..8];
        return int.Parse(digits, CultureInfo.InvariantCulture);
    }

    public async Task<StorefrontCheckoutResult> Checkout(StorefrontCheckoutRequest request, CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
            return StorefrontCheckoutResult.Failed("The cart has no items.");

        var customerId = CustomerIdFor(request.CustomerEmail);
        await _bus.InvokeAsync<ShoppingCartResponse>(new ClearCartCommand { CustomerId = customerId }, cancellationToken);

        foreach (var item in request.Items)
        {
            if (!Guid.TryParse(item.ProductId, out var productId))
                return StorefrontCheckoutResult.Failed($"Product '{item.ProductName}' is not a stock identifier.");

            await _bus.InvokeAsync<ShoppingCartResponse>(new AddCartItemCommand
            {
                CustomerId = customerId,
                ProductId = productId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPriceBrl,
                Quantity = item.Quantity
            }, cancellationToken);
        }

        var checkout = await _bus.InvokeAsync<CheckoutOrderResponse>(new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = request.Street,
            ShippingNeighbourhood = request.Neighborhood,
            ShippingCity = string.IsNullOrWhiteSpace(request.City) ? "São Paulo" : request.City.Trim(),
            ShippingState = request.State,
            ShippingZipCode = ZipCodeFor(request.Cep),
            PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "CreditCard" : request.PaymentMethod
        }, cancellationToken);

        if (!checkout.Success || checkout.OrderId is null)
            return StorefrontCheckoutResult.Failed(checkout.FailureReason ?? "Checkout did not persist an order.");

        var orderId = checkout.OrderId.Value;
        var invoice = await _bus.InvokeAsync<FiscalInvoiceResponse>(new IssueFiscalInvoiceCommand(
            orderId,
            "SP",
            string.IsNullOrWhiteSpace(request.State) ? "SP" : request.State.Trim(),
            string.IsNullOrWhiteSpace(request.CustomerCpf) ? "00000000000" : request.CustomerCpf.Trim(),
            string.IsNullOrWhiteSpace(request.CustomerName) ? "Storefront customer" : request.CustomerName.Trim(),
            IssuerCnpj,
            request.Items.Select(item => new IssueFiscalInvoiceItemDto(
                Guid.Parse(item.ProductId),
                item.ProductName,
                UnclassifiedNcm,
                item.Quantity,
                item.UnitPriceBrl)).ToArray()), cancellationToken);

        var shipment = await _bus.InvokeAsync<EnsureOrderShipmentResponse>(new EnsureOrderShipmentCommand(
            orderId,
            request.Street,
            "S/N",
            null,
            request.Neighborhood,
            string.IsNullOrWhiteSpace(request.City) ? "São Paulo" : request.City.Trim(),
            request.State,
            request.Cep,
            CarrierNameFor(request.CarrierKey)), cancellationToken);

        var merchandise = checkout.TotalAmount;
        return StorefrontCheckoutResult.Persisted(new StorefrontCheckoutResponse(
            OrderId: orderId.ToString(),
            OrderNumber: orderId.ToString("N")[..8].ToUpperInvariant(),
            TrackingNumber: shipment.TrackingNumber,
            NfeAccessKey: invoice.AccessKey,
            SubtotalBrl: merchandise,
            ShippingBrl: request.ShippingCostBrl,
            TotalBrl: merchandise + request.ShippingCostBrl,
            Status: checkout.Status,
            PixQrCode: string.Empty,
            EstimatedDeliveryDate: shipment.EstimatedDelivery?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
            CreatedAt: DateTime.UtcNow));
    }

    public static string CarrierNameFor(string? carrierKey) => carrierKey switch
    {
        "loggi" => "Loggi Express Direct",
        "total" => "Total Express SP Priority",
        "sequoia" => "Sequoia Cargo Intermodal",
        "correios_sedex" => "Correios Sedex Nacional",
        _ => string.IsNullOrWhiteSpace(carrierKey) ? "Standard Logistics" : carrierKey.Trim()
    };
}

public sealed record StorefrontCheckoutResult(bool Success, string? FailureReason, StorefrontCheckoutResponse? Response)
{
    public static StorefrontCheckoutResult Failed(string reason) => new(false, reason, null);
    public static StorefrontCheckoutResult Persisted(StorefrontCheckoutResponse response) => new(true, null, response);
}
