using System.Collections.Generic;
using Mjonir.Utilities;

namespace Mjonir.PropertyStore
{
    internal static class MjonirPropertyDictionaryPool<TValue>
    {
        private const int MaxPoolSize = 4;
        private static readonly Stack<MjonirPropertyDictionary<TValue>> _pool = new();

        public static MjonirPropertyDictionary<TValue> Get()
        {
            return _pool.Count == 0 ? new() : _pool.Pop();
        }

        public static void Release(MjonirPropertyDictionary<TValue> dictionary)
        {
            if (_pool.Count < MaxPoolSize)
            {
                dictionary.Clear();
                _pool.Push(dictionary);
            }
        }
    }
}
