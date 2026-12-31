using System.Collections;
using System.Collections.Generic;

namespace Mjonir.Collections
{
    public interface IMjonirDictionary<TKey, TValue>
        : IDictionary<TKey, TValue>,
        IMjonirReadOnlyDictionary<TKey, TValue>,
        IDictionary
        where TKey : notnull
    {
    }
}
