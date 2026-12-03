using Godot;
using Godot.Collections;
using System;
using System.Linq;

public enum StarType
{
    Thriple_Quasar,
    Blue_Giant,
    Red_Supergiant,
    Red_Dwarf,
    White_Dwarf,
    Blue_HyperGiant

}

[Tool]
public partial class Constellation : Node3D
{
    // Called when the node enters the scene tree for the first time.
    [ExportCategory("Refrences")]
    [Export]
    public Camera3D Camera;
    [Export]
    MeshInstance3D StarMapGridMesh;

    Grid StarMapGrid;
    [ExportCategory("Variables and Lists")]
    string StarPath = "res://Scenes/StarMapPrototype/Star.tscn";

    [Export]
    public int StarsInConstellation;
    [Export]
    public Vector2[] CorrectPositions ;
    [Export]
    public string[] GridPositions;
    [Export]
    public Array<StarType> CorrectStars;
    [Export]
    public string[] OrderToDrawBetweenStars;

    public int StarDistanceFromCamera = 10;
    [Export]
    private Array<bool> StarInCorrectPosition = new Array<bool>();
    private bool IsConstellationDone = false;

    float StarPlacementLeniancy = 3.0f;

   
    [Export]
    bool Debug = false;
    [Export]
    private Array<Node3D> CorrectStarsInConstellation = new Array<Node3D>();

    public override void _Ready()
	{
        if (Engine.IsEditorHint())
        {
            
            return;
        }
        StarMapGrid = StarMapGridMesh as Grid;
        Vector2 Placemnt = new Vector2(StarMapGrid.GlobalPosition.X - StarMapGrid.Scale.X * 0.5f, StarMapGrid.GlobalPosition.Y - StarMapGrid.Scale.Y * 0.5f);
       

        //CreateStars();
        GridPositions = new string[StarsInConstellation];
        GridPositions = StarMapGrid.PostionsToGrid(CorrectPositions);

        for (int i = 0; i < StarsInConstellation; i++)
        {
            StarInCorrectPosition.Add(false);
            CorrectStarsInConstellation.Add(null);
        }


        //usefull for testing features associtaed with constellations
        if(Debug)
            DebugConstellation();

    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

   
    //used to test and debug
    void DebugConstellation()
    {
        //for (int i = 0; i < StarsInConstellation; i++)
        //{
        //
        //    
        //
        //    //Stars[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, -9);
        //    
        //}
        //CheckCorrectPositions();
    }

    public void CheckCorrectPositions(StarType Type, Vector3 Position, int StarIndex)
    {
        if (IsConstellationDone) return;

        for(int i = 0; i < StarsInConstellation; i++)
        {
            if(Type == CorrectStars[i])
            {
                if (Position.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Position.Z)) < StarPlacementLeniancy)
                {
                    if(CorrectStarsInConstellation.Contains((GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex]))
                    {
                        int IndexOfStar = CorrectStarsInConstellation.LastIndexOf((GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex]);
                        if(IndexOfStar != -1)
                        {
                            StarInCorrectPosition[IndexOfStar] = false;
                            CorrectStarsInConstellation[IndexOfStar] = null;
                        }
                    }
                    StarInCorrectPosition[i] = true;
                    CorrectStarsInConstellation[i] = (GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex];
                    GD.Print("In correct position");
                   
                }
                else
                {
                    //GD.Print("Incorrect position");
                    //StarInCorrectPosition[i] = false;
                    //CorrectStarsInConstellation[i] = null;
               
                }
            }
        }
        if (!StarInCorrectPosition.Contains(false))
        {
            for(int i = 0; i < CorrectStarsInConstellation.Count; i++)
            {
                (CorrectStarsInConstellation[i].GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = true;
                CorrectStarsInConstellation[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, CorrectStarsInConstellation[i].GlobalPosition.Z);
            }
            
            GameEvents.Instance.EmitConstellationDone(OrderToDrawBetweenStars, CorrectPositions, CorrectStarsInConstellation);
            IsConstellationDone = true;
        }


        //constellation done lock the stars positions
        
        //for (int i = 0; i < StarsInConstellation; i++)
        //{
        //
        //    if (Stars[i].GlobalPosition.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z)) < StarPlacementLeniancy)
        //    {
        //        StarsDone++;
        //    }
        //
        //}
        //
        //if(StarsDone == StarsInConstellation)
        //{
        //    for (int i = 0; i < StarsInConstellation; i++)
        //    {
        //
        //        if (Stars[i].GlobalPosition.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z)) < StarPlacementLeniancy)
        //        {
        //
        //            Stars[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Stars[i].GlobalPosition.Z);
        //            (Stars[i].GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = true;
        //        }
        //    }
        //    
        //
        //}

        
        
        
    }
}
