using System;
using Mjonir.Interactivity;

namespace Mjonir.Input
{
    /// <summary>
    /// 
    /// </summary>
    internal interface IClickableControl
    {
        event EventHandler<RoutedEventArgs> Click;
        void RaiseClick();
        /// <summary>
        /// Gets a value indicating whether this control and all its parents are enabled.
        /// </summary>
        bool IsEffectivelyEnabled { get; }
    }
}
