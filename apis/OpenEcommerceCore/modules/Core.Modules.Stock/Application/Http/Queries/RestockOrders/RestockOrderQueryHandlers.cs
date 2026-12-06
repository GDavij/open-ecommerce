using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.Extensions;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.RestockOrders;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Core.Modules.Shared.Infrastructure.Extensions;

namespace Core.Modules.Stock.Application.Http.Queries.RestockOrders;

public interface ISearchRestockOrders
{
    Task<PaginatedList<RestockOrderSummaryResponse>> Handle(SearchRestockOrdersQuery query, CancellationToken cancellationToken);
}

public interface IGetRestockOrder
{
    Task<RestockOrderDetailsResponse?> Handle(GetRestockOrderQuery query, CancellationToken cancellationToken);
}

internal class SearchRestockOrdersQueryHandler : ISearchRestockOrders
{
    private readonly IStockContext _dbContext;

    public SearchRestockOrdersQueryHandler(IStockContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PaginatedList<RestockOrderSummaryResponse>> Handle(SearchRestockOrdersQuery query, CancellationToken cancellationToken)
    {
        var dbQuery = _dbContext.RestockOrders.AsNoTracking().AsQueryable();

        if (query.SupplierId.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.SupplierId == query.SupplierId.Value);
        }

        if (query.Status.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.Status == query.Status.Value);
        }

        return await dbQuery
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new RestockOrderSummaryResponse(
                o.Id,
                o.SupplierId,
                o.Status,
                o.TotalExpectedCost,
                o.Items.Count,
                o.CreatedAt))
            .ToPaginatedListAsync(query.PageSize, query.Page, cancellationToken);
    }
}

internal class GetRestockOrderQueryHandler : IGetRestockOrder
{
    private readonly IStockContext _dbContext;

    public GetRestockOrderQueryHandler(IStockContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RestockOrderDetailsResponse?> Handle(GetRestockOrderQuery query, CancellationToken cancellationToken)
    {
        var order = await _dbContext.RestockOrders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.Messages)
            .FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken);

        if (order is null)
            return null;

        var items = order.Items.Select(i => new RestockOrderItemDetailResponse(
            i.Id,
            i.ProductId,
            i.Quantity,
            i.ExpectedUnitCost,
            i.TotalExpectedCost)).ToList();

        var messages = order.Messages.OrderBy(m => m.SentAt).Select(m => new RestockOrderMessageDetailResponse(
            m.Id,
            m.CollaboratorId,
            m.Sector,
            m.Content,
            m.SentAt)).ToList();

        return new RestockOrderDetailsResponse(
            order.Id,
            order.SupplierId,
            order.Status,
            order.TotalExpectedCost,
            items,
            messages,
            order.CreatedAt,
            order.FulfilledAt,
            order.CancelledAt);
    }
}

public class SearchRestockOrdersQueryValidator : AbstractValidator<SearchRestockOrdersQuery>
{
    public SearchRestockOrdersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}

public class GetRestockOrderQueryValidator : AbstractValidator<GetRestockOrderQuery>
{
    public GetRestockOrderQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
