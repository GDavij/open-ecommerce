using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using ScenarioControl;

namespace Core.Modules.Ordering.Application.Commands.Checkout;

internal sealed class FlaggedPaymentAuthorizer : IPaymentAuthorizer
{
    private readonly LocalPaymentAuthorizer _local = new();
    private readonly IScenarioControl _control;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IHttpContextAccessor _httpContext;
    private readonly IHostEnvironment _environment;

    public FlaggedPaymentAuthorizer(
        IScenarioControl control,
        IHttpClientFactory httpFactory,
        IHttpContextAccessor httpContext,
        IHostEnvironment environment)
    {
        _control = control;
        _httpFactory = httpFactory;
        _httpContext = httpContext;
        _environment = environment;
    }

    public PaymentAuthorization Authorize(CheckoutOrderCommand command)
    {
        var header = _httpContext.HttpContext?.Request.Headers[ScenarioServices.PaymentHeader].ToString();
        var decision = _control.Resolve(ScenarioServices.Payment, header, _environment.EnvironmentName);
        if (!decision.Forced)
            return _local.Authorize(command);

        ScenarioAnswer answer;
        try
        {
            answer = ScenarioDoubleClient.Post(
                _httpFactory.CreateClient(ScenarioServices.PaymentClient),
                "/v1/authorize",
                header,
                command.PaymentMethod ?? string.Empty);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return PaymentAuthorization.Decline("Payment scenario double is unavailable.");
        }

        return answer.Approved
            ? PaymentAuthorization.Approve()
            : PaymentAuthorization.Decline(answer.Reason ?? "Payment scenario double declined.");
    }
}
