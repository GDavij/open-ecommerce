using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace ScenarioControl;

public sealed record ScenarioAnswer(
    bool Forced,
    bool Approved,
    string? Reason,
    string? Scenario,
    string? Source,
    string? TrackingNumber,
    bool CallsNetwork);

public static class ScenarioDoubleEndpoints
{
    public static void Configure(IConfiguration configuration, HttpClient client, string key, string fallback)
    {
        var raw = configuration[key];
        if (string.IsNullOrWhiteSpace(raw))
            raw = fallback;
        if (!raw.EndsWith('/'))
            raw += "/";
        client.BaseAddress = new Uri(raw);
        client.Timeout = TimeSpan.FromSeconds(3);
    }
}

public static class ScenarioDoubleClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static ScenarioAnswer Post(HttpClient client, string path, string? featureFlag, string subject)
    {
        var body = JsonSerializer.Serialize(new { subject, featureFlag });
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        if (!string.IsNullOrWhiteSpace(featureFlag))
            request.Headers.TryAddWithoutValidation(ScenarioServices.ForwardedFlagHeader, featureFlag);

        using var response = client.Send(request);
        var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            return new ScenarioAnswer(
                true,
                false,
                $"Scenario double returned {(int)response.StatusCode}.",
                "fail",
                "double",
                null,
                false);
        }

        var answer = JsonSerializer.Deserialize<ScenarioAnswer>(json, JsonOptions);
        return answer ?? new ScenarioAnswer(true, false, "Scenario double returned an empty body.", "fail", "double", null, false);
    }
}
