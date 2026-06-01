using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Smusdi.Extensibility;

/// <summary>
/// Lightweight hook used by the application to register generated services into Smusdi.Core.
/// The application assembly (AutoRegistratorGen) should call SetAppRegistrator from a
/// ModuleInitializer to keep Program.cs a one-liner while remaining NativeAOT-friendly.
/// </summary>
public static class SmusdiCoreGlue
{
    public static Action<IServiceCollection, IConfiguration>? TestingRegistrator { get; private set; }
    public static Action<IServiceCollection, IConfiguration>? AppRegistrator { get; private set; }

    public static void SetAppRegistrator(Action<IServiceCollection, IConfiguration> registrator) => AppRegistrator = registrator;
    public static void SetTestingRegistrator(Action<IServiceCollection, IConfiguration> registrator) => TestingRegistrator = registrator;
}
