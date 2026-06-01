namespace Smusdi.Extensibility;

public static class SmusdiCoreGlue
{
    private static Dictionary<string, object[]> ImplemsRegistry { get; } = [];

    public static IEnumerable<T> GetImplementations<T>()
        where T : class => ImplemsRegistry[typeof(T).Name]
        .Select(x => x as T)
        .OfType<T>();

    public static void RegisterImplementations(object[] implems, string interfaceName) => ImplemsRegistry[interfaceName] = implems;
}
