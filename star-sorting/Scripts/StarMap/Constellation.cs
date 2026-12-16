using Godot;
using Godot.Collections;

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
    MeshInstance3D starMapGridMesh;

    Grid starMapGrid;
    [ExportCategory("Variables and Lists")]
    string starPath = "res://Scenes/StarMapPrototype/Star.tscn";

    [Export]
    public int StarsInConstellation;
    [Export]
    public Vector2[] CorrectPositions;
    [Export]
    public string[] GridPositions;
    [Export]
    public Array<StarType> CorrectStars;
    [Export]
    public string[] OrderToDrawBetweenStars;

    public int StarDistanceFromCamera = 10;
    [Export]
    private Array<bool> starInCorrectPosition = new Array<bool>();
    private bool isConstellationDone = false;

    float starPlacementLeniancy = 2.0f;


    [Export]
    bool debug = false;
    [Export]
    public Array<Node3D> correctStarsInConstellation = new Array<Node3D>();

    public override void _Ready()
    {
        if (Engine.IsEditorHint())
        {

            return;
        }
        starMapGrid = starMapGridMesh as Grid;
        Vector2 placemnt = new Vector2(starMapGrid.GlobalPosition.X - starMapGrid.Scale.X * 0.5f, starMapGrid.GlobalPosition.Y - starMapGrid.Scale.Y * 0.5f);


        //CreateStars();
        GridPositions = new string[StarsInConstellation];
        GridPositions = starMapGrid.PostionsToGrid(CorrectPositions);

        for (int i = 0; i < StarsInConstellation; i++)
        {
            starInCorrectPosition.Add(false);
            correctStarsInConstellation.Add(null);
        }


        //usefull for testing features associtaed with constellations
        if (debug)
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
        if (isConstellationDone) return;

        for (int i = 0; i < StarsInConstellation; i++)
        {
            if (Type == CorrectStars[i])
            {
                if (Position.DistanceTo(new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, Position.Z)) < starPlacementLeniancy)
                {
                    if (correctStarsInConstellation.Contains((GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex]))
                    {
                        int indexOfStar = correctStarsInConstellation.LastIndexOf((GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex]);
                        if (indexOfStar != -1)
                        {
                            starInCorrectPosition[indexOfStar] = false;
                            correctStarsInConstellation[indexOfStar] = null;
                        }
                    }
                    starInCorrectPosition[i] = true;
                    correctStarsInConstellation[i] = (GetParent() as StarMapPrototype1).ConstellationManager.Stars[StarIndex];
                    (correctStarsInConstellation[i].GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = true;
                    (correctStarsInConstellation[i].GetChild(1) as MeshInstance3D).Visible = true;

                }
                else
                {
                    //GD.Print("Incorrect position");
                    //StarInCorrectPosition[i] = false;
                    //CorrectStarsInConstellation[i] = null;

                }
            }
        }
        if (!starInCorrectPosition.Contains(false))
        {
            for (int i = 0; i < correctStarsInConstellation.Count; i++)
            {
                (correctStarsInConstellation[i].GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = true;
                correctStarsInConstellation[i].GlobalPosition = new Vector3(CorrectPositions[i].X, CorrectPositions[i].Y, correctStarsInConstellation[i].GlobalPosition.Z);
            }

            GameEvents.Instance.EmitConstellationDone(OrderToDrawBetweenStars, CorrectPositions, correctStarsInConstellation);
            isConstellationDone = true;
            (GetParent() as StarMapPrototype1).ConstellationManager.ShowCompleteConstellation(GameProgression.Instance.GetCurrentConstellation());
            GameProgression.Instance.NextConstellation();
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
