using System;
using System.Collections.Generic;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;
using Mjonir.Styling;

namespace Mjonir.Themes.Simple;

public class SimpleTheme : Styles
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SimpleTheme"/> class.
    /// </summary>
    /// <param name="sp">The parent's service provider.</param>
    public SimpleTheme(IServiceProvider? sp = null)
    {
        MjonirXamlLoader.Load(sp, this);
    }
}
