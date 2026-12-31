using System;
using Mjonir.Interactivity;

namespace Mjonir.Input
{
    public class VectorEventArgs : RoutedEventArgs
    {
        public Vector Vector { get; init; }
    }
}
