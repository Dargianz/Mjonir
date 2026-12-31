namespace BuildTests

open Mjonir.Controls
open Mjonir.Markup.Xaml

type MainWindow() as this =
    inherit Window()

    do this.InitializeComponent()

    member private this.InitializeComponent() =
        MjonirXamlLoader.Load(this)
