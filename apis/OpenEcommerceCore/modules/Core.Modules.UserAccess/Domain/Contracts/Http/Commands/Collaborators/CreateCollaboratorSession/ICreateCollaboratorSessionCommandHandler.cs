using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Collaborators.CreateCollaboratorSession;

public interface ICreateCollaboratorSessionCommandHandler
{
    Task<ValidationResult<CreateCollaboratorSessionResponse>> Handle(CreateCollaboratorSessionCommand request, CancellationToken cancellationToken);
}
