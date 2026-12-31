using Mjonir.Media;
using Mjonir.Platform;
using Mjonir.Rendering;
using Mjonir.Rendering.Composition;
using Mjonir.Threading;
using Moq;

namespace Mjonir.UnitTests
{
    public static class RendererMocks
    {
        internal static Mock<IRenderer> CreateRenderer()
        {
            var renderer = new Mock<IRenderer>();
            renderer.SetupGet(r => r.Diagnostics).Returns(new RendererDiagnostics());
            return renderer;
        }

        public static Compositor CreateDummyCompositor(IRenderTimer? renderTimer = null) =>
            new(RenderLoop.FromTimer(renderTimer ?? new CompositorTestServices.ManualRenderTimer()), null, false,
                new CompositionCommitScheduler(), true, Dispatcher.UIThread);

        class CompositionCommitScheduler : ICompositorScheduler
        {
            public void CommitRequested(Compositor compositor)
            {
                if (MjonirLocator.Current.GetService<IPlatformRenderInterface>() == null)
                    return;
                
                Dispatcher.UIThread.Post(() => compositor.Commit(), DispatcherPriority.AfterRender);
            }
        }
    }
}
