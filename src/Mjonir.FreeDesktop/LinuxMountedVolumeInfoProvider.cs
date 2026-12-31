using System;
using System.Collections.ObjectModel;

using Mjonir.Controls.Platform;

namespace Mjonir.FreeDesktop
{
    internal class LinuxMountedVolumeInfoProvider : IMountedVolumeInfoProvider
    {
        public IDisposable Listen(ObservableCollection<MountedVolumeInfo> mountedDrives)
        {
            return new LinuxMountedVolumeInfoListener(ref mountedDrives);
        }
    }
}
