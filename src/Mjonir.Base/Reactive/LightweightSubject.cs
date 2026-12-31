using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Mjonir.Threading;

namespace Mjonir.Reactive;

internal class LightweightSubject<T> : LightweightObservableBase<T>, IMjonirSubject<T>
{
    public void OnCompleted()
    {
        PublishCompleted();
    }

    public void OnError(Exception error)
    {
        PublishError(error);
    }

    public void OnNext(T value)
    {
        PublishNext(value);
    }

    protected override void Initialize() { }

    protected override void Deinitialize() { }
}
