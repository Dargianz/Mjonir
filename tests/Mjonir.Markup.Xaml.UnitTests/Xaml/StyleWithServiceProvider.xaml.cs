using System;
using Mjonir.Controls;
using Mjonir.Styling;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml;

public class StyleWithServiceProvider : Style
{
    public IServiceProvider? ServiceProvider { get; }

    public StyleWithServiceProvider(IServiceProvider? sp = null)
    {
        ServiceProvider = sp;
        MjonirXamlLoader.Load(sp, this);
    }
}
