using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers;
using XamlX.Ast;
using XamlX.Emit;
using XamlX.IL;
using XamlX.Transform;
using XamlX.TypeSystem;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions
{
    /*
        This file is used in the build task.
        ONLY use types from netstandard and XamlIl. NO dependencies on Mjonir are allowed. Only strings.
        No, nameof isn't welcome here either
     */
    
    class MjonirXamlIlLanguage
    {
        [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
        public static (XamlLanguageTypeMappings language, XamlLanguageEmitMappings<IXamlILEmitter, XamlILNodeEmitResult> emit) Configure(IXamlTypeSystem typeSystem)
        {
            var runtimeHelpers = typeSystem.GetType("Mjonir.Markup.Xaml.XamlIl.Runtime.XamlIlRuntimeHelpers");
            var rv = new XamlLanguageTypeMappings(typeSystem)
            {
                SupportInitialize = typeSystem.GetType("System.ComponentModel.ISupportInitialize"),
                XmlnsAttributes =
                {
                    typeSystem.GetType("Mjonir.Metadata.XmlnsDefinitionAttribute"),
                },
                ContentAttributes =
                {
                    typeSystem.GetType("Mjonir.Metadata.ContentAttribute")
                },
                WhitespaceSignificantCollectionAttributes =
                {
                    typeSystem.GetType("Mjonir.Metadata.WhitespaceSignificantCollectionAttribute")
                },
                TrimSurroundingWhitespaceAttributes =
                {
                    typeSystem.GetType("Mjonir.Metadata.TrimSurroundingWhitespaceAttribute")
                },
                ProvideValueTarget = typeSystem.GetType("Mjonir.Markup.Xaml.IProvideValueTarget"),
                RootObjectProvider = typeSystem.GetType("Mjonir.Markup.Xaml.IRootObjectProvider"),
                RootObjectProviderIntermediateRootPropertyName = "IntermediateRootObject",
                UriContextProvider = typeSystem.GetType("Mjonir.Markup.Xaml.IUriContext"),
                ParentStackProvider =
                    typeSystem.GetType("Mjonir.Markup.Xaml.XamlIl.Runtime.IMjonirXamlIlParentStackProvider"),

                XmlNamespaceInfoProvider =
                    typeSystem.GetType("Mjonir.Markup.Xaml.XamlIl.Runtime.IMjonirXamlIlXmlNamespaceInfoProvider"),
                DeferredContentPropertyAttributes = { typeSystem.GetType("Mjonir.Metadata.TemplateContentAttribute") },
                DeferredContentExecutorCustomizationDefaultTypeParameter = typeSystem.GetType("Mjonir.Controls.Control"),
                DeferredContentExecutorCustomizationTypeParameterDeferredContentAttributePropertyNames = new List<string>
                {
                    "TemplateResultType"
                },
                DeferredContentExecutorCustomization =
                    runtimeHelpers.FindMethod(m => m.Name == "DeferredTransformationFactoryV3"),
                UsableDuringInitializationAttributes =
                {
                    typeSystem.GetType("Mjonir.Metadata.UsableDuringInitializationAttribute"),
                },
                InnerServiceProviderFactoryMethod =
                    runtimeHelpers.FindMethod(m => m.Name == "CreateInnerServiceProviderV1"),
                IAddChild = typeSystem.GetType("Mjonir.Metadata.IAddChild"),
                IAddChildOfT = typeSystem.GetType("Mjonir.Metadata.IAddChild`1")
            };
            rv.CustomAttributeResolver = new AttributeResolver(typeSystem, rv);

            var nameScopeType = typeSystem.GetType("Mjonir.Controls.INameScope");
            var eagerParentStackProviderInterfaceType = typeSystem.GetType("Mjonir.Markup.Xaml.XamlIl.Runtime.IMjonirXamlIlEagerParentStackProvider");

            var emit = new XamlLanguageEmitMappings<IXamlILEmitter, XamlILNodeEmitResult>
            {
                ProvideValueTargetPropertyEmitter = XamlIlMjonirPropertyHelper.EmitProvideValueTarget,
                ContextTypeBuilderCallback = definition =>
                {
                    EmitNameScopeField(rv, typeSystem, definition, nameScopeType);
                    EmitEagerParentStackProvider(rv, typeSystem, definition, runtimeHelpers, eagerParentStackProviderInterfaceType);
                }
            };
            return (rv, emit);
        }

        public const string ContextNameScopeFieldName = "MjonirNameScope";

        [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
        private static void EmitNameScopeField(
            XamlLanguageTypeMappings mappings,
            IXamlTypeSystem typeSystem,
            IXamlILContextDefinition<IXamlILEmitter> definition,
            IXamlType nameScopeType)
        {
            var field = definition.TypeBuilder.DefineField(nameScopeType,
                ContextNameScopeFieldName, XamlVisibility.Public, false);
            definition.ConstructorBuilder.Generator
                .Ldarg_0()
                .Ldarg(1)
                .Ldtype(nameScopeType)
                .EmitCall(mappings.ServiceProvider.GetMethod(new FindMethodMethodSignature("GetService",
                    typeSystem.WellKnownTypes.Object, typeSystem.WellKnownTypes.Type)))
                .Stfld(field);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
        private static void EmitEagerParentStackProvider(
            XamlLanguageTypeMappings mappings,
            IXamlTypeSystem typeSystem,
            IXamlILContextDefinition<IXamlILEmitter> definition,
            IXamlType runtimeHelpers,
            IXamlType interfaceType)
        {
            definition.TypeBuilder.AddInterfaceImplementation(interfaceType);

            // IReadOnlyList<object> DirectParentsStack => (IReadOnlyList<object>)ParentsStack;
            var directParentsGetter = ImplementInterfacePropertyGetter("DirectParentsStack");
            directParentsGetter.Generator
                .LdThisFld(definition.ParentListField!)
                .Castclass(directParentsGetter.ReturnType)
                .Ret();

            var serviceProviderGetServiceMethod = mappings.ServiceProvider.GetMethod(new FindMethodMethodSignature(
                "GetService",
                typeSystem.WellKnownTypes.Object,
                typeSystem.WellKnownTypes.Type));

            var asEagerParentStackProviderMethod = runtimeHelpers.GetMethod(new FindMethodMethodSignature(
                "AsEagerParentStackProvider",
                interfaceType,
                mappings.ParentStackProvider!)
            {
                IsStatic = true
            });

            // IMjonirXamlIlEagerParentStackProvider? ParentProvider
            // => XamlIlRuntimeHelpers.AsEagerParentStackProvider(_serviceProvider.GetService(typeof(IMjonirXamlIlParentStackProvider)));
            var parentProviderGetter = ImplementInterfacePropertyGetter("ParentProvider");
            parentProviderGetter.Generator
                .LdThisFld(definition.ParentServiceProviderField)
                .Ldtype(mappings.ParentStackProvider!)
                .EmitCall(serviceProviderGetServiceMethod)
                .EmitCall(asEagerParentStackProviderMethod)
                .Ret();

            IXamlMethodBuilder<IXamlILEmitter> ImplementInterfacePropertyGetter(string propertyName)
            {
                var interfaceGetter = interfaceType.GetMethod(m => m.Name == "get_" + propertyName);

                var getter = definition.TypeBuilder.DefineMethod(
                    interfaceGetter.ReturnType,
                    Array.Empty<IXamlType>(),
                    "get_" + propertyName,
                    XamlVisibility.Private,
                    false,
                    true,
                    interfaceGetter);

                definition.TypeBuilder.DefineProperty(interfaceGetter.ReturnType, propertyName, null, getter);

                return getter;
            }
        }

        class AttributeResolver : IXamlCustomAttributeResolver
        {
            private readonly IXamlType _typeConverterAttribute;

            private readonly List<KeyValuePair<IXamlType, IXamlType>> _converters =
                new List<KeyValuePair<IXamlType, IXamlType>>();

            private readonly IXamlType _avaloniaList;
            private readonly IXamlType _avaloniaListConverter;


            [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
            public AttributeResolver(IXamlTypeSystem typeSystem, XamlLanguageTypeMappings mappings)
            {
                _typeConverterAttribute = mappings.TypeConverterAttributes.First();

                void AddType(IXamlType type, IXamlType conv) 
                    => _converters.Add(new KeyValuePair<IXamlType, IXamlType>(type, conv));
                
                AddType(typeSystem.GetType("Mjonir.Media.IImage"), typeSystem.GetType("Mjonir.Markup.Xaml.Converters.BitmapTypeConverter"));
                AddType(typeSystem.GetType("Mjonir.Media.Imaging.Bitmap"), typeSystem.GetType("Mjonir.Markup.Xaml.Converters.BitmapTypeConverter"));
                AddType(typeSystem.GetType("Mjonir.Media.IImageBrushSource"), typeSystem.GetType("Mjonir.Markup.Xaml.Converters.BitmapTypeConverter"));
                AddType(typeSystem.WellKnownTypes.IListOfT.MakeGenericType(typeSystem.GetType("Mjonir.Point")),
                    typeSystem.GetType("Mjonir.Markup.Xaml.Converters.PointsListTypeConverter"));
                AddType(typeSystem.GetType("Mjonir.Controls.WindowIcon"), typeSystem.GetType("Mjonir.Markup.Xaml.Converters.IconTypeConverter"));
                AddType(typeSystem.GetType("System.Globalization.CultureInfo"), typeSystem.GetType( "System.ComponentModel.CultureInfoConverter"));
                AddType(typeSystem.WellKnownTypes.Uri, typeSystem.GetType( "Mjonir.Markup.Xaml.Converters.MjonirUriTypeConverter"));
                AddType(typeSystem.GetType("System.TimeSpan"), typeSystem.GetType( "Mjonir.Markup.Xaml.Converters.TimeSpanTypeConverter"));
                AddType(typeSystem.GetType("Mjonir.Media.FontFamily"), typeSystem.GetType("Mjonir.Markup.Xaml.Converters.FontFamilyTypeConverter"));
                _avaloniaList = typeSystem.GetType("Mjonir.Collections.MjonirList`1");
                _avaloniaListConverter = typeSystem.GetType("Mjonir.Collections.MjonirListConverter`1");
            }

            IXamlType? LookupConverter(IXamlType type)
            {
                foreach(var p in _converters)
                    if (p.Key.Equals(type))
                        return p.Value;
                if (type.GenericTypeDefinition?.Equals(_avaloniaList) == true)
                    return _avaloniaListConverter.MakeGenericType(type.GenericArguments[0]);
                return null;
            }

            class ConstructedAttribute : IXamlCustomAttribute
            {
                public bool Equals(IXamlCustomAttribute? other) => false;
                
                public IXamlType Type { get; }
                public List<object?> Parameters { get; }
                public Dictionary<string, object?> Properties { get; }

                public ConstructedAttribute(IXamlType type, List<object?>? parameters, Dictionary<string, object?>? properties)
                {
                    Type = type;
                    Parameters = parameters ?? new List<object?>();
                    Properties = properties ?? new Dictionary<string, object?>();
                }
            }
            
            public IXamlCustomAttribute? GetCustomAttribute(IXamlType type, IXamlType attributeType)
            {
                if (attributeType.Equals(_typeConverterAttribute))
                {
                    var conv = LookupConverter(type);
                    if (conv != null)
                        return new ConstructedAttribute(_typeConverterAttribute, [conv], null);
                }

                return null;
            }

            public IXamlCustomAttribute? GetCustomAttribute(IXamlProperty property, IXamlType attributeType)
            {
                return null;
            }
        }

        public static bool CustomValueConverter(
            AstTransformationContext context,
            IXamlAstValueNode node,
            IReadOnlyList<IXamlCustomAttribute>? customAttributes,
            IXamlType type,
            [NotNullWhen(true)] out IXamlAstValueNode? result)
        {
            if (node is MjonirXamlIlOptionMarkupExtensionTransformer.OptionsMarkupExtensionNode optionsNode)
            {
                if (optionsNode.ConvertToReturnType(context, type, out var newOptionsNode))
                {
                    result = newOptionsNode;
                    return true;
                }
            }

            if (!(node is XamlAstTextNode textNode))
            {
                result = null;
                return false;
            }

            var text = textNode.Text;
            var types = context.GetMjonirTypes();

            if (MjonirXamlIlLanguageParseIntrinsics.TryConvert(context, node, text, type, types, out result))
            {
                return true;
            }

            if (type.Is("Mjonir", "MjonirProperty"))
            {
                var attrType = context.GetMjonirTypes().InheritDataTypeFromAttribute;
                var scopeKind = customAttributes?
                        .FirstOrDefault(a => a.Type.Equals(attrType))?.Parameters
                        .FirstOrDefault() switch
                    {
                        1 => MjonirXamlIlTargetTypeMetadataNode.ScopeTypes.Style,
                        2 => MjonirXamlIlTargetTypeMetadataNode.ScopeTypes.ControlTemplate,
                        _ => (MjonirXamlIlTargetTypeMetadataNode.ScopeTypes?)null
                    };

                var scope = context.ParentNodes().OfType<MjonirXamlIlTargetTypeMetadataNode>()
                    .FirstOrDefault(s => scopeKind.HasValue ? s.ScopeType == scopeKind : true);
                if (scope == null)
                {
#if NET6_0_OR_GREATER
                    var isScopeDefined = Enum.IsDefined<MjonirXamlIlTargetTypeMetadataNode.ScopeTypes>(scopeKind ?? default);
#else
                    var isScopeDefined = Enum.IsDefined(typeof(MjonirXamlIlTargetTypeMetadataNode.ScopeTypes), scopeKind ?? default);
#endif
                    var scopeKindStr = isScopeDefined ? scopeKind!.Value.ToString() : "parent"; 
                    throw new XamlX.XamlLoadException($"Unable to find the {scopeKindStr} scope for MjonirProperty lookup", node);
                }

                result = XamlIlMjonirPropertyHelper.CreateNode(context, text, scope.TargetType, node );
                return true;
            }

            result = null;
            return false;
        }
    }
}
