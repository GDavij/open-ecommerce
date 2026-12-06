using ScenarioControl;

namespace PaymentDouble;

public class PaymentHost
{
    public static WebApplication Build(string[] args) =>
        ScenarioDoubleHost.Build(ScenarioServices.Payment, "/v1/authorize", args);

    public static void Main(string[] args) => Build(args).Run();
}
