using Mjonir.Platform;

namespace Mjonir.Rendering.Composition;

internal interface ICompositionTargetDebugEvents
{
    int RenderedVisuals { get; set; }
    int VisitedVisuals { get; set; }
    void RectInvalidated(LtrbRect rc);
}
