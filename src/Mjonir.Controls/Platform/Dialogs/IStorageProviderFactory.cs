using Mjonir.Metadata;
using Mjonir.Platform.Storage;

namespace Mjonir.Controls.Platform;

/// <summary>
/// Factory allows to register custom storage provider instead of native implementation.
/// </summary>
[Unstable]
public interface IStorageProviderFactory
{
    IStorageProvider CreateProvider(TopLevel topLevel);
}
