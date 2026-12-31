using System;
using Mjonir.Metadata;

namespace Mjonir.Animation
{
    internal interface IClock : IObservable<TimeSpan>
    {
        PlayState PlayState { get; set; }
    }
}
