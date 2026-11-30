using Godot;
using Godot.Collections;
using System;
using System.Linq;
[Tool]
public partial class Constellation : Node3D
{
    // Called when the node enters the scene tree for the first time.
    [ExportCategory("Refrences")]
    [Export]
    Camera3D Camera;
    [Export]
    MeshInstance3D StarMapGridMesh;

    Grid StarMapGrid;
    [ExportCategory("Variables and Lists")]
    string StarPath = "res://Scenes/StarMapPrototype/Star.tscn";

    [Export]
    public int StarsInConstellation;
    [Export]
    public Vector2[] CorrectPositions;
    [Export]
    public string[] GridPositions;
    [Export]
    public string[] CorrectStars;
    [Export]
    public string[] OrderToDrawBetweenStars;
    [Export]
    public Array<Node3D> Stars;
    public int StarDistanceFromCamera = 10;

    int RandomXFloor = 0;
    int RandomXCeiling = 88;

    int RandomYFloor = 0;
    int RandomYCeiling = 56;

    float StarPlacementLeniancy = 3.0f;

    float StarScale = 0.5f;
    [Export]
    bool Debug = false;

    [ExportToolButton("Refresh Constellations")]
    public Callable RunConstellation => Callable.From(RunInEditor);
    public override void _Ready()
	{
        if (Engine.IsEditorHint())
        {
            
            return;
        }
        StarMapGrid = StarMapGridMesh as Grid;
        Vector2 Placemnt = new Vector2(StarMapGrid.GlobalPosition.X - StarMapGrid.Scale.X * 0.5f, StarMapGrid.GlobalPosition.Y - StarMapGrid.Scale.Y * 0.5f);
        RandomXFloor = (int)Placemnt.X;
        RandomXCeiling = (int)Placemnt.X + (int)StarMapGrid.Scale.X;
        
        RandomYFloor = (int)Placemnt.Y;
        RandomYCeiling = (int)Placemnt.Y + (int)StarMapGrid.Scale.Y;

        CreateStars();
        GridPositions = new string[StarsInConstellation];
        GridPositions = StarMapGrid.PostionsToGrid(CorrectPositions);

        //usefull for testing features associtaed with constellations
        if(Debug)
            DebugConstellation();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void RunInEditor()
    {
        GD.Print("testing");
    }

    void CreateStars()
    {
        PackedScene StarScene = GD.Load<PackedScene>(StarPath);
        RandomNumberGenerator rand = new RandomNumberGenerator();

        for (int i = 0; i < StarsInConstellation; i++)
        {
            
            Stars.Add(StarScene.Instantiate() as Node3D);
            AddChild(Stars.Last<Node3D>());

            Godot.Vector3 Pos = new Godot.Vector3(rand.RandfRange(RandomXFloor, RandomXCeiling), rand.RandfRange(RandomYFloor, RandomYCeiling), Camera.GlobalPosition.Z - StarDistanceFromCamera);
            Stars.Last<Node3D>().GlobalPosition = Pos;
            Stars.Last<Node3D>().Scale *= StarScale;
            (Stars.Last<Node3D>() as StarPrototype).StarName = CorrectStars[i];
        }
    }
    //used to test and debug
    void DebugConstellation()
    {
        for (int i = 0; i < StarsInConstellation; i++)
        {

            

            Stars[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, -9);
            
        }
        CheckCorrectPositions();
    }

    public void CheckCorrectPositions()
    {

        //constellation done lock the stars positions
        int StarsDone = 0;
        for (int i = 0; i < StarsInConstellation; i++)
        {

            if (Stars[i].GlobalPosition.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z)) < StarPlacementLeniancy)
            {
                StarsDone++;
            }
            GD.Print(Stars[i].GlobalPosition.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z)));
        }
        if(StarsDone == StarsInConstellation)
        {
            for (int i = 0; i < StarsInConstellation; i++)
            {

                if (Stars[i].GlobalPosition.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z)) < StarPlacementLeniancy)
                {
    
                    Stars[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z);
                    (Stars[i].GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = true;
                }
            }
            GameEvents.Instance.EmitConstellationDone(OrderToDrawBetweenStars, CorrectPositions, Stars);
 
        }

        
        
        
    }
}
