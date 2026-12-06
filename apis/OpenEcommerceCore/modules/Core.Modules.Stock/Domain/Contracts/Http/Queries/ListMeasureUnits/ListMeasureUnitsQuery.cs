using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.ListMeasureUnits;

public record ListMeasureUnitsQuery
{
    public int Page { get; init; }
}