using System;
using System.Runtime.CompilerServices;
using Mjonir.Data;
using Mjonir.Data.Core;
using Mjonir.PropertyStore;

namespace Mjonir
{
    /// <summary>
    /// Base class for direct properties.
    /// </summary>
    /// <typeparam name="TValue">The type of the property's value.</typeparam>
    /// <remarks>
    /// Whereas <see cref="DirectProperty{TOwner, TValue}"/> is typed on the owner type, this base
    /// class provides a non-owner-typed interface to a direct property.
    /// </remarks>
    public abstract class DirectPropertyBase<TValue> : MjonirProperty<TValue>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DirectPropertyBase{TValue}"/> class.
        /// </summary>
        /// <param name="name">The name of the property.</param>
        /// <param name="ownerType">The type of the class that registers the property.</param>
        /// <param name="metadata">The property metadata.</param>
        private protected DirectPropertyBase(
            string name,
            Type ownerType,
            MjonirPropertyMetadata metadata)
            : base(name, ownerType, ownerType, metadata)
        {
            IsDirect = true;
            Owner = ownerType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DirectPropertyBase{TValue}"/> class.
        /// </summary>
        /// <param name="source">The property to copy.</param>
        /// <param name="ownerType">The new owner type.</param>
        /// <param name="metadata">Optional overridden metadata.</param>
        private protected DirectPropertyBase(
            DirectPropertyBase<TValue> source,
            Type ownerType,
            MjonirPropertyMetadata metadata)
            : base(source, ownerType, metadata)
        {
            IsDirect = true;
            Owner = ownerType;
        }

        /// <summary>
        /// Gets the type that registered the property.
        /// </summary>
        public Type Owner { get; }

        /// <summary>
        /// Gets the value of the property on the instance.
        /// </summary>
        /// <param name="instance">The instance.</param>
        /// <returns>The property value.</returns>
        internal abstract TValue InvokeGetter(MjonirObject instance);

        /// <summary>
        /// Sets the value of the property on the instance.
        /// </summary>
        /// <param name="instance">The instance.</param>
        /// <param name="value">The value.</param>
        internal abstract void InvokeSetter(MjonirObject instance, BindingValue<TValue> value);

        /// <summary>
        /// Gets the unset value for the property on the specified type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>The unset value.</returns>
        public TValue GetUnsetValue(Type type)
            => GetMetadata(type).UnsetValue;

        /// <summary>
        /// Gets the unset value for the property on the specified object.
        /// </summary>
        /// <param name="owner">The object.</param>
        /// <returns>The unset value.</returns>
        public TValue GetUnsetValue(MjonirObject owner)
            => GetMetadata(owner).UnsetValue;

        /// <inheritdoc cref="MjonirProperty.GetMetadata(System.Type)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public new DirectPropertyMetadata<TValue> GetMetadata(Type type)
            => CastMetadata(base.GetMetadata(type));

        /// <inheritdoc cref="MjonirProperty.GetMetadata(Mjonir.MjonirObject)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public new DirectPropertyMetadata<TValue> GetMetadata(MjonirObject owner)
            => CastMetadata(base.GetMetadata(owner));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static DirectPropertyMetadata<TValue> CastMetadata(MjonirPropertyMetadata metadata)
        {
#if DEBUG
            return (DirectPropertyMetadata<TValue>)metadata;
#else
            // Avoid casts in release mode for performance.
            // We control every path:
            // it shouldn't be possible a metadata type other than a DirectPropertyMetadata<T> stored for a DirectPropertyBase<T>.
            return Unsafe.As<DirectPropertyMetadata<TValue>>(metadata);
#endif
        }

        /// <summary>
        /// Overrides the metadata for the property on the specified type.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="metadata">The metadata.</param>
        public void OverrideMetadata<T>(DirectPropertyMetadata<TValue> metadata) where T : MjonirObject
        {
            base.OverrideMetadata(typeof(T), metadata);
        }

        /// <summary>
        /// Overrides the metadata for the property on the specified type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="metadata">The metadata.</param>
        public void OverrideMetadata(Type type, DirectPropertyMetadata<TValue> metadata)
        {
            base.OverrideMetadata(type, metadata);
        }

        internal override EffectiveValue CreateEffectiveValue(MjonirObject o)
        {
            throw new InvalidOperationException("Cannot create EffectiveValue for direct property.");
        }

        /// <inheritdoc/>
        internal override void RouteClearValue(MjonirObject o)
        {
            o.ClearValue<TValue>(this);
        }

        internal override void RouteCoerceDefaultValue(MjonirObject o)
        {
            // Do nothing.
        }

        /// <inheritdoc/>
        internal override object? RouteGetValue(MjonirObject o)
        {
            return o.GetValue<TValue>(this);
        }

        internal override object? RouteGetBaseValue(MjonirObject o)
        {
            return o.GetValue<TValue>(this);
        }

        /// <inheritdoc/>
        internal override IDisposable? RouteSetValue(
            MjonirObject o,
            object? value,
            BindingPriority priority)
        {
            var v = TryConvert(value);

            if (v.HasValue)
            {
                o.SetValue<TValue>(this, (TValue)v.Value!);
            }
            else if (v.Type == BindingValueType.UnsetValue)
            {
                o.ClearValue(this);
            }
            else if (v.HasError)
            {
                throw v.Error!;
            }

            return null;
        }

        internal override void RouteSetDirectValueUnchecked(MjonirObject o, IValueEntry entry)
        {
            var value = GetValue(entry, o);
            var bindingValue = new BindingValue<TValue>(value);
            o.SetDirectValueUnchecked(this, bindingValue);
        }

        internal override void RouteSetCurrentValue(MjonirObject o, object? value)
        {
            RouteSetValue(o, value, BindingPriority.LocalValue);
        }

        /// <summary>
        /// Routes an untyped Bind call to a typed call.
        /// </summary>
        /// <param name="o">The object instance.</param>
        /// <param name="source">The binding source.</param>
        /// <param name="priority">The priority.</param>
        internal override IDisposable RouteBind(
            MjonirObject o,
            IObservable<object?> source,
            BindingPriority priority)
        {
            return o.Bind(this, source);
        }

        private TValue GetValue(IValueEntry entry, MjonirObject o)
            => IValueEntry.TryGetValue<TValue>(entry, out var value) ? value : GetMetadata(o).UnsetValue;
    }
}
