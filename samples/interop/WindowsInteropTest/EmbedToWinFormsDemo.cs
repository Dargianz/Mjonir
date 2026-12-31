using System;
using System.Windows.Forms;
using ControlCatalog;
using MjonirButton = Mjonir.Controls.Button;
using MjonirStackPanel = Mjonir.Controls.StackPanel;
using MjonirTextBox = Mjonir.Controls.TextBox;
using MjonirWindow = Mjonir.Controls.Window;

namespace WindowsInteropTest
{
    public partial class EmbedToWinFormsDemo : Form
    {
        public EmbedToWinFormsDemo()
        {
            InitializeComponent();
            avaloniaHost.Content = new MainView();
        }

        private void OpenWindowButton_Click(object sender, EventArgs e)
        {
            var window = new MjonirWindow
            {
                Width = 300,
                Height = 300,
                Content = new MjonirStackPanel
                {
                    Children =
                    {
                        new MjonirButton { Content = "Button" },
                        new MjonirTextBox { Text = "Text" }
                    }
                }
            };
            window.Show();
        }
    }
}
