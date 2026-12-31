using Mjonir.Fonts.Inter;

namespace Mjonir
{
    public static class AppBuilderExtension
    {
        public static AppBuilder WithInterFont(this AppBuilder appBuilder)
        {
            return appBuilder.ConfigureFonts(fontManager =>
            {
                fontManager.AddFontCollection(new InterFontCollection());
            });
        }
    }
}
