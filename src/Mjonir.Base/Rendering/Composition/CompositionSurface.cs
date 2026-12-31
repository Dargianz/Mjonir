using Mjonir.Rendering.Composition.Server;

namespace Mjonir.Rendering.Composition;

public class CompositionSurface : CompositionObject
{
    internal CompositionSurface(Compositor compositor, ServerObject server) : base(compositor, server)
    {
    }
}