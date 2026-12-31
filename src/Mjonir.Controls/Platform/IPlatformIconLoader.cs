using System.IO;
using Mjonir.Metadata;

namespace Mjonir.Platform
{
    [Unstable, PrivateApi]
    public interface IPlatformIconLoader
    {
        IWindowIconImpl LoadIcon(string fileName);
        IWindowIconImpl LoadIcon(Stream stream);
        IWindowIconImpl LoadIcon(IBitmapImpl bitmap);
    }
}
