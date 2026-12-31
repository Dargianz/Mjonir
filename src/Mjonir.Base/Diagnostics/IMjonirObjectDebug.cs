using System;

namespace Mjonir.Diagnostics
{
    /// <summary>
    /// Provides a debug interface into <see cref="MjonirObject"/>.
    /// </summary>
    internal interface IMjonirObjectDebug
    {
        /// <summary>
        /// Gets the subscriber list for the <see cref="MjonirObject.PropertyChanged"/>
        /// event.
        /// </summary>
        /// <returns>
        /// The subscribers or null if no subscribers.
        /// </returns>
        Delegate[]? GetPropertyChangedSubscribers();
    }
}
