using ScenarioControl;

namespace ApprovalDouble;

public class ApprovalHost
{
    public static WebApplication Build(string[] args) =>
        ScenarioDoubleHost.Build(ScenarioServices.Approval, "/v1/decide", args);

    public static void Main(string[] args) => Build(args).Run();
}
