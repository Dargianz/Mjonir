using System;
using Mjonir.Animation.Animators;
using Mjonir.Media;

namespace Mjonir.Animation
{
    /// <summary>
    /// Transition class that handles <see cref="MjonirProperty"/> with <see cref="Color"/> type.
    /// </summary>
    public class ColorTransition : Transition<Color>
    {
        internal override IObservable<Color> DoTransition(IObservable<double> progress, Color oldValue, Color newValue)
            => AnimatorDrivenTransition<Color, ColorAnimator>.Transition(Easing, progress, oldValue, newValue);
    }
}
