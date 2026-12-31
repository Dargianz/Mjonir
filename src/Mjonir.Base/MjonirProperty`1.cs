using System;
using System.Diagnostics.CodeAnalysis;
using Mjonir.Data;
using Mjonir.Reactive;
using Mjonir.Utilities;

namespace Mjonir
{
    /// <summary>
    /// A typed avalonia property.
    /// </summary>
    /// <typeparam name="TValue">The value type of the property.</typeparam>
    public abstract class MjonirProperty<TValue> : MjonirProperty
    {
        private readonly LightweightSubject<MjonirPropertyChangedEventArgs<TValue>> _changed;

        /// <summary>
        /// Initializes a new instance of the <see cref="MjonirProperty{TValue}"/> class.
        /// </summary>
        /// <param name="name">The name of the property.</param>
        /// <param name="ownerType">The type of the class that registers the property.</param>
        /// <param name="hostType">The class that the property being is registered on.</param>
        /// <param name="metadata">The property metadata.</param>
        /// <param name="notifying">A <see cref="MjonirProperty.Notifying"/> callback.</param>
        private protected MjonirProperty(
            string name,
            Type ownerType,
            Type hostType,
            MjonirPropertyMetadata metadata,
            Action<MjonirObject, bool>? notifying = null)
            : base(name, typeof(TValue), ownerType, hostType, metadata, notifying)
        {
            _changed = new LightweightSubject<MjonirPropertyChangedEventArgs<TValue>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MjonirProperty{TValue}"/> class.
        /// </summary>
        /// <param name="source">The property to copy.</param>
        /// <param name="ownerType">The new owner type.</param>
        /// <param name="metadata">Optional overridden metadata.</param>
        private protected MjonirProperty(
            MjonirProperty<TValue> source,
            Type ownerType,
            MjonirPropertyMetadata? metadata)
            : base(source, ownerType, metadata)
        {
            _changed = source._changed;
        }

        /// <summary>
        /// Gets an observable that is fired when this property changes on any
        /// <see cref="MjonirObject"/> instance.
        /// </summary>
        /// <value>
        /// An observable that is fired when this property changes on any
        /// <see cref="MjonirObject"/> instance.
        /// </value>

        public new IObservable<MjonirPropertyChangedEventArgs<TValue>> Changed => _changed;

        /// <summary>
        /// Notifies the <see cref="Changed"/> observable.
        /// </summary>
        /// <param name="e">The observable arguments.</param>
        internal void NotifyChanged(MjonirPropertyChangedEventArgs<TValue> e)
        {
            _changed.OnNext(e);
        }

        private protected override IObservable<MjonirPropertyChangedEventArgs> GetChanged() => Changed;

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = TrimmingMessages.ImplicitTypeConversionSupressWarningMessage)]
        private protected BindingValue<object?> TryConvert(object? value)
        {
            if (value == UnsetValue)
            {
                return BindingValue<object?>.Unset;
            }
            else if (value == BindingOperations.DoNothing)
            {
                return BindingValue<object?>.DoNothing;
            }

            if (!TypeUtilities.TryConvertImplicit(PropertyType, value, out var converted))
            {
                var error = new ArgumentException(string.Format(
                    "Invalid value for Property '{0}': '{1}' ({2})",
                    Name,
                    value,
                    value?.GetType().FullName ?? "(null)"));
                return BindingValue<object?>.BindingError(error);
            }

            return converted;
        }
    }
}
