using System;
using System.Collections.Generic;
using Core.Modules.Stock.Domain.Enums;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.RestockOrders;

public record CreateRestockOrderItem(Guid ProductId, int Quantity, decimal ExpectedUnitCost);

public record CreateRestockOrderCommand(Guid SupplierId, List<CreateRestockOrderItem> Items);

public record CreateRestockOrderCommandResponse(Guid Id, Guid SupplierId, RestockOrderStatus Status, decimal TotalExpectedCost, DateTime CreatedAt);

public record CancelRestockOrderCommand(Guid Id);

public record CancelRestockOrderCommandResponse(Guid Id, RestockOrderStatus Status, DateTime CancelledAt);

public record SendDemandMessageCommand(Guid RestockOrderId, Guid SenderCollaboratorId, string SenderSector, string Content);

public record SendDemandMessageCommandResponse(Guid MessageId, Guid RestockOrderId, RestockOrderStatus Status, DateTime SentAt);

public record ReceiveRestockShipmentCommand(Guid RestockOrderId);

public record ReceiveRestockShipmentCommandResponse(Guid RestockOrderId, RestockOrderStatus Status, DateTime FulfilledAt);
