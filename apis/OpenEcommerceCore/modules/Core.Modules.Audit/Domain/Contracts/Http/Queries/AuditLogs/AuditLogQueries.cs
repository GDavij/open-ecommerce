using System;

namespace Core.Modules.Audit.Domain.Contracts.Http.Queries.AuditLogs;

public record SearchAuditLogsQuery(
    int Page = 1,
    int PageSize = 20,
    string? ModuleName = null,
    string? Action = null,
    Guid? ActorId = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null);

public record AuditLogSummaryResponse(
    Guid Id,
    DateTime TimestampUtc,
    string ModuleName,
    string Action,
    Guid? ActorId,
    string ActorType,
    string? IpAddress,
    string DetailsJson,
    Guid? CorrelationId);

public interface ISearchAuditLogsQueryHandler
{
    System.Threading.Tasks.Task<Core.Modules.Shared.Domain.DataStructures.PaginatedList<AuditLogSummaryResponse>> Handle(
        SearchAuditLogsQuery query, System.Threading.CancellationToken cancellationToken);
}
