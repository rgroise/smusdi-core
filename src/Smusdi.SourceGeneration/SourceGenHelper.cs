using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Smusdi.SourceGeneration;

internal static class SourceGenHelper
{
    internal static void GenerateAutoRegistratorForImplementations(IncrementalGeneratorInitializationContext context, SourceGenDebugInfo debugInfo, string interfaceName)
    {
        var provider = InterfaceImplementationsProviderFactory(context, debugInfo, interfaceName);
        context.RegisterSourceOutput(provider, (ctx, symbols) =>
        {
            var generatedClassName = $"{interfaceName}AutoRegistrator";

            var source = $$"""
                using Microsoft.Extensions.Configuration;
                using Microsoft.Extensions.DependencyInjection;
                using System.Diagnostics.CodeAnalysis;
                using System.Runtime.CompilerServices;
                using Smusdi.Extensibility;

                // Predicate ran {{debugInfo.PredicateCount}} times
                // Initialization ran {{debugInfo.InitCount}} times
                // Generator ran {{++debugInfo.GenCount}} times

                // Found {{symbols.Length}} implementations for {{interfaceName}}

                public static class {{generatedClassName}}
                {
                    internal static Type [] Implems {get; set; } = [{{string.Join(", ", symbols.Select(s => $"typeof ({s})"))}}];
                
                    [ModuleInitializer]
                    public static void Init() => SmusdiCoreGlue.RegisterTypesForInterface(Implems, "{{interfaceName}}");
                }
                """;

            ctx.AddSource($"{generatedClassName}.g.cs", source.ReplaceLineEndings());
        });
    }

    private static IncrementalValueProvider<ImmutableArray<ISymbol?>> InterfaceImplementationsProviderFactory(
    IncrementalGeneratorInitializationContext context,
    SourceGenDebugInfo debugInfo,
    string interfaceName)
    => context.SyntaxProvider.CreateSyntaxProvider(
        (node, _) =>
        {
            debugInfo.PredicateCount++;
            return node is ClassDeclarationSyntax;
        },
        (ctx, cancellationToken) =>
        {
            debugInfo.InitCount++;
            var node = ctx.Node;
            return ctx.SemanticModel.GetDeclaredSymbol(node, cancellationToken);
        })
    .Where(
        symbol => symbol is INamedTypeSymbol nts &&
        nts.AllInterfaces.Select(x => x.Name).Contains(interfaceName))
    .Collect();
}
