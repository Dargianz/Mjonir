using Mjonir.Wayland.Server.Interop;
using Mjonir.Wayland.Server.Transient;

namespace Mjonir.Wayland.Server.Persistent;

interface IPersistentWaylandObject
{
    void OnConnected(WaylandConnection connection, WaylandGlobals globals);
    void OnDisconnected();
}