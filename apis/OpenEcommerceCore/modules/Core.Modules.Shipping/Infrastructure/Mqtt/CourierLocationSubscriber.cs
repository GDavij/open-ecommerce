using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Application.Mqtt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;

namespace Core.Modules.Shipping.Infrastructure.Mqtt;

public sealed class CourierLocationSubscriber : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CourierLocationSubscriber> _logger;

    public CourierLocationSubscriber(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<CourierLocationSubscriber> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _configuration["Mqtt:Host"];
        if (string.IsNullOrWhiteSpace(host))
            host = "localhost";

        var port = 1883;
        var configuredPort = _configuration["Mqtt:Port"];
        if (int.TryParse(configuredPort, out var parsed) && parsed > 0)
            port = parsed;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ListenAsync(host, port, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "MQTT courier location subscription dropped. Retrying {Host}:{Port}", host, port);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }

    private async Task ListenAsync(string host, int port, CancellationToken stoppingToken)
    {
        var factory = new MqttFactory();
        using var client = factory.CreateMqttClient();

        client.ApplicationMessageReceivedAsync += async args =>
        {
            var segment = args.ApplicationMessage.PayloadSegment;
            var body = segment.Count == 0
                ? string.Empty
                : Encoding.UTF8.GetString(segment.Array!, segment.Offset, segment.Count);

            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var ingress = scope.ServiceProvider.GetRequiredService<CourierLocationIngress>();
                await ingress.ApplyAsync(body, stoppingToken);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Courier location message was not applied.");
            }
        };

        var user = _configuration["Mqtt:Username"];
        if (string.IsNullOrWhiteSpace(user))
            user = Environment.GetEnvironmentVariable("RABBITMQ_DEFAULT_USER");

        var password = _configuration["Mqtt:Password"];
        if (string.IsNullOrWhiteSpace(password))
            password = Environment.GetEnvironmentVariable("RABBITMQ_DEFAULT_PASS");

        var builder = new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithClientId($"open-ecommerce-shipping-{Guid.NewGuid():N}");

        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(password))
            builder.WithCredentials(user, password);

        var options = builder.Build();

        await client.ConnectAsync(options, stoppingToken);
        await client.SubscribeAsync(new MqttTopicFilterBuilder()
            .WithTopic(CourierLocationTopics.Subscription)
            .Build(), stoppingToken);

        _logger.LogInformation(
            "Subscribed to {Topic} on mqtt://{Host}:{Port}",
            CourierLocationTopics.Subscription,
            host,
            port);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        finally
        {
            if (client.IsConnected)
                await client.DisconnectAsync();
        }
    }
}
