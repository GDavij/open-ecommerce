using System.Net;

namespace Core.Modules.HumanResources.Domain.Exceptions.JobApplication;

internal class InvalidJobApplicationDetailsException : BaseHttpException
{
    public InvalidJobApplicationDetailsException(string message) : base(message, HttpStatusCode.BadRequest)
    { }
}
