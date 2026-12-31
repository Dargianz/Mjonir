using System.Collections.Generic;
using System.Linq;
using Mjonir.Generators.Common;
using Mjonir.Generators.Common.Domain;
using Mjonir.Generators.Compiler;
using Microsoft.CodeAnalysis;

namespace Mjonir.Generators.Tests;

internal static class CompilationUtils
{
    internal static IEnumerable<ResolvedName> ResolveNames(this IEnumerable<ResolvedXmlName> names, Compilation compilation, XamlXNameResolver nameResolver)
    {
        var compiler = MiniCompiler.CreateRoslyn(new RoslynTypeSystem(compilation), MiniCompiler.MjonirXmlnsDefinitionAttribute);
        return names
            .Select(xmlName =>
            {
                var clrType = compiler.ResolveXamlType(xmlName.XmlType);
                return (clrType, nameResolver.ResolveName(clrType, xmlName.Name, xmlName.FieldModifier));
            })
            .Where(t => t.clrType.IsMjonirStyledElement())
            .Select(t => t.Item2);
    }
}
