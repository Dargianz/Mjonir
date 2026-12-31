using System.IO;
using Mjonir.Media.Imaging;
using Mjonir.Platform;

namespace Mjonir.Controls
{
    /// <summary>
    /// Represents an icon for a window.
    /// </summary>
    public class WindowIcon
    {
        public WindowIcon(Bitmap bitmap)
        {
            PlatformImpl = MjonirLocator.Current.GetRequiredService<IPlatformIconLoader>().LoadIcon(bitmap.PlatformImpl.Item);
        }

        public WindowIcon(string fileName)
        {
            PlatformImpl = MjonirLocator.Current.GetRequiredService<IPlatformIconLoader>().LoadIcon(fileName);
        }

        public WindowIcon(Stream stream)
        {
            PlatformImpl = MjonirLocator.Current.GetRequiredService<IPlatformIconLoader>().LoadIcon(stream);
        }

        internal IWindowIconImpl PlatformImpl { get; }

        public void Save(Stream stream) => PlatformImpl.Save(stream);
    }
}
