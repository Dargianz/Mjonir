using System;
using System.Threading.Tasks;
using Mjonir.Android.Platform.SkiaPlatform;
using Mjonir.Controls;
using Mjonir.Input;
using Mjonir.Input.Platform;

namespace Mjonir.Android.Platform
{
    internal class AndroidDragSource : IPlatformDragSource
    {
        public Task<DragDropEffects> DoDragDropAsync(PointerPressedEventArgs triggerEvent, IDataTransfer dataTransfer, DragDropEffects allowedEffects)
        {
            var source = triggerEvent.Source as Visual;
            if (TopLevel.GetTopLevel(source)?.PlatformImpl is not TopLevelImpl topLevelImpl)
            {
                throw new InvalidOperationException("TopLevelImpl is null");
            }
            triggerEvent.Pointer.Capture(null);
            return topLevelImpl.DragDrop.StartDragDrop(dataTransfer);
        }
    }
}
