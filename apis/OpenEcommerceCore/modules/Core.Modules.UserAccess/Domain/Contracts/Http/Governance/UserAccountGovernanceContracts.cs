using System;
using System.Collections.Generic;
using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Governance;

public record UserAccountSummaryResponse(
    Guid Id,
    string AccountType,
    string Email,
    string? Role,
    IReadOnlyList<ECollaboratorSector> Sectors,
    bool IsAdmin,
    bool Active,
    DateTime CreatedAt,
    DateTime LastLogin,
    Guid? LinkedModuleId);

public record ListUserAccountsQuery(
    string? AccountType = null,
    bool? ActiveOnly = null,
    string? SearchTerm = null);

public record UpdateAccountRoleRequest(
    string? Role,
    List<ECollaboratorSector>? Sectors = null);

public record UpdateAccountRoleCommand(
    Guid AccountId,
    string? Role,
    List<ECollaboratorSector>? Sectors = null);

public record SetAccountActiveRequest(bool Active);

public record SetAccountActiveCommand(Guid AccountId, bool Active);

public record SetCollaboratorActiveByModuleIdCommand(Guid CollaboratorModuleId, bool Active);

public record UpdateCollaboratorAccessByModuleIdCommand(
    Guid CollaboratorModuleId,
    string? Role,
    List<ECollaboratorSector>? Sectors = null);
