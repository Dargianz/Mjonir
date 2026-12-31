using System;
using Mjonir;
using Mjonir.Logging;
using Mjonir.Vulkan;

namespace GpuInterop
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var demoType = (OperatingSystem.IsWindows() && args.AsSpan().Contains("--d3d")) ? DemoType.D3D11
                : args.AsSpan().Contains("--dmabuf") ? DemoType.VulkanDmaBuf
                : DemoType.Vulkan;
            BuildMjonirAppCore(demoType).StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildMjonirApp() => BuildMjonirAppCore(DemoType.Vulkan);

        private static AppBuilder BuildMjonirAppCore(DemoType demoType) =>
            AppBuilder
                .Configure(() => new App { DemoType = demoType })
                .UsePlatformDetect()
                .With(new Win32PlatformOptions
                {
                    RenderingMode = [demoType == DemoType.D3D11 ? Win32RenderingMode.AngleEgl : Win32RenderingMode.Vulkan]
                })
                .With(new X11PlatformOptions
                {
                    // The dma-buf demo imports its rendered frames through the EGL/OpenGL
                    // compositor (EglExternalObjectsFeature), so it requires an EGL backend.
                    RenderingMode = [demoType == DemoType.VulkanDmaBuf ? X11RenderingMode.Egl : X11RenderingMode.Vulkan]
                })
                .With(new VulkanOptions
                {
                    VulkanInstanceCreationOptions = new VulkanInstanceCreationOptions
                    {
                        UseDebug = true
                    }
                })
#if DEBUG
                .WithDeveloperTools()
#endif
                .LogToTrace(LogEventLevel.Debug, "Vulkan");
    }
}
