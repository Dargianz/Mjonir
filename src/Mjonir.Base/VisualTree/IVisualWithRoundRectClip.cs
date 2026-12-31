using System;
using System.ComponentModel;

namespace Mjonir.VisualTree
{
    internal interface IVisualWithRoundRectClip
    {
        /// <summary>
        /// Gets a value indicating the corner radius of control's clip bounds
        /// </summary>
        CornerRadius ClipToBoundsRadius { get; }
    }
}
