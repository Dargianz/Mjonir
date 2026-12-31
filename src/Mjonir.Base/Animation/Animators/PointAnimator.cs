using System;
using Mjonir.Logging;
using Mjonir.Media;

namespace Mjonir.Animation.Animators
{
    /// <summary>
    /// Animator that handles <see cref="Point"/> properties.
    /// </summary>
    internal class PointAnimator : Animator<Point>
    {
        public override Point Interpolate(double progress, Point oldValue, Point newValue)
        { 
            return ((newValue - oldValue) * progress) + oldValue;
        }
    }
}