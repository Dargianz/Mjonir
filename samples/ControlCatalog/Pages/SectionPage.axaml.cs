using System;
using Mjonir.Controls;
using Mjonir.Controls.Primitives;
using ControlCatalog.Models;
using ControlCatalog.ViewModels;

namespace ControlCatalog.Pages
{
    public partial class SectionPage : ContentPage
    {
        public SectionPage(HomeSection homeSection)
        {
            InitializeComponent();

            DataContext = new SectionViewModel(homeSection);
        }

        public SectionPage()
        {
            InitializeComponent();
        }
    }
}
