using System;

namespace Mjonir.Input
{
    public interface ICloseable
    {
        event EventHandler? Closed;
    }
}
