using System;
using System.Collections.Generic;
using Mjonir.Metadata;

namespace Mjonir.Platform;

[Unstable, PrivateApi]
public interface IPlatformRenderInterfaceRegion : IDisposable
{
    void AddRect(LtrbPixelRect rect);
    void Reset();
    bool IsEmpty { get; }
    LtrbPixelRect Bounds { get; }
    IList<LtrbPixelRect> Rects { get; }
    bool Intersects(LtrbRect rect);
    bool Contains(Point pt);
}