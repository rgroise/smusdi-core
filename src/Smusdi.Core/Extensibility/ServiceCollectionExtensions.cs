using Smusdi.Extensibility;

namespace Smusdi.Core.Extensibility;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddBeforeRunImplementations(IConfiguration configuration)
        {
            foreach (var implem in SmusdiCoreGlue.GetTypesForInterface<IBeforeRun>())
            {
                services.AddScoped(typeof(IBeforeRun), implem);
            }

            return services;
        }
    }
}
