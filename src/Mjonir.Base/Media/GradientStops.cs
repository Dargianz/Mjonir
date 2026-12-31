using System.Collections.Generic;
using Mjonir.Collections;
using Mjonir.Media.Immutable;

namespace Mjonir.Media
{
    /// <summary>
    /// A collection of <see cref="GradientStop"/>s.
    /// </summary>
    public class GradientStops : MjonirList<GradientStop>
    {
        public GradientStops()
        {
            ResetBehavior = ResetBehavior.Remove;
        }

        public IReadOnlyList<ImmutableGradientStop> ToImmutable()
        {
            var count = Count;
            var stops = new ImmutableGradientStop[count];

            for (var i = 0; i < count; i++)
            {
                var currentStop = this[i];

                stops[i] = new ImmutableGradientStop(currentStop.Offset, currentStop.Color);
            }

            return stops;
        }
    }
}
