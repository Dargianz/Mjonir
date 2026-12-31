using System;
using Mjonir.Controls;
using Mjonir.Data;

#nullable enable

namespace Mjonir.Base.UnitTests.Data.Core;

/// <summary>
/// A <see cref="TextBox"/> which stores the latest binding error state.
/// </summary>
public class ErrorCollectingTextBox : TextBox
{
    public Exception? Error { get; private set; }
    public BindingValueType ErrorState { get; private set; }

    protected override void UpdateDataValidation(MjonirProperty property, BindingValueType state, Exception? error)
    {
        if (property == TextProperty)
        {
            Error = error;
            ErrorState = state;
        }

        base.UpdateDataValidation(property, state, error);
    }
}
