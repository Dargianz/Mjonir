using Mjonir.Data;

namespace Mjonir
{
    /// <summary>
    /// Provides information for an Mjonir property change.
    /// </summary>
    public class MjonirPropertyChangedEventArgs<T> : MjonirPropertyChangedEventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MjonirPropertyChangedEventArgs"/> class.
        /// </summary>
        /// <param name="sender">The object that the property changed on.</param>
        /// <param name="property">The property that changed.</param>
        /// <param name="oldValue">The old value of the property.</param>
        /// <param name="newValue">The new value of the property.</param>
        /// <param name="priority">The priority of the binding that produced the value.</param>
        public MjonirPropertyChangedEventArgs(
            MjonirObject sender,
            MjonirProperty<T> property,
            Optional<T> oldValue,
            BindingValue<T> newValue,
            BindingPriority priority)
            : this(sender, property, oldValue, newValue, priority, true)
        {
        }

        internal MjonirPropertyChangedEventArgs(
            MjonirObject sender,
            MjonirProperty<T> property,
            Optional<T> oldValue,
            BindingValue<T> newValue,
            BindingPriority priority,
            bool isEffectiveValueChange)
            : base(sender, priority, isEffectiveValueChange)
        {
            Property = property;
            OldValue = oldValue;
            NewValue = newValue;
        }

        /// <summary>
        /// Gets the property that changed.
        /// </summary>
        /// <value>
        /// The property that changed.
        /// </value>
        public new MjonirProperty<T> Property { get; }

        /// <summary>
        /// Gets the old value of the property.
        /// </summary>
        public new Optional<T> OldValue { get; private set; }

        /// <summary>
        /// Gets the new value of the property.
        /// </summary>
        public new BindingValue<T> NewValue { get; private set; }

        protected override MjonirProperty GetProperty() => Property;

        protected override object? GetOldValue() => OldValue.GetValueOrDefault(MjonirProperty.UnsetValue);

        protected override object? GetNewValue() => NewValue.GetValueOrDefault(MjonirProperty.UnsetValue);
    }
}
