using System;
using Core.Modules.Stock.Application.Http.Commands.RemoveImageFromProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;
using Shouldly;
using FluentValidation;
using Xunit;

namespace Core.Modules.Stock.Tests.UseCases.Http.Commands.RemoveImageFromProduct;

public class RemoveImageFromProductCommandValidatorTests
{
    private readonly AbstractValidator<RemoveImageFromProductCommand> _validator;

    public RemoveImageFromProductCommandValidatorTests()
    {
        _validator = new RemoveImageFromProductCommandValidator();
    }

    [Fact]
    internal void ShouldAcceptValidCommand()
    {
        //Arrange
        var command = new RemoveImageFromProductCommand
        {
            Id = Guid.NewGuid()
        };

        //Act
        var results = _validator.Validate(command);

        //Assert
        results.IsValid
            .ShouldBeTrue();

        results.Errors.Count
            .ShouldBe(0);
    }

    [Fact]
    internal void ShouldNegateInvalidCommandWithEmptyValues()
    {
        //Arrange
        var command = new RemoveImageFromProductCommand
        {
            Id = Guid.Empty
        };

        //Act
        var results = _validator.Validate(command);

        //Assert
        results.IsValid
            .ShouldBeFalse();

        results.Errors.Count
            .ShouldBe(1);
    }
}