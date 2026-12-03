using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Models;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Auth;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Auth;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Auth;

internal class AuthenticateCollaboratorForSectorCommandHandler : IAuthenticateCollaboratorForSectorCommandHandler
{
    private readonly ISecurityService _securityService;
    private readonly IUserAccessContext _dbContext;
    private readonly IUserAccessDateTimeProvider _userAccessDateTimeProvider;
    
    public AuthenticateCollaboratorForSectorCommandHandler (ISecurityService securityService, IUserAccessContext dbContext, IUserAccessDateTimeProvider userAccessDateTimeProvider)
    {
        _userAccessDateTimeProvider = userAccessDateTimeProvider;
        _dbContext = dbContext;
        _securityService = securityService;
    }
    
    public async Task<AuthenticationResult> Handle(AuthenticateCollaboratorForSectorCommand message, CancellationToken cancellationToken = default)
    {
        Token token;
        bool isValidToken = _securityService.TryParseEncodedToken(message.EncodedToken, out token);
       
        if (!isValidToken || token.Type != ETokenType.Collaborator)
        {
            return AuthenticationResult.NotAuthenticated();
        }
        
        long tokenLastingTime = token.Exp - _userAccessDateTimeProvider.UtcNowOffset.ToUnixTimeSeconds();
        if (tokenLastingTime <= 0)
        {
            return AuthenticationResult.NotAuthenticated();
        }

        var existentCollaborator = await _dbContext.Collaborators
            .Where(c => c.Id == token.Id && c.Deleted == false)
            .FirstOrDefaultAsync(c => c.Sectors.Contains(message.Sector) || c.IsAdmin, cancellationToken);

        if (existentCollaborator is null)
        {
            return AuthenticationResult.NotAuthenticated();
        }

        byte[] password = Convert.FromBase64String(token.Password);
        bool isPasswordValid = existentCollaborator.Password.SequenceEqual(password);
        if (!isPasswordValid)
        {
            return AuthenticationResult.NotAuthenticated();
        }

        var identity = Identity.Create(existentCollaborator.CollaboratorModuleId!.Value);
        return AuthenticationResult.IsAuthenticatedWithIdentity(identity);
    }
}
