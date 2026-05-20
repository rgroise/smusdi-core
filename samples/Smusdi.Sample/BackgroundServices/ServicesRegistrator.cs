using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Smusdi.Extensibility;

namespace Smusdi.Sample.BackgroundServices;

internal class ServicesRegistrator : IServicesRegistrator
{
    public IServiceCollection Add(IServiceCollection services, IConfiguration configuration)
    {
        Console.WriteLine("[Smusdi.Sample.BackgroundServices.ServicesRegistrator] Services Registered !");

        return services.AddHostedService<HelloDeferredBackgroundService>()
            .AddHostedService<CoucoucDeferredBackgroundService>();
    }
}
