using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Core.Modules.HumanResources.Application.Http.Commands.JobApplications.SendJobApplication;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.SendJobApplication;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Exceptions.JobApplication;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.HumanResources.Tests.UseCases.JobApplications;

public class SendJobApplicationCommandHandlerTests
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly BlobServiceClient _blobClient;
    private readonly SendJobApplicationCommandHandler _handler;

    public SendJobApplicationCommandHandlerTests()
    {
        _dbContext = Substitute.For<IHumanResourcesContext>();
        _blobClient = Substitute.For<BlobServiceClient>();

        _handler = new SendJobApplicationCommandHandler(_dbContext, _blobClient);
    }

    [Fact]
    public async Task ShouldThrowAlreadyExistentJobApplicationForSector_WhenSameEmailAndSectorExists()
    {
        // Arrange
        var sector = ECollaboratorSector.Stock;
        var email = "applicant@example.com";
        var phone = "+5511999999999";

        var existingApplication = new JobApplication
        {
            Id = Guid.NewGuid(),
            Email = email,
            Phone = phone,
            Sector = sector
        };

        var applications = new List<JobApplication> { existingApplication }.AsQueryable().BuildMockDbSet();
        _dbContext.JobApplications.Returns(applications);

        var command = new SendJobApplicationCommand
        {
            FirstName = "Carlos",
            LastName = "Silva",
            Email = email,
            Phone = phone,
            Age = 28,
            Sector = sector,
            Resume = Substitute.For<IFormFile>(),
            SocialLinks = new List<Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas.SocialLinkRequestSchema>()
        };

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<AlreadyExistentJobApplicationForSector>(act);
    }
}
