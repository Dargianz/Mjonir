using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Mjonir.Data;
using Mjonir.Reactive;

namespace Mjonir
{
    internal static class ClassBindingManager
    {
        private const string ClassPropertyPrefix = "__MjonirReserved::Classes::";
        private static readonly Dictionary<string, MjonirProperty> s_RegisteredProperties =
            new Dictionary<string, MjonirProperty>();

        public static IDisposable Bind(StyledElement target, string className, BindingBase source, object anchor)
        {
            var prop = GetClassProperty(className);
            return target.Bind(prop, source);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("MjonirProperty", "AVP1001:The same MjonirProperty should not be registered twice",
            Justification = "Classes.attr binding feature is implemented using intermediate avalonia properties for each class")]
        private static MjonirProperty RegisterClassProxyProperty(string className)
        {
            var prop = MjonirProperty.Register<StyledElement, bool>(ClassPropertyPrefix + className);
            prop.Changed.Subscribe(args =>
            {
                var classes = ((StyledElement)args.Sender).Classes;
                classes.Set(className, args.NewValue.GetValueOrDefault());
            });

            return prop;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static MjonirProperty GetClassProperty(string className)
        {
            var prefixedClassName = ClassPropertyPrefix + className;
            return s_RegisteredProperties.TryGetValue(prefixedClassName, out var property)
                ? property
                : s_RegisteredProperties[prefixedClassName] = RegisterClassProxyProperty(className);
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static bool IsClassesBindingProperty(MjonirProperty property, [NotNullWhen(true)] out string? classPropertyName)
        {
            
            classPropertyName = default;
            if(property.Name?.StartsWith(ClassPropertyPrefix, StringComparison.OrdinalIgnoreCase) == true)
            {
                classPropertyName = property.Name.Substring(ClassPropertyPrefix.Length + 1);
                return true;
            }
            return false;
        }
    }
}
