using System;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;

public record SearchSuppliersQueryResponse(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    int SalesNumber,
    int ProductsCount);
