using Mjonir.Data;

namespace Mjonir.Diagnostics
{
    /// <summary>
    /// Holds diagnostic-related information about the value of an <see cref="MjonirProperty"/>
    /// on an <see cref="MjonirObject"/>.
    /// </summary>
    public sealed class MjonirPropertyValue
    {
        internal MjonirPropertyValue(
            MjonirProperty property,
            object? value,
            BindingPriority priority,
            string? diagnostic,
            bool isOverriddenCurrentValue)
        {
            Property = property;
            Value = value;
            Priority = priority;
            Diagnostic = diagnostic;
            IsOverriddenCurrentValue = isOverriddenCurrentValue;
        }

        /// <summary>
        /// Gets the property.
        /// </summary>
        public MjonirProperty Property { get; }

        /// <summary>
        /// Gets the current property value.
        /// </summary>
        public object? Value { get; }

        /// <summary>
        /// Gets the priority of the current value.
        /// </summary>
        public BindingPriority Priority { get; }

        /// <summary>
        /// Gets a diagnostic string.
        /// </summary>
        public string? Diagnostic { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Value"/> was overridden by a call to 
        /// <see cref="MjonirObject.SetCurrentValue{T}"/>.
        /// </summary>
        public bool IsOverriddenCurrentValue { get; }
    }
}
