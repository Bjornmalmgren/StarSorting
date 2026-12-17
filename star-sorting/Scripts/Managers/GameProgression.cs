using Godot;
using Godot.Collections;
using System;

public partial class GameProgression : Node
{
    public static GameProgression Instance { get; private set; }

    [Signal]
    public delegate void NewConstellationUnlockedEventHandler(int nextConstellation);

    //first number is constellation and second is page number
    public Array<Vector2> ConstellationsPages = new Array<Vector2>();
    int currentConstellation = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        Instance = this;

        //hardcoded for now
        ConstellationsPages.Add(new Vector2(0, 1));
        ConstellationsPages.Add(new Vector2(1, 2));
        ConstellationsPages.Add(new Vector2(1, 3));
        ConstellationsPages.Add(new Vector2(2, 4));
        ConstellationsPages.Add(new Vector2(2, 5));
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
    public void ResetGameProgression()
    {
        currentConstellation = 0;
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
