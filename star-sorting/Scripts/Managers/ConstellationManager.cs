using Godot;
using Godot.Collections;
using System;
using System.Linq;
using static Godot.OpenXRInterface;

[Tool]
public partial class ConstellationManager : Node3D
{
	[Export]
	Array<Constellation> Constellations = new Array<Constellation>();
	[Export]
	Array<Array<Vector2>> ConstellationPositions = new Array<Array<Vector2>>();

    

    [Export]
    Array<Array<string>> ConstellationStars = new Array<Array<string>>();
    [Export]
    Array<Array<string>> ConstellationDrawOrder = new Array<Array<string>>();


    Array<Array<Vector2>> SafetyConstellationPositions = new Array<Array<Vector2>>();

    Array<Array<string>> SafetyConstellationStars = new Array<Array<string>>();

    Array<Array<string>> SafetyConstellationDrawOrder = new Array<Array<string>>();

    [ExportToolButton("Refresh Constellations")]
    public Callable RefreshConstellations => Callable.From(GetConstellations);

    //choses the position of the stars that are to be created
    [Export]
    Node3D PositionChoser;

    public Callable GetPositionAndDrawArray
    {
        get => Callable.From(ChangeExistingConstellations);
        set
        { 

        }
    }

    public Callable FixConstellations
    {
        get => Callable.From(FixExistingConstellations);
        set
        {

        }
    }

    public Callable CreateStar
    {
        get => Callable.From(AddNewStar);
        set
        {

        }
    }

    public Callable RevertToOriginal
    {
        get => Callable.From(RevertToOriginalArrays);
        set
        {

        }
    }
    public Callable StoreOldStarValues
    {
        get => Callable.From(StoreOldValues);
        set
        {

        }
    }

    public Callable AddConstellation
    {
        get => Callable.From(AddConstellationNode);
        set
        {

        }
    }

    public Callable AddConstellationStar
    {
        get => Callable.From(AddNewConstellationStar);
        set
        {

        }
    }

    public Callable SetNewConstellationStar
    {
        get => Callable.From(SetNewStarPosition);
        set
        {

        }
    }
    public Callable ConstellationIsDone
    {
        get => Callable.From(NewConstellationCrated);
        set
        {

        }
    }




    [ExportCategory("ConstellationChoice")]
    private bool _ChangeExistingConstellation = false;

    
    [Export]
    public bool ChangeExistingConstellation
    {
        get => _ChangeExistingConstellation;
        set
        {
            _ChangeExistingConstellation = value;
            NotifyPropertyListChanged(); 
        }
    }

    private bool _CreateNewConstellations = false;

    [Export]
    public bool CreateNewConstellations
    {
        get => _CreateNewConstellations;
        set
        {
            _CreateNewConstellations = value;
            NotifyPropertyListChanged();
        }
    }
    [ExportCategory("Remove Constellation")]
    [ExportToolButton("Remove")]
    public Callable RemoveConstellationAtIndex => Callable.From(RemoveConstellation);
  
    [Export]
    public int Index = 0;

    //changes to existing constellation 
    private int CurrentConstellation;

    private Array<string> CurrentConstellationsOrder;
    private string StarName;
    private Vector2 NewStarPosition;

    //new constellation
    private int AmountOfStars;
    private Array<string> NewConstellationsOrder = new Array<string>();
    private Array<string> NewConstellationStarNames = new Array<string>();
    private Array<Vector2> NewConstellationStarPositions = new Array<Vector2>();

    private string NewConstellationOrderValue = "";
    private string NewConstellationStarNamesValue = "";
    private Vector2 NewConstellationStarPositionsValue = new Vector2();

    private int CurrentIndex = 0;

    private int RemoveConstellationIndex = 0;

    //varibles for creating the stars
    int TotalStars = 0;

    Array<int> AmountOfEachStarType = new Array<int>();
    [ExportCategory("Creating Stars")]
    [Export]
    public Array<Node3D> Stars = new Array<Node3D>();

    int RandomXFloor = 100;
    int RandomXCeiling = 188;

    int RandomYFloor = 0;
    int RandomYCeiling = 56;
    float StarScale = 0.5f;
    int index = 0;
    string StarPath = "res://Scenes/StarMapPrototype/Star.tscn";
    static int ConstellationIndex = 0;

    //contains which of the propertys should be shown when a bool is enabled
    public override Array<Dictionary> _GetPropertyList()
    {
        Array<Dictionary> Properties = [];
    
        if(_ChangeExistingConstellation == true)
        {
            Properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "NewStar" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Category }
            });

            Properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "CreateNewStar" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "GetPositionAndDrawArray" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "GetPositionAndDrawArray" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "CurrentConstellation" },
                {"type", (int)Variant.Type.Int}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "StarName" },
                {"type", (int)Variant.Type.String}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "NewStarPosition" },
                {"type", (int)Variant.Type.Vector2}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "CurrentConstellationsOrder" },
                {"type", (int)Variant.Type.Array}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "CreateStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "CreateStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "FixPositions" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });
            Properties.Add(new Dictionary()
            {
                {"name", "FixExistingConstellations" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "FixExistingConstellations" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "RevertToOriginal" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "RevertToOriginal" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });


            Properties.Add(new Dictionary()
            {
                {"name", "StoreOldStarValues" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "StoreOldStarValues" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

        }

        if (_CreateNewConstellations)
        {
            Properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "NewConstellation" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Category }
            });

            Properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "CreateNewConstellation" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "AddConstellation" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "AddConstellation" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarPositions" },
                {"type", (int)Variant.Type.Array}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationsOrder" },
                {"type", (int)Variant.Type.Array}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarNames" },
                {"type", (int)Variant.Type.Array}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "SetNewConstellationStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "SetNewConstellationStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "AmountOfStars" },
                {"type", (int)Variant.Type.Int}
            });


            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarNamesValue" },
                {"type", (int)Variant.Type.String}
            });
            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationOrderValue" },
                {"type", (int)Variant.Type.String}
            });
            Properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarPositionsValue" },
                {"type", (int)Variant.Type.Vector2}
            });

            Properties.Add(new Dictionary()
            {
                {"name", "AddConstellationStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "AddConstellationStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            Properties.Add(new Dictionary()
            {
                {"name", "ConstellationIsDone" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "ConstellationIsDone" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

        }
        
    
    
        return Properties;
    }



    //stores old values from the arrays
    public void StoreOldValues()
    {
        SafetyConstellationPositions.Clear();
        SafetyConstellationDrawOrder.Clear();
        SafetyConstellationStars.Clear();

        SafetyConstellationPositions = ConstellationPositions.Duplicate(true);
        SafetyConstellationDrawOrder = ConstellationDrawOrder.Duplicate(true);
        SafetyConstellationStars = ConstellationStars.Duplicate(true);
    }

    public override bool _Set(StringName property, Variant value)
    {


        return base._Set(property, value);
    }

    public override Variant _Get(StringName property)
    {


        return base._Get(property);
    }

    public void ChangeExistingConstellations()
    {
        NewStarPosition = new Vector2(PositionChoser.GlobalPosition.X, PositionChoser.GlobalPosition.Y);
        CurrentConstellationsOrder = ConstellationDrawOrder[CurrentConstellation];
        string s = "";
        CurrentConstellationsOrder.Add(s);
    }

    public void AddConstellationNode()
    {
        var path = "res://Scenes/StarMapPrototype/Constellation.tscn";

        PackedScene Scene = GD.Load<PackedScene>(path);

        Constellations.Add(Scene.Instantiate() as Constellation);

       
        
        GetParent().AddChild(Constellations.Last<Constellation>() as Node3D);
        (Constellations.Last<Constellation>() as Node3D).Owner = GetParent();
        (Constellations.Last<Constellation>() as Node3D).Name = "Constellation " + Constellations.Count;

        NewConstellationStarNames.Resize(AmountOfStars);
        NewConstellationsOrder.Resize(AmountOfStars);
        NewConstellationStarPositions.Resize(AmountOfStars);
    }

    public void AddNewConstellationStar()
    {

        if(CurrentIndex == NewConstellationStarNames.Count)
        {
            AmountOfStars++;
            NewConstellationStarNames.Add(new string(""));
            NewConstellationsOrder.Add(new string(""));
            NewConstellationStarPositions.Add(new Vector2());
        }

        NewConstellationStarNames[CurrentIndex] = (NewConstellationStarNamesValue);
        NewConstellationsOrder[CurrentIndex] = (NewConstellationOrderValue);
        NewConstellationStarPositions[CurrentIndex] = (NewConstellationStarPositionsValue);

        CurrentIndex++;
    }

    public void SetNewStarPosition()
    {
        NewConstellationStarPositionsValue = new Vector2(PositionChoser.GlobalPosition.X, PositionChoser.GlobalPosition.Y);
    }

    public void NewConstellationCrated()
    {
        ConstellationPositions.Add(NewConstellationStarPositions.Duplicate(true));
        ConstellationDrawOrder.Add(NewConstellationsOrder.Duplicate(true));
        ConstellationStars.Add(NewConstellationStarNames.Duplicate(true));

        SafetyConstellationPositions.Add(NewConstellationStarPositions.Duplicate(true));
        SafetyConstellationDrawOrder.Add(NewConstellationsOrder.Duplicate(true));
        SafetyConstellationStars.Add(NewConstellationStarNames.Duplicate(true));

        Constellations.Last<Constellation>().StarsInConstellation = AmountOfStars;
        CreateNewConstellations = false;
    }

    public void AddNewStar()
    {
        StoreOldValues();

        var TempPositions = ConstellationPositions[CurrentConstellation];
        TempPositions.Add(NewStarPosition);
        var TempName = ConstellationStars[CurrentConstellation];
        TempName.Add(StarName);

        //StoreOldValues();

        ConstellationPositions[CurrentConstellation] = TempPositions;
        ConstellationDrawOrder[CurrentConstellation] = CurrentConstellationsOrder;
        ConstellationStars[CurrentConstellation] = TempName;

        FixExistingConstellations();
    }

    public void RevertToOriginalArrays()
    {
        ConstellationPositions = SafetyConstellationPositions.Duplicate(true);
        ConstellationDrawOrder = SafetyConstellationDrawOrder.Duplicate(true);
        ConstellationStars = SafetyConstellationStars.Duplicate(true);
    }

    //fixes existing constellations
    public void FixExistingConstellations()
    {
        
        
        for (int i = 0; i < Constellations.Count; i++)
        {

            
            Constellations[i].CorrectPositions = new Vector2[ConstellationPositions[i].Count];
            //Constellations[i].CorrectStars = new string[ConstellationPositions[i].Count];
            Constellations[i].OrderToDrawBetweenStars = new string[ConstellationPositions[i].Count];
            Constellations[i].StarsInConstellation = ConstellationPositions[i].Count;
            
            for (int j = 0; j < Constellations[i].StarsInConstellation; j++)
            {
                Constellations[i].CorrectPositions[j] = ConstellationPositions[i][j];
                //Constellations[i].CorrectStars[j] = ConstellationStars[i][j];
                Constellations[i].OrderToDrawBetweenStars[j] = ConstellationDrawOrder[i][j];
            }
            
        }
    }

    public void RemoveConstellation()
    {
        GetParent().RemoveChild(Constellations[Index]);
        Constellations.RemoveAt(Index);

        ConstellationDrawOrder.RemoveAt(Index);
        ConstellationStars.RemoveAt(Index);
        ConstellationPositions.RemoveAt(Index);

        SafetyConstellationDrawOrder.RemoveAt(Index);
        SafetyConstellationStars.RemoveAt(Index);
        SafetyConstellationPositions.RemoveAt(Index);


    }

    public override void _Ready()
	{
		if (Engine.IsEditorHint())
		{

            GetConstellations();
        }
		else
		{
            //GameEvents.Instance.SendConstellations += GetConstellations;
            (GetChild(0) as Node3D).Visible = false;
            
            AmountOfEachStarType.Add(0);
            AmountOfEachStarType.Add(0);
            AmountOfEachStarType.Add(0);
            AmountOfEachStarType.Add(0);
            AmountOfEachStarType.Add(0);
            AmountOfEachStarType.Add(0);
            CreateStars();
        }

		
		
	}

    void CreateStars()
    {
        //gets how many stars are needed and of which type
        foreach (var constellation in Constellations)
        {
            if (constellation == null) break;
            AmountOfStars += constellation.StarsInConstellation;
            foreach (var startype in constellation.CorrectStars)
            {
                AmountOfEachStarType[((int)startype)] += 1;
            }
        }

        PackedScene StarScene = GD.Load<PackedScene>(StarPath);
        RandomNumberGenerator rand = new RandomNumberGenerator();
        Node3D Star = StarScene.Instantiate() as Node3D;
        foreach (var constellation in Constellations)
        {
            for (int i = 0; i < constellation.StarsInConstellation; i++)
            {
                Stars.Add(Star.Duplicate() as Node3D);
                //Stars[Stars.Count - 1] = Stars.Last<Node3D>().Duplicate() as Node3D;

                AddChild(Stars.Last<Node3D>());



                Godot.Vector3 Pos = new Godot.Vector3(rand.RandfRange(RandomXFloor, RandomXCeiling), rand.RandfRange(RandomYFloor, RandomYCeiling), constellation.Camera.GlobalPosition.Z - constellation.StarDistanceFromCamera);
                Stars.Last<Node3D>().GlobalPosition = Pos;
                Stars.Last<Node3D>().Scale *= StarScale;
                (Stars.Last<Node3D>() as StarPrototype).TypeOfStar = constellation.CorrectStars[i];

                (Vector2, Godot.Color) StarInfo = GetStarShape(constellation.CorrectStars[i]);




                (Stars.Last<Node3D>() as StarPrototype).Scale = new Vector3(StarInfo.Item1.X, StarInfo.Item1.Y, StarInfo.Item1.Y);

                Color c = new Color(StarInfo.Item2.R, StarInfo.Item2.G, StarInfo.Item2.B, 1);
                StandardMaterial3D s = (((Stars.Last<Node3D>().GetChild(0) as MeshInstance3D).Mesh as SphereMesh).Material as StandardMaterial3D).DuplicateDeep() as StandardMaterial3D;
                s.AlbedoColor = c;
                (Stars.Last<Node3D>().GetChild(0) as MeshInstance3D).MaterialOverride = s;


                (Stars.Last<Node3D>() as StarPrototype).StarIndex = index;
                index++;
                (Stars.Last<Node3D>() as StarPrototype).BelongsToConstellation = ConstellationIndex;
            }
            ConstellationIndex++;
        }


    }

    (Vector2, Godot.Color) GetStarShape(StarType TypeOfStar)
    {
        Vector2 StarSize = new Vector2();
        Godot.Color StarColor = new Godot.Color();

        switch (TypeOfStar)
        {
            case StarType.Blue_Giant:
                StarSize = new Vector2(1.1f, 1.1f);
                StarColor = new Godot.Color(0f, 0f, 1f, 1);
                break;
            case StarType.Blue_HyperGiant:
                StarSize = new Vector2(1.6f, 1.6f);
                StarColor = new Godot.Color(0f, 0f, 1f, 1);
                break;
            case StarType.Red_Dwarf:
                StarColor = new Godot.Color(1f, 0f, 0f,1);
                StarSize = new Vector2(0.5f, 0.5f);
                break;
            case StarType.Red_Supergiant:
                StarSize = new Vector2(1.3f, 1.3f);
                StarColor = new Godot.Color(1f, 0f, 0f, 1);
                break;
            case StarType.Thriple_Quasar:
                StarSize = new Vector2(1.8f, 1.8f);
                StarColor = Colors.Yellow;
                break;
            case StarType.White_Dwarf:
                StarSize = new Vector2(0.5f,0.5f);
                StarColor = Colors.White;
                break;
        }

        return (StarSize, StarColor);

    }

    public void CheckCorrectPosition(int StarIndex)
    {
        foreach (var constellation in Constellations)
        {
            constellation.CheckCorrectPositions((Stars[StarIndex] as StarPrototype).TypeOfStar, Stars[StarIndex].GlobalPosition, StarIndex);
        }
    }


    public override void _Process(double delta)
	{

        if (Engine.IsEditorHint())
        {

            
        }
        else
        {
            
        }

    }

	void GetConstellations()
	{
        Constellations.Clear();
        var NodeArray = GetParent().FindChildren("*Constellation*");
        foreach (var node in NodeArray)
        {
            Constellations.Add(node as Constellation);
        }
       
    }
}
