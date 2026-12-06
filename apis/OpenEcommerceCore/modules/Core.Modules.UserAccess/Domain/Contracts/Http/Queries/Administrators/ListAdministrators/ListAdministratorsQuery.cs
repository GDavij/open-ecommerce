using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Administrators.ListAdministrators;

public record ListAdministratorsQuery(int Page, bool? IsDeleted, string? Email, Period? Period);
