using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ScenarioControl;

public static class ScenarioDoubleHost
{
    public static WebApplication Build(string service, string route, string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var database = builder.Configuration["ScenarioDoubles:Database"];
        if (string.IsNullOrWhiteSpace(database))
            database = ScenarioControlPaths.DefaultPath;

        builder.Services.AddSingleton(new SqliteScenarioControl(database));
        var app = builder.Build();

        app.MapGet("/healthz", () => Results.Ok(new { service, callsNetwork = false }));
        app.MapPost(route, async (HttpRequest request, SqliteScenarioControl store, IHostEnvironment environment) =>
        {
            var flag = request.Headers[ScenarioServices.ForwardedFlagHeader].ToString();
            string? subject = null;
            if (request.ContentLength is > 0)
            {
                using var document = await JsonDocument.ParseAsync(request.Body);
                if (document.RootElement.TryGetProperty("subject", out var subjectValue))
                    subject = subjectValue.GetString();
                if (string.IsNullOrWhiteSpace(flag)
                    && document.RootElement.TryGetProperty("featureFlag", out var flagValue))
                    flag = flagValue.GetString();
            }

            var decision = store.Resolve(service, flag, environment.EnvironmentName);
            return Results.Ok(new
            {
                service = decision.Service,
                forced = decision.Forced,
                scenario = decision.Scenario,
                source = decision.Source,
                approved = decision.Approved,
                reason = decision.Reason,
                trackingNumber = decision.TrackingNumber,
                subject,
                callsNetwork = false
            });
        });

        return app;
    }
}
