using System;
using Mjonir.Media.Fonts;

namespace Mjonir.Fonts.Inter
{
    public sealed class InterFontCollection : EmbeddedFontCollection
    {
        public InterFontCollection() : base(
            new Uri("fonts:Inter", UriKind.Absolute), 
            new Uri("avares://Mjonir.Fonts.Inter/Assets", UriKind.Absolute))
        {
        }
    }
}
