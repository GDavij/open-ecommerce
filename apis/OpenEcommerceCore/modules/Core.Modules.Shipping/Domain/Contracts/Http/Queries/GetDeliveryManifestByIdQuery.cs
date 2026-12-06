using System;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Queries;

public record GetDeliveryManifestByIdQuery(Guid ManifestId);
