using System;

namespace Mjonir.Media.Fonts
{
    internal class EmptySystemFontCollection : FontCollectionBase
    {
        public override Uri Key => FontManager.SystemFontsKey;
    }
}
