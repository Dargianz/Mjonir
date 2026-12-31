using System;
using Mjonir.Animation.Animators;

namespace Mjonir.Animation
{
    /// <summary>
    /// Transition class that handles <see cref="MjonirProperty"/> with <see cref="CornerRadius"/> type.
    /// </summary>  
    public class CornerRadiusTransition : Transition<CornerRadius>
    {
        internal override IObservable<CornerRadius> DoTransition(IObservable<double> progress, CornerRadius oldValue,
            CornerRadius newValue) =>
            AnimatorDrivenTransition<CornerRadius, CornerRadiusAnimator>.Transition(Easing, progress, oldValue,
                newValue);
    }
}
