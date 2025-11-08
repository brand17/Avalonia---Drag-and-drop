module DragDropExample.MainWindow

open Avalonia.Controls
open Avalonia.Input
open Avalonia.Layout
open Avalonia.Media
open Avalonia

type MainWindow() as this =
    inherit Window()

    let dropArea =
        Border(
            Background = Brushes.LightGray,
            BorderBrush = Brushes.DarkGray,
            BorderThickness = Thickness 2.0,
            CornerRadius = CornerRadius 8.0,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Width = 300.0,
            Height = 200.0,
            Child =
                TextBlock(
                    Text = "Drop items here!",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 16.0
                )
        )

    let draggableItem =
        Border(
            Background = Brushes.SteelBlue,
            BorderBrush = Brushes.DarkBlue,
            BorderThickness = Thickness 1.0,
            CornerRadius = CornerRadius 4.0,
            Width = 100.0,
            Height = 60.0,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = Thickness 20.0,
            Child =
                TextBlock(
                    Text = "Drag me!",
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 12.0
                )
        )

    let statusText =
        TextBlock(Margin = Thickness 10.0, FontSize = 14.0, Text = "Drag the blue box to the gray area!")

    let itemCounter = ref 0

    let isDragging = ref false
    let dragStartPoint = ref (Point(0.0, 0.0))
    // Layer and visual used to show a floating copy while dragging
    let dragLayer = Canvas(IsHitTestVisible = false)
    let dragVisual = ref (None: Border option)
    let dragOffset = ref (Point(0.0, 0.0))

    let SetupDragDrop () =
        // Enable drop on the drop area
        Input.DragDrop.SetAllowDrop(dropArea, true)

        let OnDraggableItemPointerPressed (e: PointerPressedEventArgs) =
            isDragging.Value <- true
            dragStartPoint.Value <- e.GetPosition draggableItem
            // draggableItem.Cursor <- new Cursor(StandardCursorType.SizeAll)
            e.Handled <- true

        let OnDraggableItemPointerMoved (e: PointerEventArgs) =
            if isDragging.Value then
                let currentPosition = e.GetPosition draggableItem

                // Only start drag operation if moved enough distance
                if Point.Distance(currentPosition, dragStartPoint.Value) > 5.0 then
                    // Prepare data for drop
                    let data = DataObject()
                    data.Set("CustomDraggedItem", "DraggableBorderItem")

                    // Create a floating visual (a copy) and show it in the drag layer
                    if dragVisual.Value.IsNone then
                        // compute offset from pointer to element origin
                        dragOffset.Value <- dragStartPoint.Value

                        let visual =
                            Border(
                                Background = draggableItem.Background,
                                BorderBrush = draggableItem.BorderBrush,
                                BorderThickness = draggableItem.BorderThickness,
                                CornerRadius = draggableItem.CornerRadius,
                                Width = draggableItem.Width,
                                Height = draggableItem.Height,
                                Opacity = 0.85,
                                IsHitTestVisible = false,
                                Child =
                                    TextBlock(
                                        Text =
                                            (match draggableItem.Child with
                                             | :? TextBlock as tb -> tb.Text
                                             | _ -> ""),
                                        Foreground = Brushes.White,
                                        HorizontalAlignment = HorizontalAlignment.Center,
                                        VerticalAlignment = VerticalAlignment.Center,
                                        FontSize = 12.0
                                    )
                            )

                        dragVisual.Value <- Some visual
                        dragLayer.Children.Add visual

                        // Position initial
                        let p = e.GetPosition dragLayer
                        Canvas.SetLeft(visual, p.X - dragOffset.Value.X)
                        Canvas.SetTop(visual, p.Y - dragOffset.Value.Y)

                        // Ensure window-level pointer moves update the visual (handler added below)

                        // Initiate native drag and drop while our floating visual remains visible
                        let result =
                            DragDrop.DoDragDrop(e, data, DragDropEffects.Copy ||| DragDropEffects.Move)

                        ()

            e.Handled <- true

        let OnDraggableItemPointerReleased (e: PointerReleasedEventArgs) =
            isDragging.Value <- false
            // draggableItem.Cursor <- new Cursor(StandardCursorType.Arrow)
            e.Handled <- true

        // Make draggable item respond to pointer events for dragging
        draggableItem.PointerPressed.Add OnDraggableItemPointerPressed
        draggableItem.PointerMoved.Add OnDraggableItemPointerMoved
        draggableItem.PointerReleased.Add OnDraggableItemPointerReleased

        // While dragging, update the floating visual's position from the window pointer moved events
        this.PointerMoved.Add(fun (e: PointerEventArgs) ->
            match dragVisual.Value with
            | Some v when isDragging.Value ->
                let p = e.GetPosition dragLayer
                Canvas.SetLeft(v, p.X - dragOffset.Value.X)
                Canvas.SetTop(v, p.Y - dragOffset.Value.Y)
            | _ -> ())

        // Drag enter event - change appearance when dragging over
        dropArea.AddHandler(
            DragDrop.DragEnterEvent,
            fun sender e ->
                if e.Data.Contains "CustomDraggedItem" then
                    dropArea.Background <- Brushes.LightGreen
                    statusText.Text <- "Release to drop the item!"
                    e.Handled <- true
        )

        // Drag leave event - restore appearance when dragging leaves
        dropArea.AddHandler(
            DragDrop.DragLeaveEvent,
            fun sender e ->
                dropArea.Background <- Brushes.LightGray
                statusText.Text <- "Drop the item here!"
                e.Handled <- true
        )

        // Drop event - handle the actual item drop
        dropArea.AddHandler(
            DragDrop.DropEvent,
            fun sender e ->
                dropArea.Background <- Brushes.LightGray

                if e.Data.Contains "CustomDraggedItem" then
                    itemCounter.Value <- itemCounter.Value + 1
                    let itemNumber = itemCounter.Value

                    // Create a visual representation of the dropped item
                    let droppedItem =
                        Border(
                            Background = Brushes.SteelBlue,
                            BorderBrush = Brushes.DarkBlue,
                            BorderThickness = Thickness 1.0,
                            CornerRadius = CornerRadius 4.0,
                            Width = 80.0,
                            Height = 40.0,
                            Margin = Thickness 5.0,
                            Child =
                                TextBlock(
                                    Text = $"Item {itemNumber}",
                                    Foreground = Brushes.White,
                                    HorizontalAlignment = HorizontalAlignment.Center,
                                    VerticalAlignment = VerticalAlignment.Center,
                                    FontSize = 10.0
                                )
                        )

                    // Add to drop area (which should be a container)
                    match dropArea.Child with
                    | :? Panel as panel ->
                        panel.Children.Add droppedItem
                        statusText.Text <- $"Dropped item {itemNumber}!"
                    | _ ->
                        // If drop area only has textblock, create a panel
                        let stackPanel =
                            StackPanel(
                                Orientation = Orientation.Horizontal,
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            )

                        stackPanel.Children.Add droppedItem
                        dropArea.Child <- stackPanel
                        statusText.Text <- $"Dropped item {itemNumber}!"
                else
                    statusText.Text <- "No valid item to drop"

                // Clean up floating visual after drop completes
                match dragVisual.Value with
                | Some v ->
                    dragLayer.Children.Remove v |> ignore
                    dragVisual.Value <- None
                | None -> ()

                isDragging.Value <- false
                draggableItem.Cursor <- new Cursor(StandardCursorType.Arrow)
                e.Handled <- true
        )

        // Drag over event - set appropriate drag effects
        dropArea.AddHandler(
            DragDrop.DragOverEvent,
            fun sender e ->
                if e.Data.Contains("CustomDraggedItem") then
                    e.DragEffects <- DragDropEffects.Copy ||| DragDropEffects.Move
                else
                    e.DragEffects <- DragDropEffects.None

                e.Handled <- true
        )

    do
        this.Title <- "F# Avalonia Element Drag & Drop"
        this.Width <- 600.0
        this.Height <- 500.0

        // Setup drag and drop
        SetupDragDrop()

        // Create layout
        let mainGrid = Grid()
        mainGrid.RowDefinitions.Add(RowDefinition(Height = GridLength.Auto))
        mainGrid.RowDefinitions.Add(RowDefinition(Height = GridLength(1.0, GridUnitType.Star)))

        // Top panel with draggable item
        let topPanel =
            StackPanel(Orientation = Orientation.Horizontal, Margin = Thickness 10.0)

        topPanel.Children.Add draggableItem

        // Bottom panel with drop area
        let bottomPanel =
            StackPanel(
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 20.0
            )

        bottomPanel.Children.Add dropArea
        bottomPanel.Children.Add statusText

        Grid.SetRow(topPanel, 0)
        Grid.SetRow(bottomPanel, 1)

        mainGrid.Children.Add topPanel
        mainGrid.Children.Add bottomPanel
        // Add drag overlay layer on top so floating visuals can follow the pointer
        mainGrid.Children.Add dragLayer
        // Grid.SetRowSpan(dragLayer, 2)

        this.Content <- mainGrid
