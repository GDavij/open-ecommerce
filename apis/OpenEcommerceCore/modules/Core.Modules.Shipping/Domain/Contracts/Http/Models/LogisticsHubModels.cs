using System;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Models;

public record LogisticsHubResponse
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string Number { get; init; } = string.Empty;
    public string Neighborhood { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public int CapacityUnits { get; init; }
    public int CurrentInventoryUnits { get; init; }
    public int TotalDockDoors { get; init; }
    public int ActiveDockDoors { get; init; }
    public int AssignedFleetCount { get; init; }
    public int ThroughputPerHour { get; init; }
    public double CoverageRadiusKm { get; init; }
    public double UtilizationPercentage => CapacityUnits > 0 ? Math.Round((double)CurrentInventoryUnits / CapacityUnits * 100.0, 1) : 0.0;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateLogisticsHubRequest
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = "DistributionCenter";
    public string Street { get; init; } = string.Empty;
    public string Number { get; init; } = string.Empty;
    public string Neighborhood { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = "SP";
    public string PostalCode { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public int CapacityUnits { get; init; }
    public int CurrentInventoryUnits { get; init; }
    public int TotalDockDoors { get; init; }
    public int ActiveDockDoors { get; init; }
    public int AssignedFleetCount { get; init; }
    public int ThroughputPerHour { get; init; }
    public double CoverageRadiusKm { get; init; }
}

public record UpdateLogisticsHubMetricsRequest
{
    public int? CurrentInventoryUnits { get; init; }
    public int? ActiveDockDoors { get; init; }
    public int? AssignedFleetCount { get; init; }
    public int? ThroughputPerHour { get; init; }
    public string? Status { get; init; }
}

public record UpdateLogisticsHubDetailsRequest
{
    public string? Name { get; init; }
    public string? Type { get; init; }
    public string? Street { get; init; }
    public string? Number { get; init; }
    public string? Neighborhood { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? PostalCode { get; init; }
    public int? CapacityUnits { get; init; }
    public int? TotalDockDoors { get; init; }
    public double? CoverageRadiusKm { get; init; }
    public string? Status { get; init; }
}
