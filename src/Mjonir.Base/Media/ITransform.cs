using System.ComponentModel;
using Mjonir.Metadata;

namespace Mjonir.Media
{
    [TypeConverter(typeof(TransformConverter))]
    [NotClientImplementable]
    public interface ITransform
    {
        Matrix Value { get; }
    }
}
