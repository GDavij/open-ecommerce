using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Audit.Domain.Contracts.Http.Queries.AuditLogs;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.Extensions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Core.Modules.Shared.Infrastructure.Extensions;

namespace Core.Modules.Audit.Application.Http.Queries.AuditLogs;

internal class SearchAuditLogsQueryHandler : ISearchAuditLogsQueryHandler
{
    private readonly IAuditContext _dbContext;

    public SearchAuditLogsQueryHandler(IAuditContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PaginatedList<AuditLogSummaryResponse>> Handle(SearchAuditLogsQuery query, CancellationToken cancellationToken)
    {
        var dbQuery = _dbContext.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.ModuleName))
        {
            var mod = query.ModuleName.Trim().ToLower();
            dbQuery = dbQuery.Where(l => l.ModuleName.ToLower() == mod);
        }

        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            var act = query.Action.Trim().ToLower();
            dbQuery = dbQuery.Where(l => l.Action.ToLower() == act);
        }

        if (query.ActorId.HasValue)
        {
            dbQuery = dbQuery.Where(l => l.ActorId == query.ActorId.Value);
        }

        if (query.FromUtc.HasValue)
        {
            dbQuery = dbQuery.Where(l => l.TimestampUtc >= query.FromUtc.Value);
        }

        if (query.ToUtc.HasValue)
        {
            dbQuery = dbQuery.Where(l => l.TimestampUtc <= query.ToUtc.Value);
        }

        return await dbQuery
            .OrderByDescending(l => l.TimestampUtc)
            .Select(l => new AuditLogSummaryResponse(
                l.Id,
                l.TimestampUtc,
                l.ModuleName,
                l.Action,
                l.ActorId,
                l.ActorType,
                l.IpAddress,
                l.DetailsJson,
                l.CorrelationId))
            .ToPaginatedListAsync(query.PageSize, query.Page, cancellationToken);
    }
}

public class SearchAuditLogsQueryValidator : AbstractValidator<SearchAuditLogsQuery>
{
    public SearchAuditLogsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
    }
}
