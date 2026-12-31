using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.GroupTransformers;
using XamlX.Emit;
using XamlX.IL;
using XamlX.Transform;
using XamlX.TypeSystem;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{

    sealed class MjonirXamlIlWellKnownTypes
    {
        public IXamlType RuntimeHelpers { get; }
        public IXamlMethod GetPropertyInfoFromPointers { get; }
        public IXamlMethod GetTypedPropertyInfoFromPointers { get; }
        public IXamlType MjonirObject { get; }
        public IXamlType BindingPriority { get; }
        public IXamlType MjonirObjectExtensions { get; }
        public IXamlType MjonirProperty { get; }
        public IXamlType MjonirPropertyT { get; }
        public IXamlType StyledPropertyT { get; }
        public IXamlMethod MjonirObjectSetStyledPropertyValue { get; }
        public IXamlType MjonirAttachedPropertyT { get; }
        public IXamlType BindingBase { get; }
        public IXamlType BindingExpressionBase { get; }
        public IXamlType MultiBinding { get; }
        public IXamlMethod MjonirObjectBindMethod { get; }
        public IXamlMethod MjonirObjectSetValueMethod { get; }
        public IXamlType IDisposable { get; }
        public IXamlType ICommand { get; }
        public XamlTypeWellKnownTypes XamlIlTypes { get; }
        public IXamlType Transitions { get; }
        public IXamlType AssignBindingAttribute { get; }
        public IXamlType DependsOnAttribute { get; }
        public IXamlType DataTypeAttribute { get; }
        public IXamlType InheritDataTypeFromItemsAttribute { get; }
        public IXamlType InheritDataTypeFromAttribute { get; }
        public IXamlType MarkupExtensionOptionAttribute { get; }
        public IXamlType MarkupExtensionDefaultOptionAttribute { get; }
        public IXamlType ControlTemplateScopeAttribute { get; }
        public IXamlType MjonirListAttribute { get; }
        public IXamlType MjonirList { get; }
        public IXamlType OnExtensionType { get; }
        public IXamlType UnsetValueType { get; }
        public IXamlType StyledElement { get; }
        public IXamlType NameScope { get; }
        public IXamlMethod NameScopeSetNameScope { get; }
        public IXamlType INameScope { get; }
        public IXamlMethod INameScopeRegister { get; }
        public IXamlMethod INameScopeComplete { get; }
        public IXamlType IPropertyInfo { get; }
        public IXamlType IPropertyInfoT { get; }
        public IXamlType IPropertyAccessor { get; }
        public IXamlType PropertyInfoAccessorFactory { get; }
        public IXamlType CompiledBinding { get; }
        public IXamlType CompiledBindingPathBuilder { get; }
        public IXamlMethod CompiledBindingPathBuilderProperty { get; }
        public IXamlMethod CompiledBindingPathBuilderPropertyWithNull { get; }
        public IXamlMethod CompiledBindingPathBuilderMethod { get; }
        public IXamlMethod CompiledBindingPathBuilderMethodWithNull { get; }
        public IXamlType RuntimeMethodHandle { get; }
        public IXamlType RuntimeTypeHandle { get; }
        public IXamlType CompiledBindingPath { get; }
        public IXamlType CompiledBindingExtension { get; }

        public IXamlType ResolveByNameExtension { get; }

        public IXamlType DataTemplate { get; }
        public IXamlType IDataTemplate { get; }
        public IXamlType ITemplateOfControl { get; }
        public IXamlType Control { get; }
        public IXamlType ContentControl { get; }
        public IXamlType ItemsControl { get; }
        public IXamlType ReflectionBindingExtension { get; }

        public IXamlType RelativeSource { get; }
        public IXamlType UInt { get; }
        public IXamlType Int { get; }
        public IXamlType Long { get; }
        public IXamlType Uri { get; }
        public IXamlType TaskOfT { get; }
        public IXamlType IDictionaryT { get; }
        public IXamlType WeakReferenceOfT { get; }
        public IXamlType IObservableOfT { get; }
        public IXamlType FontFamily { get; }
        public IXamlConstructor FontFamilyConstructorUriName { get; }
        public IXamlType Thickness { get; }
        public IXamlConstructor ThicknessUniformConstructor { get; }
        public IXamlConstructor ThicknessPairConstructor { get; }
        public IXamlConstructor ThicknessFullConstructor { get; }
        public IXamlType ThemeVariant { get; }
        public IXamlType Point { get; }
        public IXamlConstructor PointFullConstructor { get; }
        public IXamlType Vector { get; }
        public IXamlConstructor VectorFullConstructor { get; }
        public IXamlType Size { get; }
        public IXamlConstructor SizeFullConstructor { get; }
        public IXamlType Matrix { get; }
        public IXamlConstructor MatrixFullConstructor { get; }
        public IXamlType CornerRadius { get; }
        public IXamlConstructor CornerRadiusUniformConstructor { get; }
        public IXamlConstructor CornerRadiusPairConstructor { get; }
        public IXamlConstructor CornerRadiusFullConstructor { get; }
        public IXamlType RelativeUnit { get; }
        public IXamlType RelativePoint { get; }
        public IXamlConstructor RelativePointFullConstructor { get; }
        public IXamlType GridLength { get; }
        public IXamlConstructor GridLengthConstructorValueType { get; }
        public IXamlType Color { get; }
        public IXamlType StandardCursorType { get; }
        public IXamlType Cursor { get; }
        public IXamlConstructor CursorTypeConstructor { get; }
        public IXamlType RowDefinition { get; }
        public IXamlType RowDefinitions { get; }
        public IXamlType ColumnDefinition { get; }
        public IXamlType ColumnDefinitions { get; }
        public IXamlType Classes { get; }
        public IXamlMethod ClassesBindMethod { get; }
        public IXamlProperty StyledElementClassesProperty { get; }
        public IXamlType IBrush { get; }
        public IXamlType ImmutableSolidColorBrush { get; }
        public IXamlConstructor ImmutableSolidColorBrushConstructorColor { get; }
        public IXamlType TypeUtilities { get; }
        public IXamlType TextDecorationCollection { get; }
        public IXamlType TextDecorations { get; }
        public IXamlType TextTrimming { get; }
        public IXamlType SetterBase { get; }
        public IXamlType Setter { get; }
        public IXamlType IStyle { get; }
        public IXamlType StyleInclude { get; }
        public IXamlType ResourceInclude { get; }
        public IXamlType MergeResourceInclude { get; }
        public IXamlType IResourceDictionary { get; }
        public IXamlType ResourceDictionary { get; }
        public IXamlMethod ResourceDictionaryDeferredAdd { get; }
        public IXamlMethod ResourceDictionaryNotSharedDeferredAdd { get; }
        public IXamlMethod ResourceDictionaryEnsureCapacity { get; }
        public IXamlMethod ResourceDictionaryGetCount { get; }
        public IXamlType IThemeVariantProvider { get; }
        public IXamlType UriKind { get; }
        public IXamlConstructor UriConstructor { get; }
        public IXamlType Style { get; }
        public IXamlType Container { get; }
        public IXamlType Styles { get; }
        public IXamlType StyleQueries { get; }
        public IXamlType Selectors { get; }
        public IXamlType ControlTheme { get; }
        public IXamlType WindowTransparencyLevel { get; }
        public IXamlType IReadOnlyListOfT { get; }
        public IXamlType ControlTemplate { get; }
        public IXamlType EventHandlerT {  get; }
        public IXamlMethod GetClassProperty { get; }
        public IXamlConstructor XamlSourceInfoConstructor { get; }
        public IXamlMethod XamlSourceInfoSetter { get; }
        public IXamlMethod XamlSourceInfoDictionarySetter { get; }

        sealed internal class InteractivityWellKnownTypes
        {
            public IXamlType Interactive { get; }
            public IXamlType RoutedEvent { get; }
            public IXamlType RoutedEventArgs { get; }
            public IXamlType RoutedEventHandler { get; }
            public IXamlMethod AddHandler { get; }
            public IXamlMethod AddHandlerT { get; }

            [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
            internal InteractivityWellKnownTypes(IXamlTypeSystem typeSystem, XamlTypeWellKnownTypes wellKnownTypes)
            {
                Interactive = typeSystem.GetType("Mjonir.Interactivity.Interactive");
                RoutedEvent = typeSystem.GetType("Mjonir.Interactivity.RoutedEvent");
                RoutedEventArgs = typeSystem.GetType("Mjonir.Interactivity.RoutedEventArgs");
                var eventHanlderT = typeSystem.GetType("System.EventHandler`1");
                RoutedEventHandler = eventHanlderT.MakeGenericType(RoutedEventArgs);
                AddHandler = Interactive.GetMethod(m => m.IsPublic
                    && !m.IsStatic
                    && m.Name == "AddHandler"
                    && m.Parameters.Count == 4
                    && m.Parameters[0].Equals(RoutedEvent)
                    && m.Parameters[1].Equals(wellKnownTypes.Delegate)
                    && m.Parameters[2].IsEnum
                    && m.Parameters[3].Equals(wellKnownTypes.Boolean)
                    );
                AddHandlerT = Interactive.GetMethod(m => m.IsPublic
                    && !m.IsStatic
                    && m.Name == "AddHandler"
                    && m.Parameters.Count == 4
                    && RoutedEvent.IsAssignableFrom(m.Parameters[0])
                    && m.Parameters[0].GenericArguments.Count == 1 // This is specific this case  workaround to check is generic method
                    && wellKnownTypes.Delegate.IsAssignableFrom(m.Parameters[1])
                    && m.Parameters[2].IsEnum
                    && m.Parameters[3].Equals(wellKnownTypes.Boolean)
                );

            }
        }

        public InteractivityWellKnownTypes Interactivity { get; }

        [UnconditionalSuppressMessage("Trimming", "IL2122", Justification = TrimmingMessages.TypesInCoreOrMjonirAssembly)]
        public MjonirXamlIlWellKnownTypes(IXamlTypeSystem typeSystem)
        {
            RuntimeHelpers = typeSystem.GetType("Mjonir.Markup.Xaml.XamlIl.Runtime.XamlIlRuntimeHelpers");
            GetPropertyInfoFromPointers = RuntimeHelpers.GetMethod(m =>
                m.Name == "GetPropertyInfoFromPointers" && m.IsGenericMethod);
            GetTypedPropertyInfoFromPointers = RuntimeHelpers.GetMethod(m =>
                m.Name == "GetTypedPropertyInfoFromPointers" && m.IsGenericMethod);

            XamlIlTypes = typeSystem.WellKnownTypes;
            MjonirObject = typeSystem.GetType("Mjonir.MjonirObject");
            MjonirObjectExtensions = typeSystem.GetType("Mjonir.MjonirObjectExtensions");
            MjonirProperty = typeSystem.GetType("Mjonir.MjonirProperty");
            MjonirPropertyT = typeSystem.GetType("Mjonir.MjonirProperty`1");
            StyledPropertyT = typeSystem.GetType("Mjonir.StyledProperty`1");
            MjonirAttachedPropertyT = typeSystem.GetType("Mjonir.AttachedProperty`1");
            BindingPriority = typeSystem.GetType("Mjonir.Data.BindingPriority");
            MjonirObjectSetStyledPropertyValue = MjonirObject
                .GetMethod(m => m.IsPublic && !m.IsStatic && m.Name == "SetValue"
                                 && m.Parameters.Count == 3
                                 && m.Parameters[0].Name == "StyledProperty`1"
                                 && m.Parameters[2].Equals(BindingPriority));
            BindingBase = typeSystem.GetType("Mjonir.Data.BindingBase");
            BindingExpressionBase = typeSystem.GetType("Mjonir.Data.BindingExpressionBase");
            MultiBinding = typeSystem.GetType("Mjonir.Data.MultiBinding");
            IDisposable = typeSystem.GetType("System.IDisposable");
            ICommand = typeSystem.GetType("System.Windows.Input.ICommand");
            Transitions = typeSystem.GetType("Mjonir.Animation.Transitions");
            AssignBindingAttribute = typeSystem.GetType("Mjonir.Data.AssignBindingAttribute");
            DependsOnAttribute = typeSystem.GetType("Mjonir.Metadata.DependsOnAttribute");
            DataTypeAttribute = typeSystem.GetType("Mjonir.Metadata.DataTypeAttribute");
            InheritDataTypeFromItemsAttribute = typeSystem.GetType("Mjonir.Metadata.InheritDataTypeFromItemsAttribute");
            InheritDataTypeFromAttribute = typeSystem.GetType("Mjonir.Metadata.InheritDataTypeFromAttribute");
            MarkupExtensionOptionAttribute = typeSystem.GetType("Mjonir.Metadata.MarkupExtensionOptionAttribute");
            MarkupExtensionDefaultOptionAttribute = typeSystem.GetType("Mjonir.Metadata.MarkupExtensionDefaultOptionAttribute");
            ControlTemplateScopeAttribute = typeSystem.GetType("Mjonir.Metadata.ControlTemplateScopeAttribute");
            MjonirListAttribute = typeSystem.GetType("Mjonir.Metadata.MjonirListAttribute");
            MjonirList = typeSystem.GetType("Mjonir.Collections.MjonirList`1");
            OnExtensionType = typeSystem.GetType("Mjonir.Markup.Xaml.MarkupExtensions.On");
            MjonirObjectBindMethod = MjonirObject.GetMethod("Bind", BindingExpressionBase, false, MjonirProperty, BindingBase);
            UnsetValueType = typeSystem.GetType("Mjonir.UnsetValueType");
            StyledElement = typeSystem.GetType("Mjonir.StyledElement");
            INameScope = typeSystem.GetType("Mjonir.Controls.INameScope");
            INameScopeRegister = INameScope.GetMethod(
                new FindMethodMethodSignature("Register", XamlIlTypes.Void,
                     XamlIlTypes.String, XamlIlTypes.Object)
                {
                    IsStatic = false,
                    DeclaringOnly = true,
                    IsExactMatch = true
                });
            INameScopeComplete = INameScope.GetMethod(
                new FindMethodMethodSignature("Complete", XamlIlTypes.Void)
                {
                    IsStatic = false,
                    DeclaringOnly = true,
                    IsExactMatch = true
                });
            NameScope = typeSystem.GetType("Mjonir.Controls.NameScope");
            NameScopeSetNameScope = NameScope.GetMethod(new FindMethodMethodSignature("SetNameScope",
                XamlIlTypes.Void, StyledElement, INameScope)
            { IsStatic = true });
            MjonirObjectSetValueMethod = MjonirObject.GetMethod("SetValue", IDisposable,
                false, MjonirProperty, XamlIlTypes.Object, BindingPriority);
            IPropertyInfo = typeSystem.GetType("Mjonir.Data.Core.IPropertyInfo");
            IPropertyInfoT = typeSystem.GetType("Mjonir.Data.Core.IPropertyInfo`2");
            IPropertyAccessor = typeSystem.GetType("Mjonir.Data.Core.Plugins.IPropertyAccessor");
            PropertyInfoAccessorFactory = typeSystem.GetType("Mjonir.Markup.Xaml.MarkupExtensions.CompiledBindings.PropertyInfoAccessorFactory");
            CompiledBinding = typeSystem.GetType("Mjonir.Data.CompiledBinding");
            CompiledBindingPathBuilder = typeSystem.GetType("Mjonir.Data.CompiledBindingPathBuilder");
            CompiledBindingPath = typeSystem.GetType("Mjonir.Data.CompiledBindingPath");
            CompiledBindingExtension = typeSystem.GetType("Mjonir.Markup.Xaml.MarkupExtensions.CompiledBindingExtension");
            ResolveByNameExtension = typeSystem.GetType("Mjonir.Markup.Xaml.MarkupExtensions.ResolveByNameExtension");
            DataTemplate = typeSystem.GetType("Mjonir.Markup.Xaml.Templates.DataTemplate");
            IDataTemplate = typeSystem.GetType("Mjonir.Controls.Templates.IDataTemplate");
            Control = typeSystem.GetType("Mjonir.Controls.Control");
            ContentControl = typeSystem.GetType("Mjonir.Controls.ContentControl");
            ITemplateOfControl = typeSystem.GetType("Mjonir.Controls.ITemplate`1").MakeGenericType(Control);
            ItemsControl = typeSystem.GetType("Mjonir.Controls.ItemsControl");
            ReflectionBindingExtension = typeSystem.GetType("Mjonir.Markup.Xaml.MarkupExtensions.ReflectionBindingExtension");
            RelativeSource = typeSystem.GetType("Mjonir.Data.RelativeSource");
            UInt = typeSystem.GetType("System.UInt32");
            Int = typeSystem.GetType("System.Int32");
            Long = typeSystem.GetType("System.Int64");
            Uri = typeSystem.GetType("System.Uri");
            TaskOfT = typeSystem.GetType("System.Threading.Tasks.Task`1");
            IDictionaryT = typeSystem.GetType("System.Collections.Generic.IDictionary`2");
            WeakReferenceOfT = typeSystem.GetType("System.WeakReference`1");
            RuntimeMethodHandle = typeSystem.GetType("System.RuntimeMethodHandle");
            RuntimeTypeHandle = typeSystem.GetType("System.RuntimeTypeHandle");
            var accessorFactoryType = XamlIlTypes.GetFuncOfT(3).MakeGenericType(
                WeakReferenceOfT.MakeGenericType(XamlIlTypes.Object), IPropertyInfo, IPropertyAccessor);
            CompiledBindingPathBuilderProperty = CompiledBindingPathBuilder.GetMethod(
                new FindMethodMethodSignature("Property", CompiledBindingPathBuilder,
                    IPropertyInfo, accessorFactoryType));
            CompiledBindingPathBuilderPropertyWithNull = CompiledBindingPathBuilder.GetMethod(
                new FindMethodMethodSignature("Property", CompiledBindingPathBuilder,
                    IPropertyInfo, accessorFactoryType, XamlIlTypes.Boolean));
            CompiledBindingPathBuilderMethod = CompiledBindingPathBuilder.GetMethod(
                new FindMethodMethodSignature("Method", CompiledBindingPathBuilder,
                    RuntimeMethodHandle, RuntimeTypeHandle));
            CompiledBindingPathBuilderMethodWithNull = CompiledBindingPathBuilder.GetMethod(
                new FindMethodMethodSignature("Method", CompiledBindingPathBuilder,
                    RuntimeMethodHandle, RuntimeTypeHandle, XamlIlTypes.Boolean));
            IObservableOfT = typeSystem.GetType("System.IObservable`1");
            FontFamily = typeSystem.GetType("Mjonir.Media.FontFamily");
            FontFamilyConstructorUriName = FontFamily.GetConstructor(new List<IXamlType> { Uri, XamlIlTypes.String });
            ThemeVariant = typeSystem.GetType("Mjonir.Styling.ThemeVariant");
            WindowTransparencyLevel = typeSystem.GetType("Mjonir.Controls.WindowTransparencyLevel");

            (IXamlType, IXamlConstructor) GetNumericTypeInfo([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] string name, IXamlType componentType, int componentCount)
            {
                var type = typeSystem.GetType(name);
                var ctor = type.GetConstructor(Enumerable.Range(0, componentCount).Select(_ => componentType).ToList());

                return (type, ctor);
            }

            (Thickness, ThicknessFullConstructor) = GetNumericTypeInfo("Mjonir.Thickness", XamlIlTypes.Double, 4);
            ThicknessUniformConstructor = Thickness.GetConstructor([XamlIlTypes.Double]);
            ThicknessPairConstructor = Thickness.GetConstructor([XamlIlTypes.Double, XamlIlTypes.Double]);
            (Point, PointFullConstructor) = GetNumericTypeInfo("Mjonir.Point", XamlIlTypes.Double, 2);
            (Vector, VectorFullConstructor) = GetNumericTypeInfo("Mjonir.Vector", XamlIlTypes.Double, 2);
            (Size, SizeFullConstructor) = GetNumericTypeInfo("Mjonir.Size", XamlIlTypes.Double, 2);
            (Matrix, MatrixFullConstructor) = GetNumericTypeInfo("Mjonir.Matrix", XamlIlTypes.Double, 6);
            (CornerRadius, CornerRadiusFullConstructor) = GetNumericTypeInfo("Mjonir.CornerRadius", XamlIlTypes.Double, 4);
            CornerRadiusUniformConstructor = CornerRadius.GetConstructor([XamlIlTypes.Double]);
            CornerRadiusPairConstructor = CornerRadius.GetConstructor([XamlIlTypes.Double, XamlIlTypes.Double]);

            RelativeUnit = typeSystem.GetType("Mjonir.RelativeUnit");
            RelativePoint = typeSystem.GetType("Mjonir.RelativePoint");
            RelativePointFullConstructor = RelativePoint.GetConstructor(new List<IXamlType> { XamlIlTypes.Double, XamlIlTypes.Double, RelativeUnit });

            GridLength = typeSystem.GetType("Mjonir.Controls.GridLength");
            GridLengthConstructorValueType = GridLength.GetConstructor(new List<IXamlType> { XamlIlTypes.Double, typeSystem.GetType("Mjonir.Controls.GridUnitType") });
            Color = typeSystem.GetType("Mjonir.Media.Color");
            StandardCursorType = typeSystem.GetType("Mjonir.Input.StandardCursorType");
            Cursor = typeSystem.GetType("Mjonir.Input.Cursor");
            CursorTypeConstructor = Cursor.GetConstructor(new List<IXamlType> { StandardCursorType });
            ColumnDefinition = typeSystem.GetType("Mjonir.Controls.ColumnDefinition");
            ColumnDefinitions = typeSystem.GetType("Mjonir.Controls.ColumnDefinitions");
            RowDefinition = typeSystem.GetType("Mjonir.Controls.RowDefinition");
            RowDefinitions = typeSystem.GetType("Mjonir.Controls.RowDefinitions");
            Classes = typeSystem.GetType("Mjonir.Controls.Classes");
            StyledElementClassesProperty =
                StyledElement.Properties.First(x => x.Name == "Classes" && x.PropertyType.Equals(Classes));
            ClassesBindMethod = typeSystem.GetType("Mjonir.StyledElementExtensions")
                .GetMethod("BindClass", IDisposable, false, StyledElement,
                typeSystem.WellKnownTypes.String,
                BindingBase, typeSystem.WellKnownTypes.Object);

            IBrush = typeSystem.GetType("Mjonir.Media.IBrush");
            ImmutableSolidColorBrush = typeSystem.GetType("Mjonir.Media.Immutable.ImmutableSolidColorBrush");
            ImmutableSolidColorBrushConstructorColor = ImmutableSolidColorBrush.GetConstructor(new List<IXamlType> { UInt });
            TypeUtilities = typeSystem.GetType("Mjonir.Utilities.TypeUtilities");
            TextDecorationCollection = typeSystem.GetType("Mjonir.Media.TextDecorationCollection");
            TextDecorations = typeSystem.GetType("Mjonir.Media.TextDecorations");
            TextTrimming = typeSystem.GetType("Mjonir.Media.TextTrimming");
            SetterBase = typeSystem.GetType("Mjonir.Styling.SetterBase");
            Setter = typeSystem.GetType("Mjonir.Styling.Setter");
            IStyle = typeSystem.GetType("Mjonir.Styling.IStyle");
            StyleInclude = typeSystem.GetType("Mjonir.Markup.Xaml.Styling.StyleInclude");
            ResourceInclude = typeSystem.GetType("Mjonir.Markup.Xaml.Styling.ResourceInclude");
            MergeResourceInclude = typeSystem.GetType("Mjonir.Markup.Xaml.Styling.MergeResourceInclude");
            IResourceDictionary = typeSystem.GetType("Mjonir.Controls.IResourceDictionary");
            ResourceDictionary = typeSystem.GetType("Mjonir.Controls.ResourceDictionary");
            ResourceDictionaryDeferredAdd = ResourceDictionary.GetMethod("AddDeferred", XamlIlTypes.Void, true, XamlIlTypes.Object,
                typeSystem.GetType("Mjonir.Controls.IDeferredContent"));
            ResourceDictionaryNotSharedDeferredAdd = ResourceDictionary.GetMethod("AddNotSharedDeferred", XamlIlTypes.Void, true, XamlIlTypes.Object,
                typeSystem.GetType("Mjonir.Controls.IDeferredContent"));

            ResourceDictionaryEnsureCapacity = ResourceDictionary.GetMethod("EnsureCapacity", XamlIlTypes.Void, true, XamlIlTypes.Int32);
            ResourceDictionaryGetCount = ResourceDictionary.GetMethod("get_Count", XamlIlTypes.Int32, true);
            IThemeVariantProvider = typeSystem.GetType("Mjonir.Controls.IThemeVariantProvider");
            UriKind = typeSystem.GetType("System.UriKind");
            UriConstructor = Uri.GetConstructor(new List<IXamlType>() { typeSystem.WellKnownTypes.String, UriKind });
            Style = typeSystem.GetType("Mjonir.Styling.Style");
            Container = typeSystem.GetType("Mjonir.Styling.ContainerQuery");
            Styles = typeSystem.GetType("Mjonir.Styling.Styles");
            StyleQueries = typeSystem.GetType("Mjonir.Styling.StyleQueries");
            Selectors = typeSystem.GetType("Mjonir.Styling.Selectors");
            ControlTheme = typeSystem.GetType("Mjonir.Styling.ControlTheme");
            ControlTemplate = typeSystem.GetType("Mjonir.Markup.Xaml.Templates.ControlTemplate");
            IReadOnlyListOfT = typeSystem.GetType("System.Collections.Generic.IReadOnlyList`1");
            EventHandlerT = typeSystem.GetType("System.EventHandler`1");
            Interactivity = new InteractivityWellKnownTypes(typeSystem, typeSystem.WellKnownTypes);

            GetClassProperty = typeSystem.GetType("Mjonir.StyledElementExtensions")
                .GetMethod(name: "GetClassProperty",
                returnType: MjonirProperty,
                allowDowncast:false,
                typeSystem.WellKnownTypes.String
                );

            var xamlSourceInfo = typeSystem.GetType("Mjonir.Markup.Xaml.Diagnostics.XamlSourceInfo");
            XamlSourceInfoConstructor = xamlSourceInfo.GetConstructor([
                XamlIlTypes.Int32, XamlIlTypes.Int32, XamlIlTypes.String
            ]);
            XamlSourceInfoSetter =
                xamlSourceInfo.GetMethod("SetXamlSourceInfo", XamlIlTypes.Void, false, XamlIlTypes.Object, xamlSourceInfo);
            XamlSourceInfoDictionarySetter =
                xamlSourceInfo.GetMethod("SetXamlSourceInfo", XamlIlTypes.Void, false, IResourceDictionary, XamlIlTypes.Object, xamlSourceInfo);
        }
    }

    static class MjonirXamlIlWellKnownTypesExtensions
    {
        public static MjonirXamlIlWellKnownTypes GetMjonirTypes(this TransformerConfiguration cfg)
            => cfg.GetExtra<MjonirXamlIlWellKnownTypes>();

        public static MjonirXamlIlWellKnownTypes GetMjonirTypes(this AstTransformationContext ctx)
            => ctx.Configuration.GetMjonirTypes();

        public static MjonirXamlIlWellKnownTypes GetMjonirTypes(this XamlEmitContext<IXamlILEmitter, XamlILNodeEmitResult> ctx)
            => ctx.Configuration.GetMjonirTypes();

        public static MjonirXamlIlWellKnownTypes GetMjonirTypes(this AstGroupTransformationContext ctx)
            => ctx.Configuration.GetMjonirTypes();
    }
}
