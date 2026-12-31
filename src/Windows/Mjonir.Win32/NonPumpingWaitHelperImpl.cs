using System;
using Mjonir.Utilities;
using Mjonir.Win32.Interop;

namespace Mjonir.Win32;

internal class NonPumpingWaitHelperImpl : NonPumpingLockHelper.IHelperImpl
{
    public static NonPumpingWaitHelperImpl Instance { get; } = new();
    public int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) =>
        UnmanagedMethods.WaitForMultipleObjectsEx(waitHandles.Length, waitHandles, waitAll,
            millisecondsTimeout, false);
}