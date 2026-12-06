namespace Core.Integration.Tests;

/*
Parked on 2026-11-13. The suite stays mocked.
These tests call the official NF-e homologation and NFS-e Produção Restrita hosts.
Uncomment this class when a client certificate is ready.

using System;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Infrastructure.Fiscal;
using Core.Modules.Shared.Qa;
using Shouldly;
using Xunit;

public class ExternalHomologationTests
{
    [Fact]
    public async Task NfeHomologation_CallsSaoPauloStatusWithoutAMock()
    {
        using var client = new HomologationFiscalClient();
        var response = await client.GetNfeStatusAsync();

        response.Url.ShouldBe(HomologationFiscalClient.NfeStatusUrl);
        response.StatusCode.ShouldBe(403);
        response.Body.ShouldContain("Forbidden");
        response.Body.ShouldNotContain(QaMode.SimulatedSefazProtocol);
    }

    [Fact]
    public async Task NfseRestrictedProduction_CallsTheNationalTestHostWithoutAMock()
    {
        using var client = new HomologationFiscalClient();
        var response = await client.GetNfseRestrictedAsync();

        response.Url.ShouldBe(HomologationFiscalClient.NfseRestrictedUrl);
        response.StatusCode.ShouldBe(403);
        response.Body.ShouldContain("Forbidden");
        response.Body.ShouldNotContain("QA-NOT-AN-NFSE");
    }

    [Fact]
    public void ProductionSefazHost_IsRefusedBeforeAnyRequest()
    {
        var production = new Uri(HomologationFiscalClient.ProductionNfeUrl);
        var error = Should.Throw<InvalidOperationException>(() => HomologationFiscalClient.EnsureTestHost(production));
        error.Message.ShouldContain("nfe.fazenda.sp.gov.br");
    }
}
*/
