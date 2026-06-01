using Smusdi.Extensibility;

namespace Smusdi.Core.Extensibility;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddBeforeRunImplementations(IConfiguration configuration)
        {
            var smusdiOptions = SmusdiOptions.GetSmusdiOptions(configuration);
            services.Scan(scan => scan
                .FromAssembliesOrApplicationDependencies(smusdiOptions)
                .AddClasses(c => c.AssignableTo<IBeforeRun>().Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition), false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            return services;
        }
    }
}
