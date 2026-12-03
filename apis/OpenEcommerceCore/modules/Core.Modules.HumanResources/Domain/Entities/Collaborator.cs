using System.Linq;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;

namespace Core.Modules.HumanResources.Domain.Entities;

internal sealed class Collaborator
{
    public Guid Id { get; init; }
    public string FirstName { get; private set; } = string.Empty;
    public string? LastName { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public int Age { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public List<Contract> Contracts { get; init; } = new();
    public List<SocialLink> SocialLinks { get; private set; } = new();
    public List<Address> Addresses { get; private set; } = new();
    public int TotalContributionYears => Contracts.Sum(c => c.ContributionYears.Count);
    public double TotalHoursWorked => Contracts.Sum(c => c.ContributionYears.Sum(cy => cy.WorkHours.Sum(wh => wh.Duration.Ticks)));

    public static Collaborator Register(
        string firstName,
        string? lastName,
        string description,
        int age,
        string email,
        string phone,
        IReadOnlyCollection<Address> addresses,
        IReadOnlyCollection<Contract> contracts,
        bool allowEmptyAddress = false)
    {
        var profile = ValidatedProfile(firstName, lastName, description, age, email, phone);
        if (!allowEmptyAddress && addresses.Count == 0)
            throw new InvalidCollaboratorProfileException("A collaborator needs at least one address.");
        if (contracts.Count == 0)
            throw new InvalidCollaboratorProfileException("A collaborator needs at least one contract.");

        return new Collaborator
        {
            Id = Guid.NewGuid(),
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Description = profile.Description,
            Age = profile.Age,
            Email = profile.Email,
            Phone = profile.Phone,
            Addresses = addresses.ToList(),
            Contracts = contracts.ToList()
        };
    }

    public void CorrectProfile(
        string firstName,
        string? lastName,
        string description,
        int age,
        string email,
        string phone)
    {
        var profile = ValidatedProfile(firstName, lastName, description, age, email, phone);
        FirstName = profile.FirstName;
        LastName = profile.LastName;
        Description = profile.Description;
        Age = profile.Age;
        Email = profile.Email;
        Phone = profile.Phone;
    }

    internal static Collaborator Persisted(
        Guid id,
        string firstName,
        string email,
        List<Contract>? contracts = null)
    {
        return new Collaborator
        {
            Id = id,
            FirstName = firstName,
            Email = email,
            Contracts = contracts ?? new List<Contract>()
        };
    }

    private static (string FirstName, string? LastName, string Description, int Age, string Email, string Phone) ValidatedProfile(
        string firstName,
        string? lastName,
        string description,
        int age,
        string email,
        string phone)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new InvalidCollaboratorProfileException("First name is required.");
        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidCollaboratorProfileException("Description is required.");
        if (age is < 13 or > 120)
            throw new InvalidCollaboratorProfileException("Age must be greater than 12 and no more than 120.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
            throw new InvalidCollaboratorProfileException("Email is not valid.");
        if (string.IsNullOrWhiteSpace(phone) || phone.Count(char.IsDigit) < 8)
            throw new InvalidCollaboratorProfileException("Phone is not valid.");

        return (
            firstName.Trim(),
            string.IsNullOrWhiteSpace(lastName) ? null : lastName.Trim(),
            description.Trim(),
            age,
            email.Trim(),
            phone.Trim());
    }
}
