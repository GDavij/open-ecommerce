using Azure.Storage.Blobs;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.SendJobApplication;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Enums;
using Core.Modules.HumanResources.Domain.Exceptions.JobApplication;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Commands.JobApplications.SendJobApplication;

internal class SendJobApplicationCommandHandler : ISendJobApplicationCommandHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly BlobServiceClient _blobClient;

    public SendJobApplicationCommandHandler(IHumanResourcesContext dbContext, BlobServiceClient blobClient)
    {
        _dbContext = dbContext;
        _blobClient = blobClient;
    }

    public async Task Handle(SendJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var existentJobApplication = await _dbContext.JobApplications
            .FirstOrDefaultAsync(j => (j.Email == request.Email || j.Phone == request.Phone) && j.Sector == request.Sector, cancellationToken);
        
        if (existentJobApplication is not null)
        {
            throw new AlreadyExistentJobApplicationForSector(request.Sector, request.Email, request.Phone);
        }
        
        var container = _blobClient.GetBlobContainerClient(AzureBlobStorageContainers.JobApplicationsResumes);
        var blobName = $"{Guid.NewGuid()}.pdf";

        await container.UploadBlobAsync(blobName, request.Resume.OpenReadStream(), cancellationToken);

        var jobApplication = JobApplication.Submit(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.Age,
            request.Sector,
            $"{container.Uri.AbsoluteUri}/{blobName}",
            request.SocialLinks.Select(s => new SocialLink
            {
                Id = Guid.NewGuid(),
                SocialMedia = s.SocialMedia,
                URL = s.Url
            }).ToList(),
            DateTime.UtcNow);

        _dbContext.JobApplications.Add(jobApplication);
        
        await _dbContext.SaveChangesAsync();
    }
}