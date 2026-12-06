using System;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Queries;

public record GetDeliveryManifestsQuery(Guid? CourierId = null, string? Status = null);
