using System;
using System.Threading;
using Mjonir.Controls;
using Mjonir.Headless;
using Mjonir.Input;
using Mjonir.Media;
using Mjonir.Platform;
using Mjonir.Themes.Simple;
using Mjonir.Threading;
using Xunit;

namespace Mjonir.UnitTests;

/// <summary>
/// Test application running on the real headless platform, set up through <see cref="AppBuilder"/>
/// so that the platform owns its own slice of the locator.
/// </summary>
/// <remarks>
/// This is deliberately not a <see cref="TestServices"/> flavour: the headless platform registers
/// services of its own (keyboard device, clipboard, render loop, platform settings, hotkey config),
/// and <see cref="UnitTestApplication"/> binds the same keys from its service bag, so the two
/// overwrite each other depending on when the platform happens to initialize.
/// </remarks>
public class HeadlessUnitTestApplication : Application
{
    public HeadlessUnitTestApplication()
    {
        Styles.Add(new SimpleTheme());
    }

    public static Scope Start(MjonirHeadlessPlatformOptions? options = null)
    {
        var scope = MjonirLocator.EnterScope();
        var oldContext = SynchronizationContext.Current;

        try
        {
            Dispatcher.ResetBeforeUnitTests();

            AppBuilder.Configure<HeadlessUnitTestApplication>()
                // Popups default to dedicated top-levels here, matching the desktop platforms
                // and the app used by Mjonir.Headless.UnitTests.
                .UseHeadless(options ?? new MjonirHeadlessPlatformOptions { OverlayPopups = false })
                .AfterPlatformServicesSetup(_ => MjonirLocator.CurrentMutable
                    .Bind<IFontManagerImpl>().ToConstant(new TestFontManager()))
                .SetupUnsafe();
        }
        catch
        {
            scope.Dispose();
            throw;
        }

        return new Scope(scope, oldContext);
    }

    public sealed class Scope(IDisposable locatorScope, SynchronizationContext? oldContext) : IDisposable
    {
        /// <summary>
        /// Runs pending dispatcher jobs, tied to the test's cancellation token. Headless top-levels
        /// post activation, resizes and rendering, so tests have to let those settle between acts.
        /// </summary>
        public void RunJobs(DispatcherPriority? priority = null) =>
            Dispatcher.UIThread.RunJobs(priority, TestContext.Current.CancellationToken);

        public void Dispose()
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                Dispatcher.UIThread.RunJobs();
            }

            (MjonirLocator.Current.GetService<IToolTipService>() as ToolTipService)?.Dispose();
            (MjonirLocator.Current.GetService<FontManager>() as IDisposable)?.Dispose();
            (MjonirLocator.Current.GetService<IInputManager>() as IDisposable)?.Dispose();

            Dispatcher.ResetForUnitTests();
            locatorScope.Dispose();
            Dispatcher.ResetBeforeUnitTests();
            SynchronizationContext.SetSynchronizationContext(oldContext);
        }
    }
}
