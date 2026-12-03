using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PlainToolkit.ObjectiveC.SourceGenerators;

[Generator]
public class TypeAliasGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor StructNotEmpty = new DiagnosticDescriptor(
        id: "POGEN001",
        title: "The struct is not empty",
        messageFormat: "Struct '{0}' must not contain instance fields",
        category: "SourceGenerator",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );
    
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var output = "";
        
        var structs = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                fullyQualifiedMetadataName: "PlainToolkit.ObjectiveC.Attributes.TypeAliasAttribute",
                predicate: (node, _) => node is StructDeclarationSyntax,
                transform: (ctx, _) => (INamedTypeSymbol) ctx.TargetSymbol
            ).Collect();
        
        context.RegisterSourceOutput(structs, (spc, source) =>
        {
            foreach (var symbol in source)
            {
                var ns = symbol.ContainingNamespace.ToDisplayString();
                var fields = symbol.GetMembers().OfType<IFieldSymbol>();
                var attribute = symbol.GetAttributes().First(v => v.AttributeClass!.ToDisplayString() == "PlainToolkit.ObjectiveC.Attributes.TypeAliasAttribute");

                if (fields.Any())
                {
                    var location = symbol.Locations.FirstOrDefault();

                    if (location != null)
                    {
                        spc.ReportDiagnostic(
                            Diagnostic.Create(
                                StructNotEmpty,
                                location,
                                symbol.Name
                            )
                        );
                    }

                    return;
                }

                output += 
                    """
                    
                    """;
            }
        });
    }
}