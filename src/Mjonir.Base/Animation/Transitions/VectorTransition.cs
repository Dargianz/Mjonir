using System;
using Mjonir.Animation.Animators;

namespace Mjonir.Animation
{
    /// <summary>
    /// Transition class that handles <see cref="MjonirProperty"/> with <see cref="Vector"/> type.
    /// </summary>  
    public class VectorTransition : Transition<Vector>
    {
        internal override IObservable<Vector> DoTransition(IObservable<double> progress, Vector oldValue, Vector newValue) => 
            AnimatorDrivenTransition<Vector, VectorAnimator>.Transition(Easing, progress, oldValue, newValue);
    }
}
