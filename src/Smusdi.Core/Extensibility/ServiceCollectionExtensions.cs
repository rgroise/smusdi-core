using Smusdi.Extensibility;

namespace Smusdi.Core.Extensibility;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplicationServices<T>(IConfiguration configuration)
        where T : IBaseServicesRegistrator
        {
            var registrators = ScrutorHelpers.GetImplementationsOf<T>(configuration);
            foreach (var registrator in registrators)
            {
                registrator.Add(services, configuration);
            }

            return services;
        }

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

        public IServiceCollection AddApplicationServicesAOT(IConfiguration configuration)
        {
            AotRegistrator.RegisterServices(services, configuration);
            return services;
        }
    }
}
