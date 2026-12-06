using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;

public record SearchCollaboratorsQuery(ECollaboratorSector? Sector, bool? IsDeleted, string SearchTerm = "") ;
