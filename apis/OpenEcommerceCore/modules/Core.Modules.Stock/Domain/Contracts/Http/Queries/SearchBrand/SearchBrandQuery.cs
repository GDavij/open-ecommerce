using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchBrand;

public record SearchBrandQuery
{
    public int Page { get; init; }
    public string? SearchTerm { get; init; }
}