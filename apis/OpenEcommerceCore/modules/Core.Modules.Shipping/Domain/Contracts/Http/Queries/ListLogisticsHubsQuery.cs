namespace Core.Modules.Shipping.Domain.Contracts.Http.Queries;

public record ListLogisticsHubsQuery(string? Type = null, string? Status = null);
