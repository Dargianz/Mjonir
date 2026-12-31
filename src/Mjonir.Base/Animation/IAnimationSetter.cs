using Mjonir.Metadata;

namespace Mjonir.Animation
{
    [NotClientImplementable, PrivateApi]
    public interface IAnimationSetter
    {
        MjonirProperty? Property { get; set; }
        object? Value { get; set; }
    }
}
