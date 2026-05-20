using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Smusdi.Extensibility;

namespace Smusdi.SourceGeneration;

[Generator]
public partial class ServiceRegistratorGenerator : IIncrementalGenerator
{
    private static int predicateCount = 0;
    private static int initCount = 0;
    private static int genCount = 0;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) =>
        {
            predicateCount++;
            return node is ClassDeclarationSyntax;
        }, (ctx, _) =>
        {
            initCount++;
            var node = ctx.Node;
            return ctx.SemanticModel.GetDeclaredSymbol(node);
        })
        .Where(
            symbol => symbol is INamedTypeSymbol nts &&
            nts.AllInterfaces.Select(x => x.Name).Contains(nameof(IServicesRegistrator)))
        .Collect();

        context.RegisterSourceOutput(provider, (ctx, symbols) =>
        {
            var source = $$"""
                using System.Runtime.CompilerServices;
                using Microsoft.Extensions.Configuration;
                using Microsoft.Extensions.DependencyInjection;
                using System.Diagnostics.CodeAnalysis;

                // Predicate ran {{predicateCount}} times
                // Initialization ran {{initCount}} times
                // Generator ran {{++genCount}} times

                // Found {{symbols.Length}} service registrators

                [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
                public static class SmusdiAutoRegistrator
                {
                    public static void Register(IServiceCollection services, IConfiguration conf)
                    {
                        Console.WriteLine("[SmusdiAutoRegistrator] Found {{symbols.Length}} registrators");

                        {{string.Join("\n\t\t", symbols.Select(s => $"new {s}().Add(services, conf);"))}}
                    }

                    [ModuleInitializer]
                    public static void Init() => Smusdi.Core.SmusdiCoreGlue.SetAppRegistrator(Register);
                }
                """;

            ctx.AddSource("SmusdiAutoRegistrator.g.cs", source.ReplaceLineEndings());
        });
    }
}
