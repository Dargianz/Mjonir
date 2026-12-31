using System;

namespace Mjonir.Data.Core.ExpressionNodes;

/// <summary>
/// A node in an <see cref="BindingExpression"/> which selects the value of the visual
/// parent's DataContext.
/// </summary>
internal sealed class ParentDataContextNode : DataContextNodeBase
{
    private static readonly MjonirObject s_unset = new();
    private MjonirObject? _parent = s_unset;

    protected override void OnSourceChanged(object? source, Exception? dataValidationError)
    {
        if (!ValidateNonNullSource(source))
            return;

        if (source is MjonirObject newElement)
            newElement.PropertyChanged += OnPropertyChanged;

        if (source is Visual v)
            SetParent(v.GetValue(Visual.VisualParentProperty));
        else
            SetParent(null);
    }

    protected override void Unsubscribe(object oldSource)
    {
        if (oldSource is MjonirObject oldElement)
            oldElement.PropertyChanged -= OnPropertyChanged;
    }

    private void SetParent(MjonirObject? parent)
    {
        if (parent == _parent)
            return;

        Unsubscribe();
        _parent = parent;

        if (_parent is IDataContextProvider)
        {
            _parent.PropertyChanged += OnParentPropertyChanged;
            SetValue(_parent.GetValue(StyledElement.DataContextProperty));
        }
        else
        {
            SetValue(null);
        }
    }

    private void Unsubscribe()
    {
        if (_parent is not null)
            _parent.PropertyChanged -= OnParentPropertyChanged;
    }

    private void OnPropertyChanged(object? sender, MjonirPropertyChangedEventArgs e)
    {
        if (e.Property == Visual.VisualParentProperty)
            SetParent(e.NewValue as MjonirObject);
    }

    private void OnParentPropertyChanged(object? sender, MjonirPropertyChangedEventArgs e)
    {
        if (e.Property == StyledElement.DataContextProperty)
            SetValue(e.NewValue);
    }
}
