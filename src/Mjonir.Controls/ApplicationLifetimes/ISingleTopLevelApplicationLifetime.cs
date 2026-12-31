using System.ComponentModel;
using Mjonir.Metadata;

namespace Mjonir.Controls.ApplicationLifetimes;

/// <summary>
/// Used in our internal projects. Until we figure out way to add this information to the public API. 
/// </summary>
[NotClientImplementable]
[PrivateApi]
[EditorBrowsable(EditorBrowsableState.Never)]
public interface ISingleTopLevelApplicationLifetime : IApplicationLifetime
{
    TopLevel? TopLevel { get; }
}
