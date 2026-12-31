using System;
using Mjonir;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;
using Mjonir.Rendering;
using GpuInterop.D3DDemo;
using GpuInterop.VulkanDemo;

namespace GpuInterop
{
    public class MainWindow : Window
    {
        public MainWindow() : this(DemoType.Vulkan)
        {
        }

        public MainWindow(DemoType demoType)
        {
            InitializeComponent();

            Title = demoType.ToString();

            Content = new GpuDemo
            {
                Demo = demoType switch
                {
                    DemoType.Vulkan => new VulkanDemoControl(),
                    DemoType.D3D11 => new D3D11DemoControl(),
                    DemoType.VulkanDmaBuf => new VulkanDmaBufDemoControl(),
                    var unknown => throw new InvalidOperationException($"Unknown demo type {unknown}")
                }
            };

            RendererDiagnostics.DebugOverlays = RendererDebugOverlays.Fps;
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
