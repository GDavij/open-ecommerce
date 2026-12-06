using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;

/// <summary>Minimal driver registration shared with logistics; contains no account credentials.</summary>
public record DriverRegisteredIntegrationEvent(Guid CollaboratorId, string Name, string PhoneNumber);
