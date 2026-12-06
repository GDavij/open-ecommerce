using System;
using System.Collections.Generic;

namespace Core.Modules.Customers.Domain.Contracts.Http.Models;

public record CustomerAddressResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string Type { get; init; } = default!;
    public string Street { get; init; } = default!;
    public string Neighbourhood { get; init; } = default!;
    public string State { get; init; } = default!;
    public int ZipCode { get; init; }
    public bool IsDefault { get; init; }
}

public record CustomerInteractionResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public Guid? StaffCollaboratorId { get; init; }
    public string StaffName { get; init; } = default!;
    public string Type { get; init; } = default!;
    public string Notes { get; init; } = default!;
    public DateTime CreatedAt { get; init; }
}

public record CustomerSummaryResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }
    public string Segment { get; init; } = default!;
    public string Status { get; init; } = default!;
    public decimal TotalSpend { get; init; }
    public int OrderCount { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record CustomerProfileResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }
    public string Segment { get; init; } = default!;
    public string Status { get; init; } = default!;
    public decimal TotalSpend { get; init; }
    public int OrderCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<CustomerAddressResponse> Addresses { get; init; } = new();
}

public record CustomerDetailResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }
    public string Segment { get; init; } = default!;
    public string Status { get; init; } = default!;
    public decimal TotalSpend { get; init; }
    public int OrderCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<CustomerAddressResponse> Addresses { get; init; } = new();
    public List<CustomerInteractionResponse> Interactions { get; init; } = new();
}
