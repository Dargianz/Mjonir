using System;
using System.IO;
using Mjonir.Platform.Storage;
using Mjonir.Platform.Storage.FileIO;
using Xunit;

namespace Mjonir.Base.UnitTests;

public class BclStorageProviderTests
{
    [Fact]
    public void Downloads_Folder_Is_In_Home_Directory_On_Linux()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Linux-only");

        var oldHome = Environment.GetEnvironmentVariable("HOME");
        var oldDownloads = Environment.GetEnvironmentVariable("XDG_DOWNLOAD_DIR");
        var home = Directory.CreateTempSubdirectory();

        try
        {
            Environment.SetEnvironmentVariable("HOME", home.FullName);
            Environment.SetEnvironmentVariable("XDG_DOWNLOAD_DIR", null);
            var expected = home.CreateSubdirectory("Downloads");

            var actual = BclStorageProvider.TryGetWellKnownFolderCore(WellKnownFolder.Downloads);

            Assert.Equal(expected.FullName, actual?.FullName);
        }
        finally
        {
            Environment.SetEnvironmentVariable("HOME", oldHome);
            Environment.SetEnvironmentVariable("XDG_DOWNLOAD_DIR", oldDownloads);
            home.Delete(true);
        }
    }
}
