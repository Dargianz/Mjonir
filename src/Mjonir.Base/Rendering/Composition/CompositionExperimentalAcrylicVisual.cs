using Mjonir.Rendering.Composition.Server;

namespace Mjonir.Rendering.Composition;

internal partial class CompositionExperimentalAcrylicVisual
{
    internal CompositionExperimentalAcrylicVisual(Compositor compositor, Visual visual) : base(compositor,
        new ServerCompositionExperimentalAcrylicVisual(compositor.Server, visual), visual)
    {
    }
}