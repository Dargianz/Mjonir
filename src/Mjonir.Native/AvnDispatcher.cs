using Mjonir.Native.Interop;
using Mjonir.Threading;
using MicroCom.Runtime;

namespace Mjonir.Native;

class AvnDispatcher : NativeCallbackBase, IAvnDispatcher
{
    public void Post(IAvnActionCallback cb)
    {
        var callback = cb.CloneReference();
        Dispatcher.UIThread.Post(() =>
        {
            using (callback)
                callback.Run();
        }, DispatcherPriority.Send);
    }
}
