using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.ListProductTags;

public record ListProductTagsQuery
{
    public int Page { get; init; }
}