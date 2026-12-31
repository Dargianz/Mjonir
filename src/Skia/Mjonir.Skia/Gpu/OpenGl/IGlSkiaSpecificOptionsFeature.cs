using Mjonir.Metadata;

namespace Mjonir.Skia;
[PrivateApi]
public interface IGlSkiaSpecificOptionsFeature
{
    public bool UseNativeSkiaGrGlInterface { get; }
}