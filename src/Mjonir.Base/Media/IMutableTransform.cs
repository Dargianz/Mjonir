using System;
using Mjonir.Metadata;

namespace Mjonir.Media
{
    public interface IMutableTransform : ITransform
    {
        /// <summary>
        /// Raised when the transform changes.
        /// </summary>
        event EventHandler Changed;
    }
}
