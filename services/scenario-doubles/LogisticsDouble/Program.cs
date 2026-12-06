using ScenarioControl;

namespace LogisticsDouble;

public class LogisticsHost
{
    public static WebApplication Build(string[] args) =>
        ScenarioDoubleHost.Build(ScenarioServices.Logistics, "/v1/dispatch", args);

    public static void Main(string[] args) => Build(args).Run();
}
