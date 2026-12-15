using Godot;
using Godot.Collections;

public partial class GameEvents : Node
{
    public static GameEvents Instance { get; private set; }

    [Signal]
    public delegate void ReadingStartedEventHandler();

    [Signal]
    public delegate void ReadingEndedEventHandler();

    [Signal]
    public delegate void StarmapStartedEventHandler();

    [Signal]
    public delegate void StarmapEndedEventHandler();
    [Signal]
    public delegate void ConstellationDoneEventHandler(string[] OrderToDrawBetweenStars, Vector2[] Positions, Array<Node3D> Stars);

    [Signal]
    public delegate void MouseEnteredStarEventHandler(int StarIndex, int ConstellationIndex);
    [Signal]
    public delegate void MouseExitedStarEventHandler(int StarIndex, int ConstellationIndex);
    [Signal]
    public delegate void HoveringPageEventHandler();
    [Signal]
    public delegate void EndHoveringPageEventHandler();
    [Signal]
    public delegate void PagePinEventHandler(int index);



    public override void _Ready()
    {
        Instance = this;
    }

    public void EmitReadingStarted()
    {
        EmitSignal(SignalName.ReadingStarted);
    }

    public void EmitReadingEnded()
    {
        EmitSignal(SignalName.ReadingEnded);
    }

    public void EmitStarmapStarted()
    {
        EmitSignal(SignalName.StarmapStarted);
    }

    public void EmitStarmapEnded()
    {
        EmitSignal(SignalName.StarmapEnded);
    }

    public void EmitConstellationDone(string[] OrderToDrawBetweenStars, Vector2[] Positions, Array<Node3D> Stars)
    {

        EmitSignal(SignalName.ConstellationDone, OrderToDrawBetweenStars, Positions, Stars);
    }

    public void EmitMouseEnteredStar(int StarIndex, int ConstellationIndex)
    {
        EmitSignal(SignalName.MouseEnteredStar, StarIndex, ConstellationIndex);
    }

    public void EmitMouseExitedStar(int StarIndex, int ConstellationIndex)
    {
        EmitSignal(SignalName.MouseExitedStar, StarIndex, ConstellationIndex);
    }
    public void EmitHoveringPage()
    {
        EmitSignal(SignalName.HoveringPage);
    }
    public void EmitEndHoveringPage()
    {
        EmitSignal(SignalName.EndHoveringPage);
    }
    public void EmitPagePin(int index)
    {
        EmitSignal(SignalName.PagePin, index);
    }


}
