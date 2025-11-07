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

    let SetupDragDrop () =
        // Enable drop on the drop area
        Input.DragDrop.SetAllowDrop(dropArea, true)

        let OnDraggableItemPointerPressed (e: PointerPressedEventArgs) =
            isDragging.Value <- true
            dragStartPoint.Value <- e.GetPosition draggableItem
            draggableItem.Cursor <- new Cursor(StandardCursorType.SizeAll)
            e.Handled <- true

        let OnDraggableItemPointerMoved (e: PointerEventArgs) =
            if isDragging.Value then
                let currentPosition = e.GetPosition draggableItem

                // Only start drag operation if moved enough distance
                if Point.Distance(currentPosition, dragStartPoint.Value) > 5.0 then
                    let data = DataObject()
                    data.Set("CustomDraggedItem", "DraggableBorderItem")

                    // Initiate drag and drop
                    let result =
                        DragDrop.DoDragDrop(e, data, DragDropEffects.Copy ||| DragDropEffects.Move)

                    // Reset dragging state
                    isDragging.Value <- false
                    draggableItem.Cursor <- new Cursor(StandardCursorType.Arrow)
                    e.Handled <- true

        let OnDraggableItemPointerReleased (e: PointerReleasedEventArgs) =
            isDragging.Value <- false
            draggableItem.Cursor <- new Cursor(StandardCursorType.Arrow)
            e.Handled <- true

        // Make draggable item respond to pointer events for dragging
        draggableItem.PointerPressed.Add OnDraggableItemPointerPressed
        draggableItem.PointerMoved.Add OnDraggableItemPointerMoved
        draggableItem.PointerReleased.Add OnDraggableItemPointerReleased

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

        this.Content <- mainGrid
