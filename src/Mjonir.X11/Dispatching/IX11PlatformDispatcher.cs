using Mjonir.Threading;

namespace Mjonir.X11.Dispatching;

interface IX11PlatformDispatcher : IDispatcherImpl
{
    X11EventDispatcher EventDispatcher { get; }
}