namespace Core.Modules.Shipping.Domain.Contracts.Http.Queries;

public record ListShipmentsQuery(string? Status = null, string? Search = null);
