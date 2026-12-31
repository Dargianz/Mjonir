using Mjonir.Rendering.Composition.Server;
using Mjonir.Rendering.Composition.Transport;

namespace Mjonir.Rendering.Composition;

internal interface ICompositorSerializable
{
    SimpleServerObject? TryGetServer(Compositor c);
    void SerializeChanges(Compositor c, BatchStreamWriter writer);
}