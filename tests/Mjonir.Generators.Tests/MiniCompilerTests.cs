using System;
using System.ComponentModel;
using Mjonir.Generators.Compiler;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Mjonir.Generators.Tests.Views;
using XamlX;
using XamlX.Parsers;
using Xunit;

namespace Mjonir.Generators.Tests;

public class MiniCompilerTests
{
    private const string MjonirXaml = "<TextBlock xmlns='clr-namespace:Mjonir.Controls;assembly=Mjonir' />";
    private const string MiniClass = "namespace Example { public class Valid { public int Foo() => 21; } }";
    private const string MiniValidXaml = "<Valid xmlns='clr-namespace:Example;assembly=Example' />";

    [Fact]
    public void Should_Resolve_Types_From_Simple_Valid_Xaml_Markup()
    {
        var xaml = XDocumentXamlParser.Parse(MiniValidXaml);
        var compilation = CreateBasicCompilation(MiniClass);
        MiniCompiler.CreateRoslyn(new RoslynTypeSystem(compilation)).Transform(xaml);

        Assert.NotNull(xaml.Root);
    }

    [Fact]
    public void Should_Resolve_Types_From_Simple_Mjonir_Markup()
    {
        var xaml = XDocumentXamlParser.Parse(MjonirXaml);
        var compilation = View.CreateMjonirCompilation();
        MiniCompiler.CreateRoslyn(new RoslynTypeSystem(compilation)).Transform(xaml);

        Assert.NotNull(xaml.Root);
    }

    private static CSharpCompilation CreateBasicCompilation(string source) =>
        CSharpCompilation
            .Create("BasicLib", options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddReferences(MetadataReference.CreateFromFile(typeof(string).Assembly.Location))
            .AddReferences(MetadataReference.CreateFromFile(typeof(Uri).Assembly.Location))
            .AddReferences(MetadataReference.CreateFromFile(typeof(IServiceProvider).Assembly.Location))
            .AddReferences(MetadataReference.CreateFromFile(typeof(ITypeDescriptorContext).Assembly.Location))
            .AddReferences(MetadataReference.CreateFromFile(typeof(ISupportInitialize).Assembly.Location))
            .AddReferences(MetadataReference.CreateFromFile(typeof(TypeConverterAttribute).Assembly.Location))
            .AddSyntaxTrees(CSharpSyntaxTree.ParseText(source));
}
