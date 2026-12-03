namespace Core.Modules.UserAccess.Domain.Entities;

internal sealed class Client
{
    public Guid Id { get; init; }
    public Guid ClientModuleId { get; init; }
    public string Email { get; private set; }
    public byte[] Password { get; private set; }
    public byte[] SecurityKey { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastLogin { get; private set; }
    public bool Deleted { get; private set; }

    private Client(
        Guid id,
        Guid clientModuleId,
        string email,
        byte[] password,
        byte[] securityKey,
        DateTime createdAt,
        DateTime lastLogin,
        bool deleted)
    {
        Id = id;
        ClientModuleId = clientModuleId;
        Email = email;
        Password = password;
        SecurityKey = securityKey;
        CreatedAt = createdAt;
        LastLogin = lastLogin;
        Deleted = deleted;
    }

    public static Client Create(
        Guid id,
        Guid clientModuleId,
        string email,
        byte[] password,
        byte[] securityKey)
    {
        return new Client(
            id,
            clientModuleId,
            email,
            password,
            securityKey,
            DateTime.UtcNow,
            DateTime.UtcNow,
            false);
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
}