using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Core.Modules.Invoicing.Infrastructure.Fiscal;

/// <summary>
/// Calls the official NF-e homologation and NFS-e Produção Restrita hosts.
/// Production hosts are rejected before a request is sent. This client has no mock response.
/// </summary>
public sealed class HomologationFiscalClient : IDisposable
{
    public const string NfeStatusUrl = "https://homologacao.nfe.fazenda.sp.gov.br/ws/nfestatusservico4.asmx";
    public const string NfseRestrictedUrl = "https://sefin.producaorestrita.nfse.gov.br/API/SefinNacional/docs/index";
    public const string ProductionNfeUrl = "https://nfe.fazenda.sp.gov.br/ws/nfeautorizacao4.asmx";

    private readonly HttpClient _http;

    public HomologationFiscalClient(HttpMessageHandler? handler = null)
    {
        _http = handler is null
            ? new HttpClient(CreateHandler(), disposeHandler: true)
            : new HttpClient(handler, disposeHandler: false);
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<HomologationResponse> GetNfeStatusAsync(CancellationToken cancellationToken = default)
    {
        EnsureTestHost(new Uri(NfeStatusUrl));
        using var response = await _http.GetAsync(NfeStatusUrl, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return new HomologationResponse(NfeStatusUrl, (int)response.StatusCode, body);
    }

    public async Task<HomologationResponse> GetNfseRestrictedAsync(CancellationToken cancellationToken = default)
    {
        EnsureTestHost(new Uri(NfseRestrictedUrl));
        using var response = await _http.GetAsync(NfseRestrictedUrl, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return new HomologationResponse(NfseRestrictedUrl, (int)response.StatusCode, body);
    }

    public static void EnsureTestHost(Uri uri)
    {
        var host = uri.Host;
        var allowed = host.Equals("homologacao.nfe.fazenda.sp.gov.br", StringComparison.OrdinalIgnoreCase)
            || host.Equals("sefin.producaorestrita.nfse.gov.br", StringComparison.OrdinalIgnoreCase);
        if (!allowed)
            throw new InvalidOperationException($"Refusing {uri}. Only SEFAZ homologation and NFS-e Produção Restrita are allowed.");
    }

    public void Dispose() => _http.Dispose();

    private static HttpClientHandler CreateHandler()
    {
        var root = LoadIcpBrasilRoot();
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = (_, certificate, chain, errors) =>
            TrustsIcpBrasil(certificate, chain, errors, root);
        return handler;
    }

    private static X509Certificate2 LoadIcpBrasilRoot()
    {
        using var stream = typeof(HomologationFiscalClient).Assembly.GetManifestResourceStream("icp-brasil-raiz-v10.pem")
            ?? throw new InvalidOperationException("ICP-Brasil v10 root is not embedded.");
        using var reader = new StreamReader(stream);
        return X509Certificate2.CreateFromPem(reader.ReadToEnd());
    }

    private static bool TrustsIcpBrasil(
        X509Certificate? certificate,
        X509Chain? presented,
        SslPolicyErrors errors,
        X509Certificate2 root)
    {
        if (certificate is null || errors.HasFlag(SslPolicyErrors.RemoteCertificateNameMismatch))
            return false;
        if (errors == SslPolicyErrors.None)
            return true;

        using var chain = new X509Chain();
        chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        chain.ChainPolicy.CustomTrustStore.Add(root);
        chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
        if (presented is not null)
        {
            foreach (var element in presented.ChainElements)
                chain.ChainPolicy.ExtraStore.Add(element.Certificate);
        }

        return chain.Build(new X509Certificate2(certificate));
    }
}

public sealed record HomologationResponse(string Url, int StatusCode, string Body);
