using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;

namespace Core.Modules.HumanResources.Domain.Entities;

internal sealed class Address
{
    public Guid Id { get; init; }
    public Collaborator Collaborator { get; init; } = null!;
    public Guid CollaboratorId { get; init; }
    public State State { get; private set; } = default!;
    public Guid StateId { get; private set; }
    public int ZipCode { get; private set; }
    public string Neighbourhood { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;

    public static Address Create(
        State state,
        string neighbourhood,
        string street,
        int zipCode,
        Collaborator? collaborator = null)
    {
        if (state is null)
            throw new InvalidCollaboratorProfileException("Address state is required.");
        if (string.IsNullOrWhiteSpace(neighbourhood))
            throw new InvalidCollaboratorProfileException("Neighbourhood is required.");
        if (string.IsNullOrWhiteSpace(street))
            throw new InvalidCollaboratorProfileException("Street is required.");
        if (zipCode <= 0)
            throw new InvalidCollaboratorProfileException("Zip code is not valid.");

        return new Address
        {
            Id = Guid.NewGuid(),
            Collaborator = collaborator!,
            CollaboratorId = collaborator?.Id ?? Guid.Empty,
            State = state,
            StateId = state.Id,
            Neighbourhood = neighbourhood.Trim(),
            Street = street.Trim(),
            ZipCode = zipCode
        };
    }
}
