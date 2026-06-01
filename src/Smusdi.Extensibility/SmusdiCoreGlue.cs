namespace Smusdi.Extensibility;

public static class SmusdiCoreGlue
{
    private static Dictionary<string, List<Type>> TypesRegistry { get; } = [];

    public static List<Type> GetTypesForInterface<T>() => TypesRegistry[typeof(T).Name];

    public static IEnumerable<T> GetImplementationsWithDefaultConstructor<T>()
        where T : class
    {
        var types = TypesRegistry[typeof(T).Name] ?? [];
        foreach (var type in types)
        {
            if (type.GetConstructor([])?.Invoke([]) is T implem)
            {
                yield return implem;
            }
        }
    }

    public static void RegisterTypesForInterface(Type[] types, string interfaceName)
    {
        if (TypesRegistry.TryGetValue(interfaceName, out var list))
        {
            list.AddRange(types);
        }
        else
        {
            TypesRegistry[interfaceName] = [.. types];
        }
    }
}
