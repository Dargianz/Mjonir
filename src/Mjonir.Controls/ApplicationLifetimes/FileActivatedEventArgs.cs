using System.Collections.Generic;
using Mjonir.Platform.Storage;

namespace Mjonir.Controls.ApplicationLifetimes;

public sealed class FileActivatedEventArgs : ActivatedEventArgs
{
    public FileActivatedEventArgs(IReadOnlyList<IStorageItem> files) : base(ActivationKind.File)
    {
        Files = files;
    }

    public IReadOnlyList<IStorageItem> Files { get; }
}
