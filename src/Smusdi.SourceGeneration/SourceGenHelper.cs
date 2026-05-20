using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Smusdi.SourceGeneration;

internal static class SourceGenHelper
{
    internal static void GenerateAutoRegistratorForImplementations(
        IncrementalGeneratorInitializationContext context,
        SourceGenDebugInfo debugInfo,
        string interfaceName,
        string generatedClassName,
        string smusdiGlueRegistratorSetter)
    {
        var provider = InterfaceImplementationsProviderFactory(context, debugInfo, interfaceName);
        context.RegisterSourceOutput(provider, (ctx, symbols) =>
        {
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
                    internal static void Register(IServiceCollection services, IConfiguration conf)
                    {
                        Console.WriteLine("[{{generatedClassName}}] Found {{symbols.Length}} registrators");

                        {{string.Join("\n\t\t", symbols.Select(s => $"new {s}().Add(services, conf);"))}}
                    }

                    [ModuleInitializer]
                    public static void Init() => SmusdiCoreGlue.{{smusdiGlueRegistratorSetter}}(Register);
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
        (ctx, _) =>
        {
            debugInfo.InitCount++;
            var node = ctx.Node;
            return ctx.SemanticModel.GetDeclaredSymbol(node);
        })
    .Where(
        symbol => symbol is INamedTypeSymbol nts &&
        nts.AllInterfaces.Select(x => x.Name).Contains(interfaceName))
    .Collect();
}
