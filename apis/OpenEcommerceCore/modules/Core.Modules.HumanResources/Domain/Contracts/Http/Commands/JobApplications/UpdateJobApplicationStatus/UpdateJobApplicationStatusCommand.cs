using Core.Modules.HumanResources.Domain.Enums;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.UpdateJobApplicationStatus;

public record UpdateJobApplicationStatusCommand(Guid Id, ApplicationProcess ProcessStatus) ; 

public record HttpApiUpdateJobApplicationStatusRequestSchema(ApplicationProcess Status);
