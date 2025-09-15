namespace CounterApp

open Avalonia
open Avalonia.Controls.ApplicationLifetimes
open Avalonia.Themes.Fluent
open Avalonia.FuncUI.Hosts
open Avalonia.Controls
open Avalonia.FuncUI
open Avalonia.FuncUI.DSL
open Avalonia.Layout

module Main =
    open Avalonia.Media

    let view () =
        let minX, maxX, minY, maxY = 0, 4, 0, 4
        let width = maxX - minX + 1
        let height = maxY - minY + 1

        Component(fun ctx ->
            let state = ctx.useState 0

            DockPanel.create
                [ DockPanel.children
                      [ Grid.create
                            [ Grid.rowDefinitions (String.replicate height "Auto ")
                              Grid.columnDefinitions (String.replicate width "Auto ")
                              Grid.children
                                  [ for y in minY..maxY do
                                        for x in minX..maxX do
                                            let gridX = x - minX
                                            let gridY = y - minY

                                            yield
                                                Border.create
                                                    [ Border.background (
                                                          SolidColorBrush Avalonia.Media.Colors.LightGray
                                                      )
                                                      Border.width 100.0
                                                      Border.height 100.0
                                                      Grid.row gridY
                                                      Grid.column gridX ]
                                                :> Avalonia.FuncUI.Types.IView ] ] ] ])

type MainWindow() =
    inherit HostWindow()

    do
        base.Title <- "Counter Example"
        base.Content <- Main.view ()

type App() =
    inherit Application()

    override this.Initialize() =
        this.Styles.Add(FluentTheme())
        this.RequestedThemeVariant <- Styling.ThemeVariant.Dark

    override this.OnFrameworkInitializationCompleted() =
        match this.ApplicationLifetime with
        | :? IClassicDesktopStyleApplicationLifetime as desktopLifetime -> desktopLifetime.MainWindow <- MainWindow()
        | _ -> ()

module Program =

    [<EntryPoint>]
    let main (args: string[]) =
        AppBuilder.Configure<App>().UsePlatformDetect().UseSkia().StartWithClassicDesktopLifetime(args)
