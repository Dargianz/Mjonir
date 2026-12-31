using System;
using System.Windows.Input;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace SingleProjectSandbox;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    public void ButtonCommand()
    {
        Console.WriteLine("Button pressed");
    }
}
