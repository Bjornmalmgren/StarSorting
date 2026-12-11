using Godot;
using System;

public partial class Notes : CanvasLayer
{
    [ExportGroup("UI References")]
    [Export] 
    private Control noteRootControl;
    [Export] 
    private ColorRect backgroundDimmer;
    [Export] 
    private Control storedBookContainer;
    [Export] 
    private Container bookButtonContainer;

    [ExportGroup("Drawing Setup")]
    [Export] 
    private SubViewport drawingViewport;
    [Export]
    private Button eraseButton;
    [Export]
    private Button drawButton;
    [Export] 
    private Node2D strokeContainer;
    [Export] 
    private Color inkColor = new Color(0.15f, 0.1f, 0.08f);
    [Export] 
    private float brushSize = 4.0f;

    [ExportGroup("Window Settings")]
    [Export] 
    private Vector2 windowSize = new Vector2(420, 560);
    [Export] 
    private float minVisibleMargin = 80f;// prevents the entire paper being moves off screen.


    private NoteData noteData;
    private WorkTable currentWorkTable;
    private bool isDragging;
    private Vector2 dragOffset;
    private bool isStarmapWindow = false;
    private Line2D currentStroke;
    private bool isDrawing = false;

    public override void _Ready()
    {
        if (noteRootControl != null)
        {
            noteRootControl.GuiInput += OnNoteGuiInput;
        }
    }

    public override void _ExitTree()
    {
        if (currentWorkTable != null)
        {
            currentWorkTable.BooksChanged -= RefreshBookButtons;
        }
    }
    public void Initialize(NoteData data, WorkTable table = null)
    {
        noteData = data;
        currentWorkTable = table;
   
        if (currentWorkTable != null)
        {
            currentWorkTable.BooksChanged += RefreshBookButtons;
            RefreshBookButtons();
            foreach (Book book in currentWorkTable.PlacedBooks)
            {
                book.Data.LeftAtPage = 1;
                ToggleBook(book);

            }
        }
   
        RebuildStrokesFromData();
        
    }
    
    public void OnErasePressed()
    {
        noteData.Strokes.Clear();
        currentStroke = null;
        RebuildStrokesFromData();
    }
    
    public void SwitchDrawMode()
    {
        foreach (Book book in currentWorkTable.PlacedBooks)
        {

            if (isDrawing)
            {
                isDrawing = false;
                book.activeBookUI.Layer = 20;
            }
            else if (!isDrawing)
            {
                isDrawing = true;
                book.activeBookUI.Layer = 10;
            }

        }
    }
   
    public void SetWindowMode(bool starmapMode, int layerIndex = 10)
    {
        isStarmapWindow = starmapMode;
        Layer = layerIndex;
        if (backgroundDimmer != null)
        {
            backgroundDimmer.Visible = !starmapMode;
        }
        if (noteRootControl == null)
        {
            return;
        }
        if (storedBookContainer != null)
        {
            storedBookContainer.Visible = !starmapMode;
        }
        if(eraseButton != null)
        {
            eraseButton.Visible = !starmapMode;
        }
        if (drawButton != null)
        {
            drawButton.Visible = !starmapMode;
        }
        if (isStarmapWindow)
        {

            noteRootControl.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
            noteRootControl.Size = windowSize;


            Vector2 viewportSize = noteRootControl.GetViewportRect().Size;
            float offset = (float)GD.RandRange(-45.0, 45.0);
            noteRootControl.Position = (viewportSize - windowSize) * 0.5f + new Vector2(offset, offset);
        }
        else
        {

            noteRootControl.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        }
    }
    private void RebuildStrokesFromData()
    {
        if (strokeContainer == null || noteData == null)
        {
            return;
        }

        foreach (Node child in strokeContainer.GetChildren())
        {
            child.QueueFree();
        }

        foreach (Vector2[] points in noteData.Strokes)
        {
            Line2D line = CreateStrokeLine();
            line.Points = points;
            strokeContainer.AddChild(line);
        }
    }
    private Line2D CreateStrokeLine()
    {
        return new Line2D
        {
            Width = brushSize,
            DefaultColor = inkColor,
            BeginCapMode = Line2D.LineCapMode.Round,
            EndCapMode = Line2D.LineCapMode.Round,
            JointMode = Line2D.LineJointMode.Round
        };
    }
    private void RefreshBookButtons()
    {
        if (bookButtonContainer == null || currentWorkTable == null)
        {
            return;
        }

        foreach (Node child in bookButtonContainer.GetChildren())
        {
            child.QueueFree();
        }

        foreach (Book book in currentWorkTable.PlacedBooks)
        {
            Button btn = new Button
            {
                Text = book.Data?.Title ?? book.Name
            };
            btn.Pressed += () => ToggleBook(book);
            bookButtonContainer.AddChild(btn);
        }
    }

    private void ToggleBook(Book book)
    {
        if (book.IsReadingOpen)
        {
            book.CloseReadingUI();
        }
        else
        {
            
            book.OpenInWorkstation();
        }
    }
    private void OnNoteGuiInput(InputEvent @event)
    {
        if (noteRootControl == null)
        {
            return;
        }

        if (isStarmapWindow)
        {
            HandleWindowDragging(@event);
        }
        else if(isDrawing)
        {
            HandleDrawing(@event);
        }
    }
    private void HandleWindowDragging(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed)
            {
                isDragging = true;
                dragOffset = noteRootControl.GetGlobalMousePosition() - noteRootControl.GlobalPosition;
                Layer = 20; 
            }
            else
            {
                isDragging = false;
            }
        }
        else if (@event is InputEventMouseMotion && isDragging)
        {
            Vector2 targetPos = noteRootControl.GetGlobalMousePosition() - dragOffset;
            Vector2 viewportSize = GetViewport().GetVisibleRect().Size;

            Vector2 minPos = -noteRootControl.Size + new Vector2(minVisibleMargin, minVisibleMargin);
            Vector2 maxPos = viewportSize - new Vector2(minVisibleMargin, minVisibleMargin);
            noteRootControl.GlobalPosition = targetPos.Clamp(minPos, maxPos);
        }
    }
    private void HandleDrawing(InputEvent @event)
    {
        if (strokeContainer == null || drawingViewport == null)
        {
            return;
        }

        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed)
            {
                currentStroke = CreateStrokeLine();
                strokeContainer.AddChild(currentStroke);
                currentStroke.AddPoint(GetCanvasMousePosition());
            }
            else if (currentStroke != null)
            {
                noteData?.Strokes.Add(currentStroke.Points);
                currentStroke = null;
            }
        }
        else if (@event is InputEventMouseMotion && currentStroke != null)
        {
            Vector2 pos = GetCanvasMousePosition();
            if (currentStroke.GetPointCount() == 0 || currentStroke.GetPointPosition(currentStroke.GetPointCount() - 1).DistanceTo(pos) > 2.0f)
            {
                currentStroke.AddPoint(pos);
            }
        }
    }

    private Vector2 GetCanvasMousePosition()
    {
        Vector2 localPos = noteRootControl.GetLocalMousePosition();
        Vector2 normalizedPos = localPos / noteRootControl.Size;
        return normalizedPos * drawingViewport.Size;
    }
}
