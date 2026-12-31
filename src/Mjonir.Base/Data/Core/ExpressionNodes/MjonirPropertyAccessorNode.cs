using System;
using System.Collections.Generic;
using System.Text;
using Mjonir.Utilities;

namespace Mjonir.Data.Core.ExpressionNodes;

internal sealed class MjonirPropertyAccessorNode :
    ExpressionNode,
    ISettableNode,
    IWeakEventSubscriber<MjonirPropertyChangedEventArgs>
{
    private readonly bool _acceptsNull;

    public MjonirPropertyAccessorNode(MjonirProperty property, bool acceptsNull)
    {
        Property = property;
        _acceptsNull = acceptsNull;
    }

    public MjonirProperty Property { get; }
    public Type? ValueType => Property.PropertyType;

    override public void BuildString(StringBuilder builder)
    {
        if (builder.Length > 0 && builder[builder.Length - 1] != '!')
            builder.Append('.');
        builder.Append(Property.Name);
    }

    public bool WriteValueToSource(object? value, IReadOnlyList<ExpressionNode> nodes)
    {
        if (Source is MjonirObject o)
        {
            o.SetValue(Property, value);
            return true;
        }

        return false;
    }

    protected override void OnSourceChanged(object? source, Exception? dataValidationError)
    {
        if (source is null)
        {
            if (_acceptsNull)
                ShortCircuitNull();
            else
                ValidateNonNullSource(source);
            return;
        }

        if (source is MjonirObject newObject)
        {
            WeakEvents.MjonirPropertyChanged.Subscribe(newObject, this);
            SetValue(newObject.GetValue(Property));
        }
    }

    protected override void Unsubscribe(object oldSource)
    {
        if (oldSource is MjonirObject oldObject)
            WeakEvents.MjonirPropertyChanged.Unsubscribe(oldObject, this);
    }

    public void OnEvent(object? sender, WeakEvent ev, MjonirPropertyChangedEventArgs e)
    {
        if (e.Property == Property && Source is MjonirObject o)
            SetValue(o.GetValue(Property));
    }
}
