using System;
using System.Collections.Generic;
using Mjonir.Controls;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Native;

namespace Mjonir
{
    public static class MjonirNativePlatformExtensions
    {
        public static AppBuilder UseMjonirNative(this AppBuilder builder)
        {
            builder
                .UseStandardRuntimePlatformSubsystem()
                .UseWindowingSubsystem(() =>
                {
                    var platform = MjonirNativePlatform.Initialize(
                        MjonirLocator.Current.GetService<MjonirNativePlatformOptions>() ??
                        new MjonirNativePlatformOptions());

                        builder.AfterSetup (x=>
                        {
                            platform.SetupApplicationName();
                            platform.SetupApplicationMenuExporter();
                            platform.SetupApplicationDockMenuExporter();
                        });
                });

            return builder;
        }
    }

    /// <summary>
    /// Represents the rendering mode for platform graphics.
    /// </summary>
    public enum MjonirNativeRenderingMode
    {
        /// <summary>
        /// Mjonir would try to use native OpenGL with GPU rendering.
        /// </summary>
        OpenGl = 1,
        /// <summary>
        /// Mjonir is rendered into a framebuffer.
        /// </summary>
        Software = 2,
        /// <summary>
        /// Mjonir would try to use Metal with GPU rendering.
        /// </summary>
        Metal = 3
    }
    
    /// <summary>
    /// OSX backend options.
    /// </summary>
    public class MjonirNativePlatformOptions
    {
        /// <summary>
        /// Gets or sets Mjonir rendering modes with fallbacks.
        /// The first element in the array has the highest priority.
        /// The default value is: <see cref="MjonirNativeRenderingMode.OpenGl"/>, <see cref="MjonirNativeRenderingMode.Software"/>.
        /// </summary>
        /// <remarks>
        /// If application should work on as wide range of devices as possible,
        /// at least add <see cref="MjonirNativeRenderingMode.Software"/> as a fallback value.
        /// </remarks>
        /// <exception cref="System.InvalidOperationException">Thrown if no values were matched.</exception>
        public IReadOnlyList<MjonirNativeRenderingMode> RenderingMode { get; set; } = new[]
        {
            MjonirNativeRenderingMode.Metal,
            MjonirNativeRenderingMode.OpenGl,
            MjonirNativeRenderingMode.Software
        };

        /// <summary>
        /// Embeds popups to the window when set to true. The default value is false.
        /// </summary>
        public bool OverlayPopups { get; set; }

        /// <summary>
        /// This property should be used in case you want to build Mjonir OSX native part by yourself
        /// and make your Mjonir app run with it. The default value is null.
        /// </summary>
        public string? MjonirNativeLibraryPath { get; set; }

        /// <summary>
        /// If you distribute your app in App Store - it should be with sandbox enabled.
        /// This parameter enables <see cref="Mjonir.Platform.Storage.IStorageItem.SaveBookmarkAsync"/> and related APIs,
        /// as well as wrapping all storage related calls in secure context. The default value is true.
        /// </summary>
        public bool AppSandboxEnabled { get; set; } = true;
    }

    // ReSharper disable once InconsistentNaming
    /// <summary>
    /// OSX front-end options.
    /// </summary>
    public class MacOSPlatformOptions
    {
        /// <summary>
        /// Determines whether to show your application in the dock when it runs. The default value is true.
        /// </summary>
        public bool ShowInDock { get; set; } = true;

        /// <summary>
        /// By default, Mjonir adds items like Quit, Hide to the OSX Application Menu.
        /// You can prevent Mjonir from adding those items to the OSX Application Menu with this property. The default value is false.
        /// </summary>
        public bool DisableDefaultApplicationMenuItems { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether the native macOS menu bar will be enabled for the application.
        /// </summary>
        public bool DisableNativeMenus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the native macOS should set [NSProcessInfo setProcessName] in runtime.
        /// </summary>
        public bool DisableSetProcessName { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether Mjonir can install its own AppDelegate.
        /// Disabling this can be useful in some scenarios like when running as a plugin inside an existing macOS application.
        /// </summary>
        public bool DisableMjonirAppDelegate { get; set; }
    }
}
