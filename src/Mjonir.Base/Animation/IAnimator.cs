using System;
using System.Collections.Generic;
using Mjonir.Metadata;

namespace Mjonir.Animation
{
    /// <summary>
    /// Interface for Animator objects
    /// </summary>
    internal interface IAnimator : IList<AnimatorKeyFrame>
    {
        /// <summary>
        /// The target property.
        /// </summary>
        MjonirProperty? Property { get; set; }

        /// <summary>
        /// Applies the current KeyFrame group to the specified control.
        /// </summary>
        IDisposable? Apply(Animation animation, Animatable control, IClock? clock,
            IObservable<bool> match, Action? onComplete, bool shouldPauseOnInvisible);
    }
}
