using System.Collections.Generic;
using Mjonir.Controls;
using Mjonir.Metadata;

namespace Mjonir.Styling
{
    /// <summary>
    /// Defines the interface for styles.
    /// </summary>
    [NotClientImplementable]
    public interface IStyle : IResourceNode
    {
        /// <summary>
        /// Gets a collection of child styles.
        /// </summary>
        IReadOnlyList<IStyle> Children { get; }
    }
}
