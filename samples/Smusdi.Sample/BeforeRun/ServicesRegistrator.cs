using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Smusdi.Extensibility;

namespace Smusdi.Sample.BeforeRun;

internal class ServicesRegistrator : IServicesRegistrator
    {
        public IServiceCollection Add(IServiceCollection services, IConfiguration configuration)
        {
            Console.WriteLine("[Smusdi.Sample.BeforeRun] Services registered");
            return services.AddScoped<ITestingService, TestingService>();
        }
    }
