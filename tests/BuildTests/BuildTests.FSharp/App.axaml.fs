namespace BuildTests

open Mjonir
open Mjonir.Controls.ApplicationLifetimes
open Mjonir.Markup.Xaml

type App() =
    inherit Application()

    override this.Initialize() =
        MjonirXamlLoader.Load(this)

    override this.OnFrameworkInitializationCompleted() =
        match this.ApplicationLifetime with
        | :? IClassicDesktopStyleApplicationLifetime as desktop ->
             desktop.MainWindow <- MainWindow()
        | _ -> ()

        base.OnFrameworkInitializationCompleted()
