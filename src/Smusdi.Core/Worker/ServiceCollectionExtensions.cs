using Smusdi.Extensibility;

namespace Smusdi.Core.Worker;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWorkerTasks(this IServiceCollection services, IConfiguration configuration)
    {
        foreach (var implem in SmusdiCoreGlue.GetTypesForInterface<IWorkerTask>())
        {
            services.AddScoped(typeof(IWorkerTask), implem);
        }

        return services;
    }
}
