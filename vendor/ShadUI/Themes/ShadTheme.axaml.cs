using Mjonir;
using Mjonir.Controls;
using Mjonir.Controls.Primitives;
using Mjonir.Markup.Xaml;
using Mjonir.Markup.Xaml.MarkupExtensions;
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

    /// <summary>
    /// Installs ShadUI and applies its theme resources to the application's flyouts.
    /// Call once from <see cref="Application.Initialize"/>.
    /// </summary>
    /// <param name="application">The application to initialize.</param>
    /// <param name="initialVariant">The starting theme variant. Defaults to light.</param>
    /// <param name="flyoutFontResource">An optional resource key for the flyout font family.</param>
    public static void Initialize(
        Application application,
        ThemeVariant? initialVariant = null,
        string? flyoutFontResource = null)
    {
        application.RequestedThemeVariant = initialVariant ?? ThemeVariant.Light;
        application.Styles.Add(new ShadTheme());

        var presenterType = typeof(FlyoutPresenter);
        var flyoutTheme = new ControlTheme(presenterType)
        {
            BasedOn = (ControlTheme)application.FindResource(presenterType)!,
            Setters =
            {
                new Setter(TemplatedControl.BackgroundProperty, new DynamicResourceExtension("CardBackgroundColor")),
                new Setter(TemplatedControl.BorderBrushProperty, new DynamicResourceExtension("BorderColor")),
                new Setter(TemplatedControl.CornerRadiusProperty, new DynamicResourceExtension("LgCornerRadius")),
                new Setter(TemplatedControl.ForegroundProperty, new DynamicResourceExtension("ForegroundColor"))
            }
        };

        if (flyoutFontResource is not null)
            flyoutTheme.Setters.Add(new Setter(
                TemplatedControl.FontFamilyProperty, new DynamicResourceExtension(flyoutFontResource)));

        application.Resources[presenterType] = flyoutTheme;
    }
}
