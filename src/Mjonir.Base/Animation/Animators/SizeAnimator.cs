using System;
using Mjonir.Logging;
using Mjonir.Media;

namespace Mjonir.Animation.Animators
{
    /// <summary>
    /// Animator that handles <see cref="Size"/> properties.
    /// </summary>
    internal class SizeAnimator : Animator<Size>
    {
        public override Size Interpolate(double progress, Size oldValue, Size newValue)
        {
            return ((newValue - oldValue) * progress) + oldValue;
        }
    }
}