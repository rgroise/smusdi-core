using ServiceScan.SourceGenerator;
using Smusdi.Extensibility;

namespace Smusdi.Core.Extensibility;

public static partial class AotRegistrator
{
    [ScanForTypes(AssignableTo = typeof(IServicesRegistrator), HandlerTemplate = "new T().Add(services, configuration)")]
    public static partial void RegisterServices(IServiceCollection services, IConfiguration configuration);
}
