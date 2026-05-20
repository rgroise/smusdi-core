using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Smusdi.Sample;

internal partial class AutoRegistrator
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        new Smusdi.Sample.BeforeRun.ServicesRegistrator().Add(services, configuration);
        new Smusdi.Sample.BackgroundServices.ServicesRegistrator().Add(services, configuration);
    }
}
