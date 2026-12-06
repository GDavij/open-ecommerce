using Core.Modules.HumanResources.Domain.Enums;
using Core.Modules.HumanResources.Domain.Exceptions.JobApplication;
using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.HumanResources.Domain.Entities;

internal sealed class JobApplication
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string? LastName { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public int Age { get; init; }
    public ECollaboratorSector Sector { get; init; }
    public ApplicationProcess ProcessStep { get; private set; }
    public string ResumeURL { get; init; } = string.Empty;
    public List<SocialLink> SocialLinks { get; init; } = new();
    public DateTime CreatedAt { get; init; }

    public static JobApplication Submit(
        string firstName,
        string? lastName,
        string email,
        string phone,
        int age,
        ECollaboratorSector sector,
        string resumeUrl,
        List<SocialLink> socialLinks,
        DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new InvalidJobApplicationDetailsException("First name is required.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new InvalidJobApplicationDetailsException("Email is not valid.");
        if (string.IsNullOrWhiteSpace(phone))
            throw new InvalidJobApplicationDetailsException("Phone is required.");
        if (age is < 13 or > 120)
            throw new InvalidJobApplicationDetailsException("Age must be greater than 12 and no more than 120.");
        if (string.IsNullOrWhiteSpace(resumeUrl))
            throw new InvalidJobApplicationDetailsException("Resume URL is required.");

        return new JobApplication
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = string.IsNullOrWhiteSpace(lastName) ? null : lastName.Trim(),
            Email = email.Trim(),
            Phone = phone.Trim(),
            Age = age,
            Sector = sector,
            ProcessStep = ApplicationProcess.OnDatabase,
            ResumeURL = resumeUrl,
            SocialLinks = socialLinks,
            CreatedAt = createdAt
        };
    }

    public void MoveTo(ApplicationProcess step)
    {
        ProcessStep = step;
    }
}


