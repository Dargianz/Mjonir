using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace UnloadableAssemblyLoadContextPlug;

public partial class Window1 : Window
{
    public Window1()
    {
        InitializeComponent();
       DataContext=new Window1ViewModel();
    }
    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
      
        
    }
}
