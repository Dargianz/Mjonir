using System;
using System.Collections.Generic;
using System.Linq;
using Mjonir.Markup.Xaml.Parsers;
using Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers;
using Mjonir.Utilities;
using XamlX.Ast;
using XamlX.Emit;
using XamlX.IL;
using XamlX.Transform;
using XamlX.Transform.Transformers;
using XamlX.TypeSystem;
using IXamlIlAstEmitableNode = XamlX.Emit.IXamlAstEmitableNode<XamlX.IL.IXamlILEmitter, XamlX.IL.XamlILNodeEmitResult>;
using XamlIlEmitContext = XamlX.Emit.XamlEmitContext<XamlX.IL.IXamlILEmitter, XamlX.IL.XamlILNodeEmitResult>;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions
{
    class XamlIlMjonirPropertyHelper
    {
        public static bool EmitProvideValueTarget(XamlIlEmitContext context, IXamlILEmitter emitter,
            XamlAstClrProperty property)
        {
            if (Emit(context, emitter, property))
                return true;
            var foundClr = property.DeclaringType.Properties.FirstOrDefault(p => p.Name == property.Name);
            if (foundClr == null)
                return false;
            context
                .Configuration.GetExtra<XamlIlClrPropertyInfoEmitter>()
                .Emit(context, emitter, foundClr);
            return true;
        }
        
        public static bool Emit(XamlIlEmitContext context, IXamlILEmitter emitter, XamlAstClrProperty property)
        {
            if (property is IXamlIlMjonirProperty ap)
            {
                emitter.Ldsfld(ap.MjonirProperty);
                return true;
            }
            var type = property.DeclaringType;
            var name = property.Name + "Property";
            var found = type.Fields.FirstOrDefault(f => f.IsStatic && f.Name == name);
            if (found == null)
                return false;

            emitter.Ldsfld(found);
            return true;
        }
        
        public static bool Emit(XamlIlEmitContext context, IXamlILEmitter emitter, IXamlProperty property)
        {
            var name = property.Name + "Property";
            var found = property.DeclaringType.Fields.FirstOrDefault(f => f.IsStatic && f.Name == name);
            if (found == null)
                return false;

            emitter.Ldsfld(found);
            return true;
        }

        public static IXamlIlMjonirPropertyNode CreateNode(AstTransformationContext context,
            string propertyName, IXamlAstTypeReference selectorTypeReference, IXamlLineInfo lineInfo)
        {
            XamlAstNamePropertyReference forgedReference;

            var parsedPropertyName = PropertyParser.Parse(propertyName);
            if(parsedPropertyName.owner == null)
                forgedReference = new XamlAstNamePropertyReference(lineInfo, selectorTypeReference,
                    propertyName, selectorTypeReference);
            else if (string.IsNullOrWhiteSpace(parsedPropertyName.ns)
                && string.Equals(parsedPropertyName.owner, "Classes", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(parsedPropertyName.name)
                )
            {
                return new XamlIlMjonirClassProperty(context.GetMjonirTypes(), parsedPropertyName.name, lineInfo);
            }
            else
            {
                var xmlOwner = parsedPropertyName.ns;
                if (xmlOwner != null)
                    xmlOwner += ":";
                xmlOwner += parsedPropertyName.owner;
                
                var tref = TypeReferenceResolver.ResolveType(context, xmlOwner, false, lineInfo, true);

                var propertyFieldName = parsedPropertyName.name + "Property";
                var found = tref.Type.GetAllFields()
                    .FirstOrDefault(f => f.IsStatic && f.IsPublic && f.Name == propertyFieldName);
                if (found == null)
                    throw new XamlX.XamlTransformException(
                        $"Unable to find {propertyFieldName} field on type {tref.Type.GetFullName()}", lineInfo);
                return new XamlIlMjonirPropertyFieldNode(context.GetMjonirTypes(), lineInfo, found);
            }

            var clrProperty = (XamlAstClrProperty)new PropertyReferenceResolver().Transform(context, forgedReference);
            var avaloniaPropertyBaseType = context.GetMjonirTypes().MjonirProperty;

            // PropertyReferenceResolver.Transform failed resolving property, return empty stub from here:
            if (clrProperty.DeclaringType == XamlPseudoType.Unknown)
            {
                return new XamlIlMjonirPropertyNode(lineInfo, avaloniaPropertyBaseType, clrProperty, XamlPseudoType.Unknown);
            }

            return new XamlIlMjonirPropertyNode(lineInfo, avaloniaPropertyBaseType, clrProperty);
        }

        public static IXamlType GetMjonirPropertyType(IXamlField field,
            MjonirXamlIlWellKnownTypes types, IXamlLineInfo lineInfo)
        {
            var avaloniaPropertyType = field.FieldType;
            while (avaloniaPropertyType != null)
            {
                if (avaloniaPropertyType.GenericTypeDefinition?.Equals(types.MjonirPropertyT) == true)
                {
                    return avaloniaPropertyType.GenericArguments[0];
                }

                avaloniaPropertyType = avaloniaPropertyType.BaseType;
            }

            throw new XamlX.XamlTransformException(
                $"{field.Name}'s type {field.FieldType} doesn't inherit from  MjonirProperty<T>, make sure to use typed properties",
                lineInfo);

        }
    }

    interface IXamlIlMjonirPropertyNode : IXamlAstValueNode
    {
        IXamlType MjonirPropertyType { get; }
    }

    // Marker interface, used to identify whether the Mjonir property represents Classes
    interface IXamlIlMjonirClassPropertyNode : IXamlIlMjonirPropertyNode
    {

    }

    class XamlIlMjonirPropertyNode : XamlAstNode, IXamlAstValueNode, IXamlIlAstEmitableNode, IXamlIlMjonirPropertyNode
    {
        public XamlIlMjonirPropertyNode(IXamlLineInfo lineInfo, IXamlType type, XamlAstClrProperty property, IXamlType propertyType) : base(lineInfo)
        {
            Type = new XamlAstClrTypeReference(this, type, false);
            Property = property;
            MjonirPropertyType = propertyType;
        }

        public XamlIlMjonirPropertyNode(IXamlLineInfo lineInfo, IXamlType type, XamlAstClrProperty property)
            : this(lineInfo, type, property, GetPropertyType(property))
        {
        }

        public XamlAstClrProperty Property { get; }

        public IXamlAstTypeReference Type { get; }
        public XamlILNodeEmitResult Emit(XamlIlEmitContext context, IXamlILEmitter codeGen)
        {
            if (!XamlIlMjonirPropertyHelper.Emit(context, codeGen, Property))
                throw new XamlX.XamlLoadException(Property.Name + " is not an MjonirProperty", this);
            return XamlILNodeEmitResult.Type(0, Type.GetClrType());
        }

        public IXamlType MjonirPropertyType { get; }

        private static IXamlType GetPropertyType(XamlAstClrProperty property) =>
            property.Getter?.ReturnType
            ?? property.Setters.FirstOrDefault()?.Parameters[0]
            ?? throw new InvalidOperationException(
                $"Unable to resolve \"{property.DeclaringType.Name}.{property.Name}\" property type. There is no setter or getter.");
    }

    class XamlIlMjonirPropertyFieldNode : XamlAstNode, IXamlAstValueNode, IXamlIlAstEmitableNode, IXamlIlMjonirPropertyNode
    {
        private readonly IXamlField _field;

        public XamlIlMjonirPropertyFieldNode(MjonirXamlIlWellKnownTypes types,
            IXamlLineInfo lineInfo, IXamlField field) : base(lineInfo)
        {
            _field = field;
            MjonirPropertyType = XamlIlMjonirPropertyHelper.GetMjonirPropertyType(field,
                types, lineInfo);
        }
        
        

        public IXamlAstTypeReference Type => new XamlAstClrTypeReference(this, _field.FieldType, false);
        public XamlILNodeEmitResult Emit(XamlIlEmitContext context, IXamlILEmitter codeGen)
        {
            codeGen.Ldsfld(_field);
            return XamlILNodeEmitResult.Type(0, _field.FieldType);
        }

        public IXamlType MjonirPropertyType { get; }
    }

    interface IXamlIlMjonirProperty
    {
        IXamlField MjonirProperty { get; }
    }
    
    class XamlIlMjonirProperty : XamlAstClrProperty, IXamlIlMjonirProperty
    {
        public IXamlField MjonirProperty { get; }
        public XamlIlMjonirProperty(XamlAstClrProperty original, IXamlField field,
            MjonirXamlIlWellKnownTypes types)
            :base(original, original.Name, original.DeclaringType, original.Getter, original.Setters, original.CustomAttributes)
        {
            var assignBinding = original.CustomAttributes.Any(ca => ca.Type.Equals(types.AssignBindingAttribute));

            MjonirProperty = field;
            if (!assignBinding)
                Setters.Insert(0, new BindingSetter(types, original.DeclaringType, field));

            // Styled and attached properties can be set with a BindingPriority when they're
            // assigned in a ControlTemplate.
            if (field.FieldType.GenericTypeDefinition == types.StyledPropertyT ||
                field.FieldType.GenericTypeDefinition == types.MjonirAttachedPropertyT)
            {
                var propertyType = field.FieldType.GenericArguments[0];
                Setters.Insert(0, new SetValueWithPrioritySetter(types, original.DeclaringType, field, propertyType));
                if (!assignBinding)
                    Setters.Insert(1, new BindingWithPrioritySetter(types, original.DeclaringType, field));
            }

            Setters.Insert(0, new UnsetValueSetter(types, original.DeclaringType, field));
            TypeConverters = original.TypeConverters;
        }

        abstract class MjonirPropertyCustomSetter : IXamlILOptimizedEmitablePropertySetter, IEquatable<MjonirPropertyCustomSetter>
        {
            protected readonly MjonirXamlIlWellKnownTypes Types;
            protected readonly IXamlField MjonirProperty;

            protected MjonirPropertyCustomSetter(
                MjonirXamlIlWellKnownTypes types,
                IXamlType declaringType,
                IXamlField avaloniaProperty,
                bool allowNull,
                IReadOnlyList<IXamlType> parameters)
            {
                Types = types;
                MjonirProperty = avaloniaProperty;
                TargetType = declaringType;
                Parameters = parameters;
                BinderParameters = new PropertySetterBinderParameters
                {
                    AllowXNull = allowNull,
                    AllowRuntimeNull = allowNull
                };
            }

            public IXamlType TargetType { get; }

            public PropertySetterBinderParameters BinderParameters { get; }

            public IReadOnlyList<IXamlType> Parameters { get; }
            public IReadOnlyList<IXamlCustomAttribute> CustomAttributes => Array.Empty<IXamlCustomAttribute>();

            public abstract void Emit(IXamlILEmitter emitter);

            public abstract void EmitWithArguments(
                XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context,
                IXamlILEmitter emitter,
                IReadOnlyList<IXamlAstValueNode> arguments);

            public bool Equals(MjonirPropertyCustomSetter? other)
            {
                if (ReferenceEquals(null, other))
                    return false;
                if (ReferenceEquals(this, other))
                    return true;

                return GetType() == other.GetType() && MjonirProperty.Equals(other.MjonirProperty);
            }

            public override bool Equals(object? obj)
                => Equals(obj as MjonirPropertyCustomSetter);

            public override int GetHashCode() 
                => MjonirProperty.GetHashCode();
        }

        class BindingSetter : MjonirPropertyCustomSetter
        {
            public BindingSetter(
                MjonirXamlIlWellKnownTypes types,
                IXamlType declaringType,
                IXamlField avaloniaProperty)
                : base(types, declaringType, avaloniaProperty, false, [types.BindingBase])
            {
            }

            public override void Emit(IXamlILEmitter emitter)
            {
                using (var bloc = emitter.LocalsPool.GetLocal(Types.BindingBase))
                    emitter
                        .Stloc(bloc.Local)
                        .Ldsfld(MjonirProperty)
                        .Ldloc(bloc.Local)
                        .EmitCall(Types.MjonirObjectBindMethod, true);
            }

            public override void EmitWithArguments(
                XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context,
                IXamlILEmitter emitter,
                IReadOnlyList<IXamlAstValueNode> arguments)
            {
                emitter.Ldsfld(MjonirProperty);
                context.Emit(arguments[0], emitter, Parameters[0]);
                emitter.EmitCall(Types.MjonirObjectBindMethod, true);
            }
        }

        class BindingWithPrioritySetter : MjonirPropertyCustomSetter
        {
            public BindingWithPrioritySetter(
                MjonirXamlIlWellKnownTypes types,
                IXamlType declaringType,
                IXamlField avaloniaProperty)
                : base(types, declaringType, avaloniaProperty, false, [types.BindingPriority, types.BindingBase])
            {
            }

            public override void Emit(IXamlILEmitter emitter)
            {
                using (var bloc = emitter.LocalsPool.GetLocal(Types.BindingBase))
                    emitter
                        .Stloc(bloc.Local)
                        .Pop() // ignore priority
                        .Ldsfld(MjonirProperty)
                        .Ldloc(bloc.Local)
                        .EmitCall(Types.MjonirObjectBindMethod, true);
            }

            public override void EmitWithArguments(
                XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context,
                IXamlILEmitter emitter,
                IReadOnlyList<IXamlAstValueNode> arguments)
            {
                emitter.Ldsfld(MjonirProperty);
                context.Emit(arguments[1], emitter, Parameters[1]);
                emitter.EmitCall(Types.MjonirObjectBindMethod, true);
            }
        }

        class SetValueWithPrioritySetter : MjonirPropertyCustomSetter
        {
            public SetValueWithPrioritySetter(
                MjonirXamlIlWellKnownTypes types,
                IXamlType declaringType,
                IXamlField avaloniaProperty,
                IXamlType propertyType)
                : base(types, declaringType, avaloniaProperty, propertyType.AcceptsNull(), [types.BindingPriority, propertyType])
            {
            }

            public override void Emit(IXamlILEmitter emitter)
            {
                /*
                  Current stack:
                   - object
                   - binding priority
                   - value
                */

                using (var valueLocal = emitter.LocalsPool.GetLocal(Parameters[1]))
                using (var priorityLocal = emitter.LocalsPool.GetLocal(Types.Int))
                    emitter
                        .Stloc(valueLocal.Local)
                        .Stloc(priorityLocal.Local)
                        .Ldsfld(MjonirProperty)
                        .Ldloc(valueLocal.Local)
                        .Ldloc(priorityLocal.Local);

                EmitSetStyledPropertyValue(emitter);
            }

            public override void EmitWithArguments(
                XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context,
                IXamlILEmitter emitter,
                IReadOnlyList<IXamlAstValueNode> arguments)
            {
                emitter.Ldsfld(MjonirProperty);
                context.Emit(arguments[1], emitter, Parameters[1]);
                context.Emit(arguments[0], emitter, Parameters[0]);
                EmitSetStyledPropertyValue(emitter);
            }

            private void EmitSetStyledPropertyValue(IXamlILEmitter emitter)
            {
                var method = Types.MjonirObjectSetStyledPropertyValue.MakeGenericMethod(new[] { Parameters[1] });
                emitter.EmitCall(method, true);
            }
        }

        class UnsetValueSetter : MjonirPropertyCustomSetter
        {
            public UnsetValueSetter(
                MjonirXamlIlWellKnownTypes types,
                IXamlType declaringType,
                IXamlField avaloniaProperty)
                : base(types, declaringType, avaloniaProperty, false, [types.UnsetValueType])
            {
            }

            public override void Emit(IXamlILEmitter codegen)
            {
                codegen.Pop();
                EmitSetValue(codegen);
            }

            public override void EmitWithArguments(
                XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context,
                IXamlILEmitter emitter,
                IReadOnlyList<IXamlAstValueNode> arguments)
            {
                EmitSetValue(emitter);
            }

            private void EmitSetValue(IXamlILEmitter emitter)
            {
                // Ignore the instance and load one from the static field to avoid extra local variable
                var unsetValue = Types.MjonirProperty.Fields.First(f => f.Name == "UnsetValue");

                emitter
                    .Ldsfld(MjonirProperty)
                    .Ldsfld(unsetValue)
                    .Ldc_I4(0)
                    .EmitCall(Types.MjonirObjectSetValueMethod, true);
            }
        }
    }

    sealed class XamlIlMjonirClassProperty : XamlAstClrProperty,
        IXamlIlMjonirClassPropertyNode,
        IXamlAstValueNode,
        IXamlAstLocalsEmitableNode<IXamlILEmitter, XamlILNodeEmitResult>
    {
        private readonly IXamlMethod _method;
        private readonly MjonirXamlIlWellKnownTypes _types;
        private readonly string _className;
        private readonly IXamlAstTypeReference _type;
        private readonly IXamlType _returnType;

        public XamlIlMjonirClassProperty(MjonirXamlIlWellKnownTypes types,
            string className,
            IXamlLineInfo lineInfo) : base(lineInfo, className, types.Classes, null)
        {
            Parameters = [types.XamlIlTypes.String];
            _method = types.GetClassProperty;
            MjonirPropertyType = types.XamlIlTypes.Boolean;
            _types = types;
            _returnType = _types.MjonirPropertyT.MakeGenericType(types.XamlIlTypes.Boolean);
            _type = new XamlAstClrTypeReference(this, _returnType, false);
            _className = className;
            Setters = [];
        }

        public IXamlType MjonirPropertyType { get; }
        public IReadOnlyList<IXamlType> Parameters { get; }
        public IXamlAstTypeReference Type => _type;

        public PropertySetterBinderParameters BinderParameters { get; } = new PropertySetterBinderParameters();

        public XamlILNodeEmitResult Emit(XamlEmitContextWithLocals<IXamlILEmitter, XamlILNodeEmitResult> context, IXamlILEmitter emitter)
        {
            using (var loc = emitter.LocalsPool.GetLocal(_types.XamlIlTypes.String))
            {
                emitter
                    .Ldstr(_className);
                emitter.EmitCall(_method, false);
            }
            return XamlILNodeEmitResult.Type(0, _returnType);
        }
    }
}
