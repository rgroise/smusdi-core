using Serilog;
using Smusdi.Extensibility;

namespace Smusdi.Sample.BeforeRun;

internal class SomeActionsBeforeRun : IBeforeRun
{
    //private readonly ITestingService testingService;
    private readonly ILogger logger;

    public SomeActionsBeforeRun(ILogger logger)
    {
        this.logger = logger;
    }

    public async Task Execute()
    {
        this.logger.Information("Executing SomeActionsBeforeRun...");
        this.logger.Information("SomeActionsBeforeRun executed.");
    }
}
