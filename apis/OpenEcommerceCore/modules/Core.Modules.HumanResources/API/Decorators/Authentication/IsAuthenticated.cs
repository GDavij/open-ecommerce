using Core.Modules.HumanResources.Domain.Constants;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Wolverine;

namespace Core.Modules.HumanResources.API.Decorators.Authentication;

internal class IsAuthenticated : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            return;
        }

        var sp = httpContext.RequestServices;
        var bus = sp.GetRequiredService<IMessageBus>();
       
        bool hasToken = httpContext.Request.Headers.TryGetValue("Authorization", out StringValues tokens);
        if (!hasToken)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        string token = tokens.ToString();
        
        string[] parts = token.Split(' ');
        if (parts.Length != 2 || parts[0] != "Bearer")
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        string auth = parts[1];
        var command = new AuthenticateCollaboratorForSectorCommand(auth, ECollaboratorSector.HumanResources);

        var cancellationToken = httpContext.RequestAborted;
        var authorizationResponse = await bus.InvokeAsync<AuthenticationResult>(command, cancellationToken);
        if (!authorizationResponse.IsAuthenticated)
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        
        context.HttpContext.Items
            .Add(HttpContextItems.Identity, authorizationResponse.Identity);
    }
}