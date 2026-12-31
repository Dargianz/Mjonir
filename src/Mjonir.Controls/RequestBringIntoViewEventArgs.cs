using Mjonir.Interactivity;
using Mjonir.VisualTree;

namespace Mjonir.Controls
{
    public class RequestBringIntoViewEventArgs : RoutedEventArgs
    {
        public Visual? TargetObject { get; set; }

        public Rect TargetRect { get; set; }
    }
}
