using Godot;
using System;

public partial class Notes : CanvasLayer
{
    [Export]
    private Control noteRootControl;
    [Export] 
    private TextureRect backgroundDimmer;
    [Export] 
    private Vector2 windowSize = new Vector2(420, 560);
    [Export] 
    private float minVisibleMargin = 80f;

    private bool isDragging;
    private Vector2 dragOffset;
    private bool isWorkstationWindow = false;

    public override void _Ready()
    {
        if (noteRootControl != null)
        {
            noteRootControl.GuiInput += OnNoteGuiInput;
        }
    }

    public void SetWindowMode(bool workstationMode, int layerIndex = 10)
    {
        isWorkstationWindow = workstationMode;
        Layer = layerIndex;
        if (backgroundDimmer != null)
        {
            backgroundDimmer.Visible = !workstationMode;
        }
        if (noteRootControl == null)
        {
            return;
        }
        if (isWorkstationWindow)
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
    private void OnNoteGuiInput(InputEvent @event)
    {
        if (!isWorkstationWindow || noteRootControl == null)
        {
            return;
        }

        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed)
            {
                isDragging = true;
                dragOffset = noteRootControl.GetGlobalMousePosition() - noteRootControl.GlobalPosition;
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
}
