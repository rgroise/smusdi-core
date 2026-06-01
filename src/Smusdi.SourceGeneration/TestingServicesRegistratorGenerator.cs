using Microsoft.CodeAnalysis;

namespace Smusdi.SourceGeneration;

[Generator]
public partial class TestingServicesRegistratorGenerator : IIncrementalGenerator
{
    private static readonly SourceGenDebugInfo DebugInfo = new();

    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        SourceGenHelper.GenerateAutoRegistratorForImplementations(
        context,
        DebugInfo,
        "ITestingServicesRegistrator",
        "SmusdiAutoRegistrator",
        "SetTestingRegistrator");
}
