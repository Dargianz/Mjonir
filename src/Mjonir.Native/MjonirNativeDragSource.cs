using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Mjonir.Controls;
using Mjonir.Input;
using Mjonir.Input.Platform;
using Mjonir.Native.Interop;

namespace Mjonir.Native
{
    class MjonirNativeDragSource : IPlatformDragSource
    {
        private readonly IMjonirNativeFactory _factory;

        public MjonirNativeDragSource(IMjonirNativeFactory factory)
        {
            _factory = factory;
        }

        class DndCallback : NativeCallbackBase, IAvnDndResultCallback
        {
            private TaskCompletionSource<DragDropEffects>? _tcs;

            public DndCallback(TaskCompletionSource<DragDropEffects> tcs)
            {
                _tcs = tcs;
            }
            public void OnDragAndDropComplete(AvnDragDropEffects effect)
            {
                _tcs?.TrySetResult((DragDropEffects)effect);
                _tcs = null;
            }
        }

        public Task<DragDropEffects> DoDragDropAsync(
            PointerPressedEventArgs triggerEvent,
            IDataTransfer dataTransfer,
            DragDropEffects allowedEffects)
        {
            // Sanity check
            var tl = TopLevel.GetTopLevel(triggerEvent.Source as Visual);
            var view = tl?.PlatformImpl as TopLevelImpl;
            if (view == null)
                throw new ArgumentException();

            triggerEvent.Pointer.Capture(null);
            
            var tcs = new TaskCompletionSource<DragDropEffects>();

            using (var cb = new DndCallback(tcs))
            {
                var dataSource = new DataTransferToAvnClipboardDataSourceWrapper(dataTransfer);

                view.BeginDraggingSession((AvnDragDropEffects)allowedEffects,
                    triggerEvent.GetPosition(tl).ToAvnPoint(), dataSource, cb,
                    GCHandle.ToIntPtr(GCHandle.Alloc(dataTransfer)));
            }

            return tcs.Task;
        }
    }
}
