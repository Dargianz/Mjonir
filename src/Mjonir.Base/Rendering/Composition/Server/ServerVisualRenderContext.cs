using System;
using System.Collections.Generic;
using Mjonir.Platform;

namespace Mjonir.Rendering.Composition.Server;

internal class ServerVisualRenderContext
{
    public IDrawingContextImpl Canvas { get; }

    public ServerVisualRenderContext(IDrawingContextImpl canvas)
    {
        Canvas = canvas;
    }
}
