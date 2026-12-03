namespace Core.API.Security;

/// <summary>Account identity and assigned roles obtained from the validated bearer principal.</summary>
public record AccountSessionResponse(string Subject, string Issuer, string Name, string Email, IReadOnlyList<string> Roles);
