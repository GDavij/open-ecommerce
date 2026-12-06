using System;
using System.Collections.Generic;
using Core.Modules.Stock.Domain.Enums;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.RestockOrders;

public record SearchRestockOrdersQuery(int Page = 1, int PageSize = 10, Guid? SupplierId = null, RestockOrderStatus? Status = null);

public record RestockOrderSummaryResponse(Guid Id, Guid SupplierId, RestockOrderStatus Status, decimal TotalExpectedCost, int ItemCount, DateTime CreatedAt);

public record GetRestockOrderQuery(Guid Id);

public record RestockOrderItemDetailResponse(Guid Id, Guid ProductId, int Quantity, decimal ExpectedUnitCost, decimal TotalExpectedCost);

public record RestockOrderMessageDetailResponse(Guid Id, Guid CollaboratorId, string Sector, string Content, DateTime SentAt);

public record RestockOrderDetailsResponse(
    Guid Id,
    Guid SupplierId,
    RestockOrderStatus Status,
    decimal TotalExpectedCost,
    List<RestockOrderItemDetailResponse> Items,
    List<RestockOrderMessageDetailResponse> Messages,
    DateTime CreatedAt,
    DateTime? FulfilledAt,
    DateTime? CancelledAt);
