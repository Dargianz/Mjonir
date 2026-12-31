using Mjonir.Media;
using Mjonir.Metadata;

namespace Mjonir.Platform
{
    [PrivateApi]
    public interface IDrawingContextWithAcrylicLikeSupport
    {
        void DrawRectangle(IExperimentalAcrylicMaterial material, RoundedRect rect);
    }
}
