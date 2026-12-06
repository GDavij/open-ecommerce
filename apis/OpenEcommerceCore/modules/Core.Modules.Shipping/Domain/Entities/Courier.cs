using System;

namespace Core.Modules.Shipping.Domain.Entities;

public class Courier
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string? VehiclePlate { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Courier() { }

    public static Courier Create(string name, string phoneNumber, string? vehiclePlate = null)
    {
        return new Courier
        {
            Id = Guid.NewGuid(),
            Name = name,
            PhoneNumber = phoneNumber,
            VehiclePlate = vehiclePlate,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Courier RegisterDriver(Guid collaboratorId, string name, string phoneNumber)
    {
        if (collaboratorId == Guid.Empty)
            throw new ArgumentException("A driver needs a staff identity.", nameof(collaboratorId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A driver needs a name.", nameof(name));

        var courier = Create(name.Trim(), phoneNumber.Trim());
        courier.Id = collaboratorId;
        return courier;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void SetActive(bool active)
    {
        IsActive = active;
    }
}
