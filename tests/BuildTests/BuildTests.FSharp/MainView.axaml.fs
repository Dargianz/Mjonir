namespace BuildTests

open Mjonir.Controls
open Mjonir.Markup.Xaml

type MainView() as this =
    inherit UserControl()

    do
        this.InitializeComponent()

    member private this.InitializeComponent() =
        MjonirXamlLoader.Load(this)
