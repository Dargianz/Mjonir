using System;
using Mjonir.Data;
using Mjonir.PropertyStore;

namespace Mjonir.Styling
{
    internal class PropertySetterTemplateInstance : IValueEntry, ISetterInstance
    {
        private readonly ITemplate _template;
        private object? _value;

        public PropertySetterTemplateInstance(MjonirProperty property, ITemplate template)
        {
            _template = template;
            Property = property;
        }

        public MjonirProperty Property { get; }

        public bool HasValue() => true;
        public object? GetValue() => _value ??= _template.Build();

        bool IValueEntry.GetDataValidationState(out BindingValueType state, out Exception? error)
        {
            state = BindingValueType.Value;
            error = null;
            return false;
        }

        void IValueEntry.Unsubscribe() { }
    }
}
