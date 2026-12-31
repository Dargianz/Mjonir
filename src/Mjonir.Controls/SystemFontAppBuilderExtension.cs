using System;
using Mjonir.Media.Fonts;

namespace Mjonir
{
    public static class SystemFontAppBuilderExtension
    {
        public static AppBuilder WithSystemFontSource(this AppBuilder appBuilder, Uri fontSource)
        {
            return appBuilder.ConfigureFonts(fontManager =>
            {
                if(fontManager.SystemFonts is SystemFontCollection systemFontCollection)
                {
                    systemFontCollection.TryAddFontSource(fontSource);
                }
            });
        }
    }
}
