using Mjonir.SourceGenerator;
using Mjonir.Threading;
using Mjonir.Wayland.Server;

namespace Mjonir.Wayland.Screens;

/// <summary>
/// Worker → UI sink delivering a full <see cref="WaylandOutputsSnapshot"/>
/// whenever the compositor adds, removes, or finishes updating an output.
/// Implemented on the UI thread by <see cref="SnapshotScreensImpl"/>; the
/// worker holds the generated <c>WaylandOutputsSinkProxy</c> which marshals
/// every call onto the UI dispatcher.
/// </summary>
[GenerateCrossThreadProxy(
    typeof(DispatcherPriority),
    "default",
    GeneratedClassName = "WaylandOutputsSinkProxy")]
internal interface IWaylandOutputsSink
{
    void OnOutputsChanged(WaylandOutputsSnapshot snapshot);
}
