using Serilog;

namespace VcbRateCollector.Infrastructure;

public class Logging
{
    public static void Init()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("logs/usd-rate-.log",
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }

}
