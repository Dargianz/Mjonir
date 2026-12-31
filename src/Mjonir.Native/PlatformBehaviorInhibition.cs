using System.Threading.Tasks;
using Mjonir.Native.Interop;
using Mjonir.Platform;

namespace Mjonir.Native
{
    internal class PlatformBehaviorInhibition : IPlatformBehaviorInhibition
    {
        readonly IAvnPlatformBehaviorInhibition _native;

        internal PlatformBehaviorInhibition(IAvnPlatformBehaviorInhibition native)
            => _native = native;

        public Task SetInhibitAppSleep(bool inhibitAppSleep, string reason)
        {
            _native.SetInhibitAppSleep(inhibitAppSleep ? 1 : 0, reason);
            return Task.CompletedTask;
        }
    }
}
