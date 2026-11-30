using Godot;
using Godot.Collections;
using System;
using System.Linq;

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

    [Export]
    Array<Array<Vector2>> SafetyConstellationPositions = new Array<Array<Vector2>>();



    [Export]
    Array<Array<string>> SafetyConstellationStars = new Array<Array<string>>();
    [Export]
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
            Properties.Add(new Dictionary()
            {
                {"name", "AddConstellation" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "AddConstellation" },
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
            Constellations[i].CorrectStars = new string[ConstellationPositions[i].Count];
            Constellations[i].OrderToDrawBetweenStars = new string[ConstellationPositions[i].Count];
            Constellations[i].StarsInConstellation = ConstellationPositions[i].Count;
            
            for (int j = 0; j < Constellations[i].StarsInConstellation; j++)
            {
                Constellations[i].CorrectPositions[j] = ConstellationPositions[i][j];
                Constellations[i].CorrectStars[j] = ConstellationStars[i][j];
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
        }

		
		
	}


	public override void _Process(double delta)
	{
       
       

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
