using System;
using System.Diagnostics.CodeAnalysis;
using Mjonir.Data;

namespace Mjonir
{
    public static class StyledElementExtensions
    {
        public static IDisposable BindClass(this StyledElement target, string className, BindingBase source, object anchor) =>
            ClassBindingManager.Bind(target, className, source, anchor);

        public static MjonirProperty GetClassProperty(string className) =>
            ClassBindingManager.GetClassProperty(className);

        internal static bool IsClassesBindingProperty(this MjonirProperty property, [NotNullWhen(true)] out string? classPropertyName) =>
            ClassBindingManager.IsClassesBindingProperty(property, out classPropertyName);
    }
}
