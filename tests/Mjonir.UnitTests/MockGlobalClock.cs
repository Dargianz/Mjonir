using System;
using Mjonir.Animation;

namespace Mjonir.UnitTests
{
    internal class MockGlobalClock : ClockBase, IGlobalClock
    {
        public new void Pulse(TimeSpan systemTime) => base.Pulse(systemTime);
    }
}
