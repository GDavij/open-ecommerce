using System.Net;

namespace Core.Modules.HumanResources.Domain.Exceptions.Collaborators;

internal class InvalidCollaboratorProfileException : BaseHttpException
{
    public InvalidCollaboratorProfileException(string message) : base(message, HttpStatusCode.BadRequest)
    { }
}
