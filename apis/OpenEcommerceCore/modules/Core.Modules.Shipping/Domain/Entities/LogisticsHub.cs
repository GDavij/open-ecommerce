using System;

namespace Core.Modules.Shipping.Domain.Entities;

/// <summary>
/// Represents a physical distribution center (CD), cross-docking terminal, or fulfillment hub in the enterprise logistics network.
/// </summary>
public class LogisticsHub
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Code { get; private set; } = null!; // e.g. "CD-01-SP", "CD-02-CPS", "CD-03-GRU", "XD-01-SBC", "XD-02-OSA"
    public string Name { get; private set; } = null!; // e.g. "Centro de Distribuição Mega-Hub Mooca/Brás"
    public string Type { get; private set; } = "DistributionCenter"; // DistributionCenter, CrossDocking, AirCargoHub, FulfillmentCenter
    public string Status { get; private set; } = "Active"; // Active, OperatingAtCapacity, Maintenance, Standby
    public string Street { get; private set; } = null!;
    public string Number { get; private set; } = null!;
    public string Neighborhood { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string State { get; private set; } = "SP";
    public string PostalCode { get; private set; } = null!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public int CapacityUnits { get; private set; } // Max warehouse units / pallet spaces
    public int CurrentInventoryUnits { get; private set; } // Current storage utilized
    public int TotalDockDoors { get; private set; } // Total loading docks
    public int ActiveDockDoors { get; private set; } // Currently active/loading docks
    public int AssignedFleetCount { get; private set; } // Assigned delivery vans, trucks & drones
    public int ThroughputPerHour { get; private set; } // Packages processed / hour
    public double CoverageRadiusKm { get; private set; } // Operational delivery radius in km
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    public static LogisticsHub Create(
        string code,
        string name,
        string type,
        string street,
        string number,
        string neighborhood,
        string city,
        string state,
        string postalCode,
        double latitude,
        double longitude,
        int capacityUnits,
        int currentInventoryUnits,
        int totalDockDoors,
        int activeDockDoors,
        int assignedFleetCount,
        int throughputPerHour,
        double coverageRadiusKm)
    {
        return new LogisticsHub
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Type = type,
            Status = "Active",
            Street = street,
            Number = number,
            Neighborhood = neighborhood,
            City = city,
            State = state,
            PostalCode = postalCode,
            Latitude = latitude,
            Longitude = longitude,
            CapacityUnits = capacityUnits,
            CurrentInventoryUnits = currentInventoryUnits,
            TotalDockDoors = totalDockDoors,
            ActiveDockDoors = activeDockDoors,
            AssignedFleetCount = assignedFleetCount,
            ThroughputPerHour = throughputPerHour,
            CoverageRadiusKm = coverageRadiusKm,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateMetrics(
        int? currentInventoryUnits,
        int? activeDockDoors,
        int? assignedFleetCount,
        int? throughputPerHour,
        string? status)
    {
        if (currentInventoryUnits.HasValue) CurrentInventoryUnits = currentInventoryUnits.Value;
        if (activeDockDoors.HasValue) ActiveDockDoors = Math.Min(activeDockDoors.Value, TotalDockDoors);
        if (assignedFleetCount.HasValue) AssignedFleetCount = assignedFleetCount.Value;
        if (throughputPerHour.HasValue) ThroughputPerHour = throughputPerHour.Value;
        if (!string.IsNullOrWhiteSpace(status)) Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string? name,
        string? type,
        string? street,
        string? number,
        string? neighborhood,
        string? city,
        string? state,
        string? postalCode,
        int? capacityUnits,
        int? totalDockDoors,
        double? coverageRadiusKm,
        string? status)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(type)) Type = type.Trim();
        if (!string.IsNullOrWhiteSpace(street)) Street = street.Trim();
        if (!string.IsNullOrWhiteSpace(number)) Number = number.Trim();
        if (!string.IsNullOrWhiteSpace(neighborhood)) Neighborhood = neighborhood.Trim();
        if (!string.IsNullOrWhiteSpace(city)) City = city.Trim();
        if (!string.IsNullOrWhiteSpace(state)) State = state.Trim();
        if (!string.IsNullOrWhiteSpace(postalCode)) PostalCode = postalCode.Trim();
        if (capacityUnits.HasValue && capacityUnits.Value >= 0) CapacityUnits = capacityUnits.Value;
        if (totalDockDoors.HasValue && totalDockDoors.Value >= 0)
        {
            TotalDockDoors = totalDockDoors.Value;
            ActiveDockDoors = Math.Min(ActiveDockDoors, TotalDockDoors);
        }
        if (coverageRadiusKm.HasValue && coverageRadiusKm.Value >= 0) CoverageRadiusKm = coverageRadiusKm.Value;
        if (!string.IsNullOrWhiteSpace(status)) Status = status.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new ArgumentException("Status is required.", nameof(status));

        Status = status.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
