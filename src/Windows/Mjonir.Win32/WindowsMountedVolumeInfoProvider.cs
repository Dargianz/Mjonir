using System;
using System.Collections.ObjectModel;
using Mjonir.Controls.Platform;

namespace Mjonir.Win32
{
    internal class WindowsMountedVolumeInfoProvider : IMountedVolumeInfoProvider
    {
        public IDisposable Listen(ObservableCollection<MountedVolumeInfo> mountedDrives)
        {
            return new WindowsMountedVolumeInfoListener(mountedDrives);
        }
    }
}
