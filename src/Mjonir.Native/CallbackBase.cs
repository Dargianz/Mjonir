using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using Mjonir.MicroCom;
using Mjonir.Platform;
using Mjonir.Threading;
using MicroCom.Runtime;

namespace Mjonir.Native
{
    internal abstract class NativeCallbackBase : CallbackBase, IMicroComExceptionCallback
    {
        public void RaiseException(Exception e)
        {
            if(Dispatcher.FromThread(Thread.CurrentThread) is { PlatformImpl: DispatcherImpl dispatcherImpl })
            {
                dispatcherImpl.PropagateCallbackException(ExceptionDispatchInfo.Capture(e));
            }
        }
    }
}
