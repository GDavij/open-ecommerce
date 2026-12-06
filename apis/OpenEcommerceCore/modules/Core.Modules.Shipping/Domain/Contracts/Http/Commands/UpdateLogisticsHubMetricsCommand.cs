using System;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Commands;

public record UpdateLogisticsHubMetricsCommand(Guid Id, UpdateLogisticsHubMetricsRequest Request);
