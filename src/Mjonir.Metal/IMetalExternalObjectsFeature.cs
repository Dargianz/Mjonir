using System;
using System.Collections.Generic;
using Mjonir.Metadata;
using Mjonir.Platform;
using Mjonir.Rendering.Composition;

namespace Mjonir.Metal;

[PrivateApi]
public interface IMetalExternalObjectsFeature
{
    IReadOnlyList<string> SupportedImageHandleTypes { get; }
    IReadOnlyList<string> SupportedSemaphoreTypes { get; }
    byte[]? DeviceLuid { get; }
    CompositionGpuImportedImageSynchronizationCapabilities GetSynchronizationCapabilities(string imageHandleType);
    IMetalExternalTexture ImportImage(IPlatformHandle handle, PlatformGraphicsExternalImageProperties properties);
    IMetalSharedEvent ImportSharedEvent(IPlatformHandle handle);

    void SubmitWait(IMetalSharedEvent @event, ulong waitForValue);
    void SubmitSignal(IMetalSharedEvent @event, ulong signalValue);
}

[PrivateApi]
public interface IMetalExternalTexture : IDisposable
{
    int Width { get; }
    int Height { get; }
    int Samples { get; }
    IntPtr Handle { get; }
}

[PrivateApi]
public interface IMetalSharedEvent : IDisposable
{
    IntPtr Handle { get; }
}
