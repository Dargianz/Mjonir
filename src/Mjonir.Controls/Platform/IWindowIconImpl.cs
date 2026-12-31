using System.IO;
using Mjonir.Metadata;

namespace Mjonir.Platform
{
    [Unstable]
    public interface IWindowIconImpl
    {
        void Save(Stream outputStream);
    }
}
