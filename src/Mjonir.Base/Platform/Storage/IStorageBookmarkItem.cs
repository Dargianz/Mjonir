using System.IO;
using System.Threading.Tasks;
using Mjonir.Metadata;

namespace Mjonir.Platform.Storage;

internal interface IStorageItemWithFileSystemInfo : IStorageItem
{
    FileSystemInfo FileSystemInfo { get; }
}

[NotClientImplementable]
public interface IStorageBookmarkItem : IStorageItem
{
    Task ReleaseBookmarkAsync();
}

[NotClientImplementable]
public interface IStorageBookmarkFile : IStorageFile, IStorageBookmarkItem
{
}

[NotClientImplementable]
public interface IStorageBookmarkFolder : IStorageFolder, IStorageBookmarkItem
{
}
