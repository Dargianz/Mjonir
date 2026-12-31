using System;
using System.Threading.Tasks;
using Mjonir.Input.Raw;
using Mjonir.Platform;
using Mjonir.Platform.Surfaces;
using Mjonir.SourceGenerator;
using Mjonir.Wayland.Server.Persistent;

namespace Mjonir.Wayland;

/// <summary>
/// Result of creating a worker-side wayland surface from the UI thread.
/// Bundles the UI→worker proxy together with whatever extra UI-thread
/// accessors the caller needs to drive the surface.
/// </summary>
/// <typeparam name="T">
/// The concrete proxy subtype (e.g. <see cref="WXdgTopLevelProxy"/>) — all
/// such proxies derive from <see cref="WSurfaceProxy"/>.
/// </typeparam>
/// <remarks>
/// <see cref="GetRenderSurfaces"/> is a callback rather than a snapshot
/// because <c>ITopLevelImpl.Surfaces</c> is queried by the render thread,
/// not the UI thread; routing it through a callback avoids any need for the
/// UI side to cache (or even read) worker-thread state.
/// </remarks>
[DefinitelyNotARecord]
internal sealed partial class WaylandSurfaceCreateResult<T>(
    T Proxy,
    Func<IPlatformRenderSurface[]> GetRenderSurfaces,
    Task<XdgConfigureBatch> BasicInitCompleted)
    where T : WSurfaceProxy;
