using Mjonir.Media.Immutable;
using Mjonir.Platform;

namespace Mjonir.Rendering.Composition.Server;

internal partial class ServerCompositionSolidColorVisual
{
    protected override void RenderCore(ServerVisualRenderContext context, LtrbRect currentTransformedClip)
    {
        context.Canvas.DrawRectangle(new ImmutableSolidColorBrush(Color), null, new Rect(0, 0, Size.X, Size.Y));
    }
}