using Mjonir.Markup.Xaml;
using Mjonir.Styling;

// ReSharper disable once CheckNamespace
namespace ShadUI;

/// <summary>
///     The main theme for the application.
/// </summary>
public class ShadTheme : Styles
{
    /// <summary>
    ///     Returns a new instance of the <see cref="ShadTheme" /> class.
    /// </summary>
    public ShadTheme()
    {
        MjonirXamlLoader.Load(this);
        AndroidOnScreenKeyboard.Initialize();
    }
}