using Godot;
using System;

public partial class GameProgression : Node
{
    public static GameProgression Instance { get; private set; }

    [Signal]
    public delegate void NewConstellationUnlockedEventHandler(int nextConstellation);
    int currentConstellation = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        Instance = this;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void NextConstellation()
    {
        currentConstellation++;
        EmitNewConstellationUnlocked(currentConstellation);
    }

    public int GetCurrentConstellation()
    {
        return currentConstellation;
    }

    public void EmitNewConstellationUnlocked(int nextConstellation)
    {
        EmitSignal(SignalName.NewConstellationUnlocked, nextConstellation);
    }

}
