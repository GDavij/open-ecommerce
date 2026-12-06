namespace Core.Modules.Audit.Domain.Exceptions;

internal class InvalidAuditEntryException : Exception
{
    public InvalidAuditEntryException(string message) : base(message)
    { }
}
