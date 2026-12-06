using System;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Shared.Qa;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class NfsePortTests
{
    [Fact]
    public async Task LocalAdapter_StaysUnauthorizedWhenQaModeIsOff()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Production");
        var service = new LocalNfseIntegrationService(environment, Substitute.For<IHttpContextAccessor>());

        var result = await service.TransmitServiceInvoiceAsync("Consultoria", 150m);

        result.IsAuthorized.ShouldBeFalse();
        result.ProtocolNumber.ShouldBeEmpty();
        result.StatusMotivo.ShouldBe("No NFS-e endpoint is configured.");
    }

    [Fact]
    public async Task LocalAdapter_ReturnsTheQaProtocolWithoutANetworkClient()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Development");
        var context = new DefaultHttpContext();
        context.Request.Headers[QaMode.HeaderName] = "true";
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(context);
        var service = new LocalNfseIntegrationService(environment, accessor);

        var result = await service.TransmitServiceInvoiceAsync("Consultoria", 150m);

        result.IsAuthorized.ShouldBeTrue();
        result.ProtocolNumber.ShouldBe(QaMode.SimulatedNfseProtocol);
        result.StatusCode.ShouldBe(0);
        typeof(LocalNfseIntegrationService).GetFields(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
            .ShouldNotContain(field => field.FieldType.Name.Contains("HttpClient"));
    }
}
