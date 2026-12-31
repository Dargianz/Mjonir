using System.Runtime.InteropServices;
using Mjonir.Controls;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml;

public class XamlIlClassWithDllImport : UserControl
{
    public XamlIlClassWithDllImport()
        => MjonirXamlLoader.Load(this);

    [DllImport("libdoesnotexist")]
    private static extern int Add(int a, int b);
}
