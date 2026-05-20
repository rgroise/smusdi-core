using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Smusdi.Extensibility;

namespace Smusdi.SourceGeneration;

[Generator]
public partial class TestGenerator : IIncrementalGenerator
{
    private static int cdCount = 0;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) =>
        {
            return node is ClassDeclarationSyntax;
        }, (ctx, _) =>
        {
            cdCount++;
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
                using Microsoft.Extensions.Configuration;
                using Microsoft.Extensions.DependencyInjection;
                using System.Diagnostics.CodeAnalysis;

                // Found {{string.Join(", ", symbols)}}
                // gen ran {{cdCount}} times

                [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
                public class AutoRegistratorGen
                {
                    public static void Test() => Console.WriteLine("Test");

                    public static void Register(IServiceCollection services, IConfiguration conf)
                    {
                        Console.WriteLine("[GENERATED] Hello World!");
                        Console.WriteLine("[GENERATED] Found {{symbols.Length}} registrators");

                        {{string.Join("\n\t\t", symbols.Select(s => $"new {s}().Add(services, conf);"))}}
                    }
                }
                """;

            ctx.AddSource("HelloWorld.g.cs", source.ReplaceLineEndings());
        });
    }
}
