using System.Collections.Generic;

namespace Core.Modules.Shared.Qa;

/// <summary>
/// Official test targets the local profile stands in for.
/// None of these entries open a network connection, and none use AWS.
/// </summary>
public static class MockedIntegrationCatalog
{
    public const string NfeHomologationUrl = "https://homologacao.nfe.fazenda.sp.gov.br/ws/nfeautorizacao4.asmx";
    public const string NfseRestrictedUrl = "https://sefin.producaorestrita.nfse.gov.br/API/SefinNacional";

    public static IReadOnlyList<MockedIntegration> All { get; } =
    [
        new("nfe-sefaz", NfeHomologationUrl, QaMode.SimulatedSefazProtocol, false),
        new("nfse-nacional", NfseRestrictedUrl, QaMode.SimulatedNfseProtocol, false),
        new("payment", "local-authorizer", "approved-unless-payment-method-is-Decline", false),
        new("payment-double", "http://127.0.0.1:5071", "forced-by-database-or-feature-flag", false),
        new("logistics-double", "http://127.0.0.1:5072", "forced-by-database-or-feature-flag", false),
        new("approval-double", "http://127.0.0.1:5073", "forced-by-database-or-feature-flag", false),
        new("fiscal-ocr", "local-parser", "QaMock", false),
        new("broker", "in-memory", "in-memory", false),
        new("blob", "in-memory", "in-memory", false)
    ];
}

public sealed record MockedIntegration(
    string Service,
    string OfficialTestTarget,
    string MockResult,
    bool CallsNetwork);
