using Mjonir;
using Mjonir.Controls;
using Mjonir.Controls.ApplicationLifetimes;

// ReSharper disable once CheckNamespace
namespace ShadUI;

/// <summary>
///     Provides extension methods for <see cref="Mjonir.Application" /> class.
/// </summary>
internal static class ApplicationExt
{
    /// <summary>
    ///     Gets the top-level window or visual element from an <see cref="Mjonir.Application" />.
    /// </summary>
    /// <param name="app">The <see cref="Mjonir.Application" /> instance.</param>
    /// <returns>
    ///     The top-level window or visual element if found; otherwise, null.
    ///     For desktop applications, returns the main window.
    ///     For single-view applications, returns the visual root of the main view.
    /// </returns>
    public static TopLevel? GetTopLevel(this Application? app)
    {
        if (app is null) return null;

        if (app.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) return desktop.MainWindow;
        if (app.ApplicationLifetime is ISingleViewApplicationLifetime viewApp && viewApp.MainView is { } mainView)
        {
            return TopLevel.GetTopLevel(mainView);
        }

        return null;
    }
}