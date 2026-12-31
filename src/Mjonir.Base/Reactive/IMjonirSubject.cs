using System;

namespace Mjonir.Reactive;

internal interface IMjonirSubject<T> : IObserver<T>, IObservable<T> /*, ISubject<T> */
{

}
