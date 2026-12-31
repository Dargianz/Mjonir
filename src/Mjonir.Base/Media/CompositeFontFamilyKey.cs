using System;
using System.Collections.Generic;
using Mjonir.Media.Fonts;

namespace Mjonir.Media
{
    internal class CompositeFontFamilyKey : FontFamilyKey
    {
        public CompositeFontFamilyKey(Uri source, FontFamilyKey[] keys) : base(source, null)
        {
            Keys = keys;
        }

        public IReadOnlyList<FontFamilyKey> Keys { get; }
    }
}
