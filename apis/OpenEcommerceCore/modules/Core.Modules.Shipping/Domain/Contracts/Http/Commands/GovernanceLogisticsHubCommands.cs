using System;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Commands;

public record UpdateLogisticsHubDetailsCommand(Guid Id, UpdateLogisticsHubDetailsRequest Request);

public record SetLogisticsHubStatusCommand(Guid Id, string Status);
