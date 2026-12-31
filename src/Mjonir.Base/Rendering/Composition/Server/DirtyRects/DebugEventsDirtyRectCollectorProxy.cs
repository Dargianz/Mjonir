using Mjonir.Platform;

namespace Mjonir.Rendering.Composition.Server;

internal class DebugEventsDirtyRectCollectorProxy(IDirtyRectCollector inner, ICompositionTargetDebugEvents events)
    : IDirtyRectCollector
{
    public void AddRect(LtrbRect rect)
    {
        inner.AddRect(rect);
        events.RectInvalidated(rect);
    }

    public DirtyRectWorkingSet GetWorkingSet() => inner.GetWorkingSet();
}