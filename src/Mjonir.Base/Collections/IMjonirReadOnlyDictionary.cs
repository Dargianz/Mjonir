using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Mjonir.Collections
{
    public interface IMjonirReadOnlyDictionary<TKey, TValue>
        : IReadOnlyDictionary<TKey, TValue>,
        INotifyCollectionChanged,
        INotifyPropertyChanged
        where TKey : notnull
    {
    }
}
