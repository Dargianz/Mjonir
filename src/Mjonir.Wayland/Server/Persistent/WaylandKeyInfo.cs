using Mjonir.Input;
using Mjonir.Input.Raw;

namespace Mjonir.Wayland.Server.Persistent;

/// <summary>
/// A key resolved against the xkb state on the worker thread.
/// </summary>
internal sealed record WaylandKeyInfo(
    Key Key,
    PhysicalKey PhysicalKey,
    string? KeySymbol,
    string? KeyText,
    string? AlternateKeyText,
    RawInputModifiers? ConsumedModifiers,
    PlatformKeyInfo PlatformKeyInfo);
