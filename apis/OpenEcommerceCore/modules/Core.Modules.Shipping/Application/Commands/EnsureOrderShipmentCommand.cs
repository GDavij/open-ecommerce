using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Application.Commands;

public record EnsureOrderShipmentCommand(
    Guid OrderId,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string PostalCode,
    string CarrierName);

public record EnsureOrderShipmentResponse(Guid ShipmentId, string TrackingNumber, DateTime? EstimatedDelivery);

public record CourierRosterItem(Guid Id, string Name, string PhoneNumber, string? VehiclePlate, bool IsActive, DateTime CreatedAt);

public record ListCouriersQuery;

public record SetCourierActiveCommand(Guid CourierId, bool Active);

public class OrderShipmentCommands
{
    public async Task<EnsureOrderShipmentResponse> Handle(
        EnsureOrderShipmentCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var existing = await context.Shipments.FirstOrDefaultAsync(s => s.OrderId == command.OrderId, cancellationToken);
        if (existing != null)
        {
            return new EnsureOrderShipmentResponse(existing.Id, existing.TrackingNumber, existing.EstimatedDeliveryTime);
        }

        var shipment = Shipment.Create(
            command.OrderId,
            string.IsNullOrWhiteSpace(command.CarrierName) ? "Standard Logistics" : command.CarrierName.Trim(),
            new RecipientAddress
            {
                Street = string.IsNullOrWhiteSpace(command.Street) ? "Av. Paulista" : command.Street.Trim(),
                Number = string.IsNullOrWhiteSpace(command.Number) ? "S/N" : command.Number.Trim(),
                Complement = command.Complement,
                Neighborhood = string.IsNullOrWhiteSpace(command.Neighborhood) ? "Bela Vista" : command.Neighborhood.Trim(),
                City = string.IsNullOrWhiteSpace(command.City) ? "São Paulo" : command.City.Trim(),
                State = string.IsNullOrWhiteSpace(command.State) ? "SP" : command.State.Trim(),
                PostalCode = string.IsNullOrWhiteSpace(command.PostalCode) ? "01310100" : command.PostalCode.Trim()
            },
            estimatedDelivery: DateTime.UtcNow.AddDays(3));

        await context.Shipments.AddAsync(shipment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return new EnsureOrderShipmentResponse(shipment.Id, shipment.TrackingNumber, shipment.EstimatedDeliveryTime);
    }

    public async Task<IReadOnlyList<CourierRosterItem>> Handle(ListCouriersQuery query, IShippingContext context, CancellationToken cancellationToken)
    {
        return await context.Couriers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CourierRosterItem(c.Id, c.Name, c.PhoneNumber, c.VehiclePlate, c.IsActive, c.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<CourierRosterItem?> Handle(SetCourierActiveCommand command, IShippingContext context, CancellationToken cancellationToken)
    {
        var courier = await context.Couriers.FirstOrDefaultAsync(c => c.Id == command.CourierId, cancellationToken);
        if (courier == null)
            return null;

        courier.SetActive(command.Active);
        await context.SaveChangesAsync(cancellationToken);
        return new CourierRosterItem(courier.Id, courier.Name, courier.PhoneNumber, courier.VehiclePlate, courier.IsActive, courier.CreatedAt);
    }
}
