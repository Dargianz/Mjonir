using System;
using Mjonir.Platform;
using Mjonir.Rendering;
using Mjonir.Rendering.Composition;

namespace Mjonir.Browser.Rendering;

internal static class BrowserSharedRenderLoop
{
    private static BrowserRenderTimer? s_browserUiRenderTimer;
    public static BrowserRenderTimer RenderTimer => s_browserUiRenderTimer ??= new BrowserRenderTimer(false);
    public static Lazy<IRenderLoop> RenderLoop = new(() => Mjonir.Rendering.RenderLoop.FromTimer(RenderTimer), true);
}
