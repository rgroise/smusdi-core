using Microsoft.CodeAnalysis;

namespace Smusdi.SourceGeneration;

[Generator]
public partial class BeforeRunRegistratorGenerator : IIncrementalGenerator
{
    private static readonly SourceGenDebugInfo DebugInfo = new();

    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        SourceGenHelper.GenerateAutoRegistratorForImplementations(
        context,
        DebugInfo,
        "IBeforeRun");
}
