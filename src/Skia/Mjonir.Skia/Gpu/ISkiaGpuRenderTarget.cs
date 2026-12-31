using System;
using Mjonir.Metadata;
using Mjonir.Platform;

namespace Mjonir.Skia
{
    /// <summary>
    /// Custom Skia render target.
    /// </summary>
    public interface ISkiaGpuRenderTarget : IDisposable
    {
        [PrivateApi]
        RenderTargetProperties Properties => default;

        /// <summary>
        /// Start rendering to this render target.
        /// </summary>
        /// <param name="sceneInfo">Information about the scene that will be rendered.</param>
        /// <returns>A render session instance.</returns>
        ISkiaGpuRenderSession BeginRenderingSession(IRenderTarget.RenderTargetSceneInfo sceneInfo);
        
        PlatformRenderTargetState State => PlatformRenderTargetState.Ready;
    }
}
