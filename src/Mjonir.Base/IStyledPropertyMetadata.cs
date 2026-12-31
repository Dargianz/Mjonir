using Mjonir.Metadata;

namespace Mjonir
{
    /// <summary>
    /// Untyped interface to <see cref="StyledPropertyMetadata{TValue}"/>
    /// </summary>
    [NotClientImplementable]
    public interface IStyledPropertyMetadata
    {
        /// <summary>
        /// Gets the default value for the property.
        /// </summary>
        object? DefaultValue { get; }
    }
}
