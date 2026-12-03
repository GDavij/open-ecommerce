using System;
using System.Collections.Generic;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;

public record GetSupplierQueryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }
    public string State { get; init; } = default!;
    public int ZipCode { get; init; }
    public string Neighbourhood { get; init; } = default!;
    public string Street { get; init; } = default!;
    public int SalesNumber { get; init; }
    public List<Guid> ProductIds { get; init; } = new();
}
