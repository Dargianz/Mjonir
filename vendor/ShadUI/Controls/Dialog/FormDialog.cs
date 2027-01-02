using Mjonir;
using Mjonir.Controls;

namespace ShadUI;

/// <summary>
///     A dialog with an optional icon, a title, scrollable form content, and footer actions.
///     Show it with <see cref="DialogManager.ShowForm"/>.
/// </summary>
public class FormDialog : ContentControl
{
    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        MjonirProperty.Register<FormDialog, string?>(nameof(Title));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<Control?> IconProperty =
        MjonirProperty.Register<FormDialog, Control?>(nameof(Icon));

    /// <summary>Defines the <see cref="Footer"/> property.</summary>
    public static readonly StyledProperty<Control?> FooterProperty =
        MjonirProperty.Register<FormDialog, Control?>(nameof(Footer));

    /// <summary>Gets or sets the dialog heading.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the icon next to the title.</summary>
    public Control? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the footer content, such as a panel of action buttons.</summary>
    public Control? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }
}
