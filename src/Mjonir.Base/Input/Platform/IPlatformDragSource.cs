using System.Threading.Tasks;
using Mjonir.Metadata;

namespace Mjonir.Input.Platform
{
    [PrivateApi]
    public interface IPlatformDragSource
    {
        Task<DragDropEffects> DoDragDropAsync(
            PointerPressedEventArgs triggerEvent,
            IDataTransfer dataTransfer,
            DragDropEffects allowedEffects);
    }
}
