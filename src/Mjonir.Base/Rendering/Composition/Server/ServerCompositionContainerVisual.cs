using System;
using System.Numerics;
using Mjonir.Media;
using Mjonir.Platform;

namespace Mjonir.Rendering.Composition.Server
{
    /// <summary>
    /// Server-side counterpart of <see cref="CompositionContainerVisual"/>.
    /// Mostly propagates update and render calls, but is also responsible
    /// for updating adorners in deferred manner
    /// </summary>
    internal partial class ServerCompositionContainerVisual : ServerCompositionVisual
    {
        public new ServerCompositionVisualCollection Children => base.Children!;
    }
}
