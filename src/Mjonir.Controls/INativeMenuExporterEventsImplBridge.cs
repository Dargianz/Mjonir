using Mjonir.Metadata;

namespace Mjonir.Controls
{
    [PrivateApi]
    public interface INativeMenuExporterEventsImplBridge
    {
        void RaiseNeedsUpdate ();
        void RaiseOpening();
        void RaiseClosed();
    }
}
