using System.Threading;
using Mjonir.Threading;

namespace Mjonir.Browser.Interop;

internal static class JsCallbackHelper
{
    // The browser runtime resets SynchronizationContext.Current on the main thread after every thread pool
    // work item, so code entered from JS cannot rely on the context installed at startup. Installs the
    // dispatcher context for the callback when the current thread runs a dispatcher; in MT mode callbacks
    // may arrive on a thread without one.
    public static MjonirSynchronizationContext.RestoreContext EnsureDispatcherContext()
    {
        if (Dispatcher.FromThread(Thread.CurrentThread) is not { } dispatcher)
            return default;
        return MjonirSynchronizationContext.Ensure(dispatcher, DispatcherPriority.Normal);
    }
}
