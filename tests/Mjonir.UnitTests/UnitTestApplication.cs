using System;
using Mjonir.Input;
using Mjonir.Platform;
using Mjonir.Styling;
using Mjonir.Controls;
using Mjonir.Threading;
using System.Reactive.Disposables;
using System.Threading;
using Mjonir.Input.Platform;
using Mjonir.Animation;
using Mjonir.Media;

namespace Mjonir.UnitTests
{
    public class UnitTestApplication : Application
    {
        private readonly TestServices _services;

        public UnitTestApplication() : this(null)
        {

        }

        public UnitTestApplication(TestServices? services)
        {
            _services = services ?? new TestServices();
            MjonirLocator.CurrentMutable.BindToSelf<Application>(this);
            RegisterServices();
        }

        static UnitTestApplication()
        {
            AssetLoader.RegisterResUriParsers();
        }

        public static new UnitTestApplication Current => (UnitTestApplication)Application.Current!;

        public TestServices Services => _services;

        public static IDisposable Start(TestServices? services = null)
        {
            var scope = MjonirLocator.EnterScope();
            var oldContext = SynchronizationContext.Current;
            _ = new UnitTestApplication(services);
            Dispatcher.ResetBeforeUnitTests();
            return Disposable.Create(() =>
            {
                if (Dispatcher.UIThread.CheckAccess())
                {
                    Dispatcher.UIThread.RunJobs();
                }

                (MjonirLocator.Current.GetService<IToolTipService>() as ToolTipService)?.Dispose();
                (MjonirLocator.Current.GetService<FontManager>() as IDisposable)?.Dispose();
                (MjonirLocator.Current.GetService<IInputManager>() as IDisposable)?.Dispose();

                Dispatcher.ResetForUnitTests();
                scope.Dispose();
                Dispatcher.ResetBeforeUnitTests();
                SynchronizationContext.SetSynchronizationContext(oldContext);
            });
        }

        public override void RegisterServices()
        {
            // Arrange (as part of layouting) calls TaskScheduler.FromCurrentSynchronizationContext, which needs a non-null context.
            // If it's null, it will fail. So we need to ensure it's not null.
            // Historically, this line wasn't needed because xunit itself used to always install its own SynchronizationContext.
            // This was changed in xunit.v3.
            if (SynchronizationContext.Current is null)
            {
                SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
            }

            MjonirLocator.CurrentMutable
                .Bind<IAssetLoader?>().ToConstant(Services.AssetLoader)
                .Bind<IGlobalClock?>().ToConstant(Services.GlobalClock)
                .BindToSelf<IGlobalStyles>(this)
                .Bind<IInputManager?>().ToConstant(Services.InputManager)
                .Bind<IToolTipService?>().ToConstant(Services.InputManager == null ? null : new ToolTipService(Services.InputManager))
                .Bind<IKeyboardDevice?>().ToConstant(Services.KeyboardDevice?.Invoke())
                .Bind<IMouseDevice?>().ToConstant(Services.MouseDevice?.Invoke())
                .Bind<IKeyboardNavigationHandler?>().ToFunc(Services.KeyboardNavigation ?? (() => null))
                .Bind<IRuntimePlatform?>().ToConstant(Services.Platform)
                .Bind<IPlatformRenderInterface?>().ToConstant(Services.RenderInterface)
                .Bind<IFontManagerImpl?>().ToConstant(Services.FontManagerImpl)
                .Bind<ITextShaperImpl?>().ToConstant(Services.TextShaperImpl)
                .Bind<ICursorFactory?>().ToConstant(Services.StandardCursorFactory)
                .Bind<IWindowingPlatform?>().ToConstant(Services.WindowingPlatform)
                .Bind<PlatformHotkeyConfiguration>().ToSingleton<PlatformHotkeyConfiguration>()
                .Bind<IPlatformSettings>().ToConstant(Services.PlatformSettings ?? new DefaultPlatformSettings())
                .Bind<IAccessKeyHandler?>().ToFunc(Services.AccessKeyHandler ?? (() => null));

            InitializeThemeVariant();

            // This is a hack to make tests work, we need to refactor the way font manager is registered
            // See https://github.com/AvaloniaUI/Avalonia/issues/10081
            MjonirLocator.CurrentMutable.Bind<FontManager>().ToConstant((FontManager)null!);
            var theme = Services.Theme?.Invoke();

            if (theme is Style styles)
            {
                Styles.AddRange(styles.Children);
            }
            else if (theme is not null)
            {
                Styles.Add(theme);
            }
        }
    }
}
