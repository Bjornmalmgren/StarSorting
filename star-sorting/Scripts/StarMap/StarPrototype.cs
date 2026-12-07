using Godot;

public partial class StarPrototype : Node3D
{


    [Export]
    public StarType TypeOfStar;


    public int StarIndex = 0;
    public int BelongsToConstellation = 0;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        (GetChild(0).GetChild(0) as Area3D).MouseEntered += MouseEntered;
        (GetChild(0).GetChild(0) as Area3D).MouseExited += MouseExited;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public void MouseEntered()
    {
        GameEvents.Instance.EmitMouseEnteredStar(StarIndex, BelongsToConstellation);
    }

    public void MouseExited()
    {
        GameEvents.Instance.EmitMouseExitedStar(StarIndex, BelongsToConstellation);
    }
}
