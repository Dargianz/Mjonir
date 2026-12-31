using System;
using System.Diagnostics.Tracing;
using System.Linq;
using Mjonir.OpenGL;
using Mjonir.Platform;
using Mjonir.Vulkan;
using Mjonir.Win32.DComposition;
using Mjonir.Win32.DirectX;
using Mjonir.Win32.OpenGl;
using Mjonir.Win32.OpenGl.Angle;
using Mjonir.Win32.Vulkan;
using Mjonir.Win32.WinRT.Composition;

namespace Mjonir.Win32;

static class Win32GlManager
{
    public static IPlatformGraphics? Initialize()
    {
        var gl = InitializeCore();

        if (gl is not null)
        {
            MjonirLocator.CurrentMutable.Bind<IPlatformGraphics>().ToConstant(gl);
        }
        if (gl is IPlatformGraphicsOpenGlContextFactory openGlFactory)
        {
            MjonirLocator.CurrentMutable.Bind<IPlatformGraphicsOpenGlContextFactory>().ToConstant(openGlFactory);
        }

        return gl;
    }
        
    private static IPlatformGraphics? InitializeCore()
    {
        var opts = MjonirLocator.Current.GetService<Win32PlatformOptions>() ?? new Win32PlatformOptions();
        if (opts.RenderingMode is null || !opts.RenderingMode.Any())
        {
            throw new InvalidOperationException($"{nameof(Win32PlatformOptions)}.{nameof(Win32PlatformOptions.RenderingMode)} must not be empty or null");
        }

        foreach (var renderingMode in opts.RenderingMode)
        {
            if (renderingMode == Win32RenderingMode.Software)
            {
                return null;
            }
                
            if (renderingMode == Win32RenderingMode.AngleEgl)
            {
                var egl = AngleWin32PlatformGraphicsFactory.TryCreate(MjonirLocator.Current.GetService<AngleOptions>() ?? new());

                if (egl is D3D11AngleWin32PlatformGraphics)
                {
                    TryRegisterComposition(opts);
                    return egl;
                }
            }

            if (renderingMode == Win32RenderingMode.Wgl)
            {
                if (WglPlatformOpenGlInterface.TryCreate() is { } wgl)
                {
                    return wgl;
                }
            }

            if (renderingMode == Win32RenderingMode.Vulkan)
            {
                var vulkan = VulkanSupport.TryInitialize(MjonirLocator.Current.GetService<VulkanOptions>() ?? new());
                if (vulkan != null)
                    return vulkan;
            }
        }

        throw new InvalidOperationException($"{nameof(Win32PlatformOptions)}.{nameof(Win32PlatformOptions.RenderingMode)} has a value of \"{string.Join(", ", opts.RenderingMode)}\", but no options were applied.");
    }

    private static void TryRegisterComposition(Win32PlatformOptions opts)
    {
        if (opts.CompositionMode is null || !opts.CompositionMode.Any())
        {
            throw new InvalidOperationException($"{nameof(Win32PlatformOptions)}.{nameof(Win32PlatformOptions.CompositionMode)} must not be empty or null");
        }

        foreach (var compositionMode in opts.CompositionMode)
        {
            if (compositionMode == Win32CompositionMode.RedirectionSurface)
            {
                return;
            }

            if (compositionMode == Win32CompositionMode.WinUIComposition
                && WinUiCompositorConnection.IsSupported()
                && WinUiCompositorConnection.TryCreateAndRegister())
            {
                return;
            }

            if (compositionMode == Win32CompositionMode.DirectComposition
                && DirectCompositionConnection.IsSupported()
                && DirectCompositionConnection.TryCreateAndRegister())
            {
                return;
            }

            if (compositionMode == Win32CompositionMode.LowLatencyDxgiSwapChain
                && DxgiConnection.TryCreateAndRegister())
            {
                return;
            }
        }
            
        throw new InvalidOperationException($"{nameof(Win32PlatformOptions)}.{nameof(Win32PlatformOptions.CompositionMode)} has a value of \"{string.Join(", ", opts.CompositionMode)}\", but no options were applied.");
    }
}
