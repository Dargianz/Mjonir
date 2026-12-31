namespace BuildTests

open System
open Mjonir

module Program =

    [<CompiledName "BuildMjonirApp">]
    let buildMjonirApp () =
        AppBuilder
            .Configure<App>()
            .UseSkia()
            .UseWin32()
            .LogToTrace(areas = Array.empty)

    [<EntryPoint; STAThread>]
    let main argv =
        buildMjonirApp().StartWithClassicDesktopLifetime(argv)
