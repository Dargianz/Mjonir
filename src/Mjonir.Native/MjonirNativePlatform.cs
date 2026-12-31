using System;
using System.Runtime.InteropServices;
using System.Threading;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Controls.Platform;
using Mjonir.Input;
using Mjonir.Input.Platform;
using Mjonir.Native.Interop;
using Mjonir.Platform;
using Mjonir.Rendering;
using Mjonir.Rendering.Composition;
using Mjonir.Threading;
using MicroCom.Runtime;

namespace Mjonir.Native
{
    internal sealed class MjonirNativePlatform : IWindowingPlatform, IDisposable
    {
        private readonly IMjonirNativeFactory _factory;
        private MjonirNativePlatformOptions? _options;
        private IPlatformGraphics? _platformGraphics;
        private int _isDisposed;

        [DllImport("libMjonirNative")]
        static extern IntPtr CreateMjonirNative();

        internal static readonly KeyboardDevice KeyboardDevice = new KeyboardDevice();
        internal static Compositor Compositor { get; private set; } = null!;

        public static MjonirNativePlatform Initialize(IntPtr factory, MjonirNativePlatformOptions options)
        {
            var factoryProxy = MicroComRuntime.CreateProxyFor<IMjonirNativeFactory>(factory, true);

            MjonirLocator.CurrentMutable.Bind<IMjonirNativeFactory>().ToConstant(factoryProxy);
            
            var result = new MjonirNativePlatform(factoryProxy);
            
            result.DoInitialize(options);

            return result;
        }

        delegate IntPtr CreateMjonirNativeDelegate();

        public static MjonirNativePlatform Initialize(MjonirNativePlatformOptions options)
        {
            if (options.MjonirNativeLibraryPath != null)
            {
                var lib = NativeLibrary.Load(options.MjonirNativeLibraryPath);
                if (!NativeLibrary.TryGetExport(lib, "CreateMjonirNative", out var proc))
                {
                    throw new InvalidOperationException(
                        "Unable to get \"CreateMjonirNative\" export from MjonirNativeLibrary library");
                }
                var d = Marshal.GetDelegateForFunctionPointer<CreateMjonirNativeDelegate>(proc);

                return Initialize(d(), options);
            }
            else
                return Initialize(CreateMjonirNative(), options);
        }

        public void SetupApplicationMenuExporter()
        {
            var exporter = new MjonirNativeMenuExporter(_factory);
        }

        public void SetupApplicationDockMenuExporter()
        {
            _ = new MjonirNativeMenuExporter(_factory, MjonirNativeMenuExporter.MenuTarget.Dock);
        }

        public void SetupApplicationName()
        {
            var app = Application.Current!;

            ApplyApplicationName(app.Name);

            app.PropertyChanged += (_, e) =>
            {
                if (e.Property == Application.NameProperty)
                {
                    ApplyApplicationName(e.GetNewValue<string?>());
                }
            };
        }

        private void ApplyApplicationName(string? name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _factory.MacOptions.SetApplicationTitle(name);
            }
        }

        private MjonirNativePlatform(IMjonirNativeFactory factory)
        {
            _factory = factory;
        }

        class GCHandleDeallocator : NativeCallbackBase, IAvnGCHandleDeallocatorCallback
        {
            public void FreeGCHandle(IntPtr handle)
            {
                GCHandle.FromIntPtr(handle).Free();
            }
        }

        void DoInitialize(MjonirNativePlatformOptions options)
        {
            _options = options;

            var applicationPlatform = new MjonirNativeApplicationPlatform(this);

            var macOpts = MjonirLocator.Current.GetService<MacOSPlatformOptions>() ?? new MacOSPlatformOptions();
            
            if (_factory.MacOptions != null)
                _factory.MacOptions.SetDisableAppDelegate(macOpts.DisableMjonirAppDelegate ? 1 : 0);

            _factory.Initialize(new GCHandleDeallocator(), applicationPlatform, new AvnDispatcher());
            
            if (_factory.MacOptions != null)
            {
                _factory.MacOptions.SetShowInDock(macOpts.ShowInDock ? 1 : 0);
                _factory.MacOptions.SetDisableSetProcessName(macOpts.DisableSetProcessName ? 1 : 0);
            }

            var clipboardImpl = new ClipboardImpl(_factory.CreateClipboard());
            var clipboard = new Clipboard(clipboardImpl);

            Dispatcher.InitializeUIThreadDispatcher(new DispatcherImpl(_factory.CreatePlatformThreadingInterface()));
            MjonirLocator.CurrentMutable
                .Bind<ICursorFactory>().ToConstant(new CursorFactory(_factory.CreateCursorFactory()))
                .Bind<IScreenImpl>().ToConstant(new ScreenImpl(_factory.CreateScreens))
                .Bind<IPlatformIconLoader>().ToSingleton<IconLoader>()
                .Bind<IKeyboardDevice>().ToConstant(KeyboardDevice)
                .Bind<IPlatformSettings>().ToConstant(new NativePlatformSettings(_factory.CreatePlatformSettings()))
                .Bind<IWindowingPlatform>().ToConstant(this)
                .Bind<IClipboardImpl>().ToConstant(clipboardImpl)
                .Bind<IClipboard>().ToConstant(clipboard)
                .Bind<IRenderLoop>().ToConstant(RenderLoop.FromTimer(new ThreadProxyRenderTimer(new MjonirNativeRenderTimer(_factory.CreatePlatformRenderTimer()))))
                .Bind<IMountedVolumeInfoProvider>().ToConstant(new MacOSMountedVolumeInfoProvider())
                .Bind<IPlatformDragSource>().ToConstant(new MjonirNativeDragSource(_factory))
                .Bind<IPlatformLifetimeEventsImpl>().ToConstant(applicationPlatform)
                .Bind<INativeApplicationCommands>().ToConstant(new MacOSNativeMenuCommands(_factory.CreateApplicationCommands()))
                .Bind<IActivatableLifetime>().ToSingleton<MacOSActivatableLifetime>()
                .Bind<IStorageProviderFactory>().ToConstant(new StorageProviderApi(_factory.CreateStorageProvider(), options.AppSandboxEnabled));

            MjonirLocator.CurrentMutable.Bind<PlatformHotkeyConfiguration>().ToConstant(PlatformHotkeyConfiguration.Apple);
            MjonirLocator.CurrentMutable.Bind<KeyGestureFormatInfo>().ToConstant(KeyGestureFormatInfo.Apple);

            foreach (var mode in _options.RenderingMode)
            {
                if (mode == MjonirNativeRenderingMode.OpenGl)
                {
                    try
                    {
                        _platformGraphics = new MjonirNativeGlPlatformGraphics(_factory.ObtainGlDisplay(), _factory);
                        break;
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
                else if (mode == MjonirNativeRenderingMode.Metal)
                {
                    try
                    {
                        var metal = new MetalPlatformGraphics(_factory);
                        metal.CreateContext().Dispose();
                        _platformGraphics = metal;
                        break;
                    }
                    catch
                    {
                        // Ignored
                    }
                }
                else if (mode == MjonirNativeRenderingMode.Software)
                    break;
            }

            if (_platformGraphics != null)
                MjonirLocator.CurrentMutable
                    .Bind<IPlatformGraphics>().ToConstant(_platformGraphics);
            

            Compositor = new Compositor(_platformGraphics, true);
            MjonirLocator.CurrentMutable.Bind<Compositor>().ToConstant(Compositor);

            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        private void OnProcessExit(object? sender, EventArgs e)
        {
            // Self-dispose on exit, ensuring COM objects are properly released before the CLR shuts down.
            Dispose();
        }

        public void Dispose()
        {
            if (Interlocked.CompareExchange(ref _isDisposed, 1, 0) != 0)
                return;

            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
            _factory.Dispose();
        }

        public ITrayIconImpl CreateTrayIcon()
        {
            return new TrayIconImpl(_factory);
        }

        public IWindowImpl CreateWindow()
        {
            return new WindowImpl(_factory, _options ?? new MjonirNativePlatformOptions());
        }

        public IWindowImpl CreateEmbeddableWindow()
        {
            throw new NotImplementedException();
        }
        
        public ITopLevelImpl CreateEmbeddableTopLevel()
        {
            return new EmbeddableTopLevelImpl(_factory);
        }

        public void GetWindowsZOrder(ReadOnlySpan<IWindowImpl> windows, Span<long> zOrder)
        {
            for (var i = 0; i < windows.Length; i++)
            {
                zOrder[i] = (windows[i] as WindowImpl)?.ZOrder?.ToInt64() ?? 0;
            }
        }
    }
}
