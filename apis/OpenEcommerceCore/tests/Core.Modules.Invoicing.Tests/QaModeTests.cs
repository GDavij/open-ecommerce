using System;
using Core.Modules.Shared.Qa;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class QaModeTests
{
    [Theory]
    [InlineData("Production", "true")]
    [InlineData("Production", "false")]
    [InlineData("Staging", "true")]
    [InlineData(null, "true")]
    public void QaMode_StaysOffOutsideLocalEnvironments(string? environmentName, string header)
    {
        QaMode.IsEnabled(environmentName, header).ShouldBeFalse();
    }

    [Fact]
    public void QaMode_HeaderFalseWinsOverTheEnvironmentVariable()
    {
        var previous = Environment.GetEnvironmentVariable(QaMode.Variable);
        Environment.SetEnvironmentVariable(QaMode.Variable, "true");
        try
        {
            QaMode.IsEnabled("Development", "false").ShouldBeFalse();
            QaMode.IsEnabled("Development", "true").ShouldBeTrue();
            QaMode.IsEnabled("Testing", null).ShouldBeTrue();
        }
        finally
        {
            Environment.SetEnvironmentVariable(QaMode.Variable, previous);
        }
    }

    [Fact]
    public void QaMode_IsOffWhenNeitherTheHeaderNorTheVariableIsSet()
    {
        var previous = Environment.GetEnvironmentVariable(QaMode.Variable);
        Environment.SetEnvironmentVariable(QaMode.Variable, null);
        try
        {
            QaMode.IsEnabled("Development", null).ShouldBeFalse();
        }
        finally
        {
            Environment.SetEnvironmentVariable(QaMode.Variable, previous);
        }
    }
}
