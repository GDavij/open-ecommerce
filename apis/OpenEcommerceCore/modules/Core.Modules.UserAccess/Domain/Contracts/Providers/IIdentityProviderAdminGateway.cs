using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.UserAccess.Domain.Contracts.Providers;

/// <summary>
/// Port for synchronizing UserAccess governance state (active status and assigned realm role)
/// with the external OpenID Connect identity provider (e.g. Keycloak).
/// </summary>
public interface IIdentityProviderAdminGateway
{
    Task SyncUserStatusAsync(string email, bool active, CancellationToken cancellationToken = default);
    Task SyncUserRoleAsync(string email, string? role, CancellationToken cancellationToken = default);
}
