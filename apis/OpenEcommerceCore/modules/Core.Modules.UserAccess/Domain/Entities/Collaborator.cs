using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.UserAccess.Domain.Entities;

internal sealed class Collaborator
{
    public Guid Id { get; init; }
    public Guid? CollaboratorModuleId { get; init; }
    public string Email { get; private set; }
    public byte[] Password { get; private set; }
    public byte[] SecurityKey { get; private set; }
    public List<ECollaboratorSector> Sectors { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastLogin { get; private set; }
    public bool IsAdmin { get; init; }
    public string? Role { get; private set; }
    public bool Deleted { get; private set; }
    
    private Collaborator(
        Guid id,
        Guid? collaboratorModuleId,
        string email,
        byte[] password,
        byte[] securityKey,
        List<ECollaboratorSector> sectors,
        DateTime createdAt,
        DateTime lastLogin,
        bool isAdmin,
        bool deleted,
        string? role)
    {
        Id = id;
        CollaboratorModuleId = collaboratorModuleId;
        Email = email;
        Password = password;
        SecurityKey = securityKey;
        Sectors = sectors;
        CreatedAt = createdAt;
        LastLogin = lastLogin;
        IsAdmin = isAdmin;
        Deleted = deleted;
        Role = role;
    }

    public static Collaborator Create(
        Guid id,
        Guid? collaboratorModuleId,
        string email,
        byte[] password,
        byte[] securityKey,
        bool isAdmin,
        List<ECollaboratorSector> sectors,
        string? role = null)
    {
        return new Collaborator(
            id,
            collaboratorModuleId,
            email,
            password,
            securityKey,
            sectors,
            DateTime.UtcNow,
            DateTime.UtcNow,
            isAdmin,
            false,
            string.IsNullOrWhiteSpace(role) ? null : role.Trim());
    }

    public void Delete()
    {
        Deleted = true;
    }

    public void Deactivate()
    {
        Deleted = true;
    }

    public void Activate()
    {
        Deleted = false;
    }

    public void AssignRole(string? role)
    {
        Role = string.IsNullOrWhiteSpace(role) ? null : role.Trim();
    }

    public void SetSectors(IEnumerable<ECollaboratorSector> sectors)
    {
        Sectors = sectors?.Distinct().ToList() ?? new List<ECollaboratorSector>();
    }

    public void RecordLogin(DateTime atUtc)
    {
        LastLogin = atUtc;
    }

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        Email = email.Trim();
    }

    public void ChangePassword(byte[] password)
    {
        if (password is null || password.Length == 0)
            throw new ArgumentException("Password is required.", nameof(password));

        Password = password;
    }
}