using System;
using XamlX.TypeSystem;

namespace Mjonir.Generators.Common;

internal static class ResolverExtensions
{
    public static bool IsMjonirStyledElement(this IXamlType clrType) =>
        Inherits(clrType, "Mjonir.StyledElement");
    public static bool IsMjonirWindow(this IXamlType clrType) =>
        Inherits(clrType, "Mjonir.Controls.Window");

    private static bool Inherits(IXamlType clrType, string metadataName)
    {
        if (string.Equals(clrType.FullName, metadataName, StringComparison.Ordinal))
            return true;
        return clrType.BaseType is { } baseType && Inherits(baseType, metadataName);
    }
}
