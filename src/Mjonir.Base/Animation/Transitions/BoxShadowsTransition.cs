using System;
using Mjonir.Animation.Animators;
using Mjonir.Media;

namespace Mjonir.Animation
{
    /// <summary>
    /// Transition class that handles <see cref="MjonirProperty"/> with <see cref="BoxShadows"/> type.
    /// </summary>  
    public class BoxShadowsTransition : Transition<BoxShadows>
    {
        internal override IObservable<BoxShadows> DoTransition(IObservable<double> progress, BoxShadows oldValue,
            BoxShadows newValue) =>
            AnimatorDrivenTransition<BoxShadows, BoxShadowsAnimator>.Transition(Easing, progress, oldValue, newValue);
    }
}
