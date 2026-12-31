using System;
using System.Threading;
using Mjonir.Controls;
using Mjonir.Threading;
using Xunit;

namespace Mjonir.UnitTests;

[Collection("Scoped Not Parallel")]
public class ScopedTestBase : IDisposable
{
    private readonly IDisposable _scope;

    public ScopedTestBase()
    {
        MjonirLocator.Current = MjonirLocator.CurrentMutable = new MjonirLocator();
        Dispatcher.ResetBeforeUnitTests();
        Control.ResetLoadedQueueForUnitTests();
        _scope = MjonirLocator.EnterScope();
    }
    
    public virtual void Dispose()
    {
        Dispatcher.ResetForUnitTests();
        _scope.Dispose();
    }
}