using Godot;
using Godot.Collections;
using System.Linq;

[Tool]
public partial class ConstellationManager : Node3D
{
    [Export]
    Array<Constellation> constellations = new Array<Constellation>();
    [Export]
    Array<Array<Vector2>> constellationPositions = new Array<Array<Vector2>>();



    [Export]
    Array<Array<string>> constellationStars = new Array<Array<string>>();
    [Export]
    Array<Array<string>> constellationDrawOrder = new Array<Array<string>>();


    Array<Array<Vector2>> safetyConstellationPositions = new Array<Array<Vector2>>();

    Array<Array<string>> safetyConstellationStars = new Array<Array<string>>();

    Array<Array<string>> safetyConstellationDrawOrder = new Array<Array<string>>();

    [ExportToolButton("Refresh Constellations")]
    public Callable RefreshConstellations => Callable.From(GetConstellations);

    //choses the position of the stars that are to be created
    [Export]
    Node3D positionChoser;

    [Export]
    private Array<MeshInstance3D> completeConstellations;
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
    private bool changeExistingConstellation = false;


    [Export]
    public bool ChangeExistingConstellation
    {
        get => changeExistingConstellation;
        set
        {
            changeExistingConstellation = value;
            NotifyPropertyListChanged();
        }
    }

    private bool createNewConstellations = false;

    [Export]
    public bool CreateNewConstellations
    {
        get => createNewConstellations;
        set
        {
            createNewConstellations = value;
            NotifyPropertyListChanged();
        }
    }
    [ExportCategory("Remove Constellation")]
    [ExportToolButton("Remove")]
    public Callable RemoveConstellationAtIndex => Callable.From(RemoveConstellation);

    [Export]
    public int Index = 0;

    //changes to existing constellation 
    private int currentConstellation;

    private Array<string> currentConstellationsOrder;
    private string starName;
    private Vector2 newStarPosition;

    //new constellation
    private int amountOfStars;
    private Array<string> newConstellationsOrder = new Array<string>();
    private Array<string> newConstellationStarNames = new Array<string>();
    private Array<Vector2> newConstellationStarPositions = new Array<Vector2>();

    private string newConstellationOrderValue = "";
    private string newConstellationStarNamesValue = "";
    private Vector2 newConstellationStarPositionsValue = new Vector2();

    private int currentIndex = 0;

    private int removeConstellationIndex = 0;

    //varibles for creating the stars
    int totalStars = 0;

    Array<int> amountOfEachStarType = new Array<int>();
    [ExportCategory("Creating Stars")]
    [Export]
    public Array<Node3D> Stars = new Array<Node3D>();

    [Export]
    int randomXFloor = 1000;
    [Export]
    int randomXCeiling = 1088;

    int randomYFloor = 0;
    int randomYCeiling = 56;
    float starScale = 0.5f;
    int index = 0;
    string starPath = "res://Scenes/StarMapPrototype/Star.tscn";
    static int constellationIndex = 0;

    //contains which of the propertys should be shown when a bool is enabled
    public override Array<Dictionary> _GetPropertyList()
    {
        Array<Dictionary> properties = [];

        if (changeExistingConstellation == true)
        {
            properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "NewStar" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Category }
            });

            properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "CreateNewStar" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });

            properties.Add(new Dictionary()
            {
                {"name", "GetPositionAndDrawArray" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "GetPositionAndDrawArray" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Dictionary()
            {
                {"name", "CurrentConstellation" },
                {"type", (int)Variant.Type.Int}
            });

            properties.Add(new Dictionary()
            {
                {"name", "StarName" },
                {"type", (int)Variant.Type.String}
            });

            properties.Add(new Dictionary()
            {
                {"name", "NewStarPosition" },
                {"type", (int)Variant.Type.Vector2}
            });

            properties.Add(new Dictionary()
            {
                {"name", "CurrentConstellationsOrder" },
                {"type", (int)Variant.Type.Array}
            });

            properties.Add(new Dictionary()
            {
                {"name", "CreateStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "CreateStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "FixPositions" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });
            properties.Add(new Dictionary()
            {
                {"name", "FixExistingConstellations" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "FixExistingConstellations" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Dictionary()
            {
                {"name", "RevertToOriginal" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "RevertToOriginal" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });


            properties.Add(new Dictionary()
            {
                {"name", "StoreOldStarValues" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "StoreOldStarValues" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

        }

        if (createNewConstellations)
        {
            properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "NewConstellation" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Category }
            });

            properties.Add(new Godot.Collections.Dictionary
            {
                { "name", "CreateNewConstellation" },
                { "type", (int)Variant.Type.Nil },
                { "usage", (int)PropertyUsageFlags.Group }
            });

            properties.Add(new Dictionary()
            {
                {"name", "AddConstellation" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "AddConstellation" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarPositions" },
                {"type", (int)Variant.Type.Array}
            });

            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationsOrder" },
                {"type", (int)Variant.Type.Array}
            });

            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarNames" },
                {"type", (int)Variant.Type.Array}
            });

            properties.Add(new Dictionary()
            {
                {"name", "SetNewConstellationStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "SetNewConstellationStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Dictionary()
            {
                {"name", "AmountOfStars" },
                {"type", (int)Variant.Type.Int}
            });


            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarNamesValue" },
                {"type", (int)Variant.Type.String}
            });
            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationOrderValue" },
                {"type", (int)Variant.Type.String}
            });
            properties.Add(new Dictionary()
            {
                {"name", "NewConstellationStarPositionsValue" },
                {"type", (int)Variant.Type.Vector2}
            });

            properties.Add(new Dictionary()
            {
                {"name", "AddConstellationStar" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "AddConstellationStar" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

            properties.Add(new Dictionary()
            {
                {"name", "ConstellationIsDone" },
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "ConstellationIsDone" },
                {"usage", (int)PropertyUsageFlags.Editor }
            });

        }



        return properties;
    }



    //stores old values from the arrays
    public void StoreOldValues()
    {
        safetyConstellationPositions.Clear();
        safetyConstellationDrawOrder.Clear();
        safetyConstellationStars.Clear();

        safetyConstellationPositions = constellationPositions.Duplicate(true);
        safetyConstellationDrawOrder = constellationDrawOrder.Duplicate(true);
        safetyConstellationStars = constellationStars.Duplicate(true);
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
        newStarPosition = new Vector2(positionChoser.GlobalPosition.X, positionChoser.GlobalPosition.Y);
        currentConstellationsOrder = constellationDrawOrder[currentConstellation];
        string s = "";
        currentConstellationsOrder.Add(s);
    }

    public void AddConstellationNode()
    {
        var path = "res://Scenes/StarMapPrototype/Constellation.tscn";

        PackedScene scene = GD.Load<PackedScene>(path);

        constellations.Add(scene.Instantiate() as Constellation);



        GetParent().AddChild(constellations.Last<Constellation>() as Node3D);
        (constellations.Last<Constellation>() as Node3D).Owner = GetParent();
        (constellations.Last<Constellation>() as Node3D).Name = "Constellation " + constellations.Count;

        newConstellationStarNames.Resize(amountOfStars);
        newConstellationsOrder.Resize(amountOfStars);
        newConstellationStarPositions.Resize(amountOfStars);
    }

    public void AddNewConstellationStar()
    {

        if (currentIndex == newConstellationStarNames.Count)
        {
            amountOfStars++;
            newConstellationStarNames.Add(new string(""));
            newConstellationsOrder.Add(new string(""));
            newConstellationStarPositions.Add(new Vector2());
        }

        newConstellationStarNames[currentIndex] = (newConstellationStarNamesValue);
        newConstellationsOrder[currentIndex] = (newConstellationOrderValue);
        newConstellationStarPositions[currentIndex] = (newConstellationStarPositionsValue);

        currentIndex++;
    }

    public void SetNewStarPosition()
    {
        newConstellationStarPositionsValue = new Vector2(positionChoser.GlobalPosition.X, positionChoser.GlobalPosition.Y);
    }

    public void NewConstellationCrated()
    {
        constellationPositions.Add(newConstellationStarPositions.Duplicate(true));
        constellationDrawOrder.Add(newConstellationsOrder.Duplicate(true));
        constellationStars.Add(newConstellationStarNames.Duplicate(true));

        safetyConstellationPositions.Add(newConstellationStarPositions.Duplicate(true));
        safetyConstellationDrawOrder.Add(newConstellationsOrder.Duplicate(true));
        safetyConstellationStars.Add(newConstellationStarNames.Duplicate(true));

        constellations.Last<Constellation>().StarsInConstellation = amountOfStars;
        CreateNewConstellations = false;
    }

    public void AddNewStar()
    {
        StoreOldValues();

        var tempPositions = constellationPositions[currentConstellation];
        tempPositions.Add(newStarPosition);
        var tempName = constellationStars[currentConstellation];
        tempName.Add(starName);

        //StoreOldValues();

        constellationPositions[currentConstellation] = tempPositions;
        constellationDrawOrder[currentConstellation] = currentConstellationsOrder;
        constellationStars[currentConstellation] = tempName;

        FixExistingConstellations();
    }

    public void RevertToOriginalArrays()
    {
        constellationPositions = safetyConstellationPositions.Duplicate(true);
        constellationDrawOrder = safetyConstellationDrawOrder.Duplicate(true);
        constellationStars = safetyConstellationStars.Duplicate(true);
    }

    //fixes existing constellations
    public void FixExistingConstellations()
    {


        for (int i = 0; i < constellations.Count; i++)
        {


            constellations[i].CorrectPositions = new Vector2[constellationPositions[i].Count];
            //Constellations[i].CorrectStars = new string[ConstellationPositions[i].Count];
            constellations[i].OrderToDrawBetweenStars = new string[constellationPositions[i].Count];
            constellations[i].StarsInConstellation = constellationPositions[i].Count;

            for (int j = 0; j < constellations[i].StarsInConstellation; j++)
            {
                constellations[i].CorrectPositions[j] = constellationPositions[i][j];
                //Constellations[i].CorrectStars[j] = ConstellationStars[i][j];
                constellations[i].OrderToDrawBetweenStars[j] = constellationDrawOrder[i][j];
            }

        }
    }

    public void RemoveConstellation()
    {
        GetParent().RemoveChild(constellations[Index]);
        constellations.RemoveAt(Index);

        constellationDrawOrder.RemoveAt(Index);
        constellationStars.RemoveAt(Index);
        constellationPositions.RemoveAt(Index);

        safetyConstellationDrawOrder.RemoveAt(Index);
        safetyConstellationStars.RemoveAt(Index);
        safetyConstellationPositions.RemoveAt(Index);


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

            amountOfEachStarType.Add(0);
            amountOfEachStarType.Add(0);
            amountOfEachStarType.Add(0);
            amountOfEachStarType.Add(0);
            amountOfEachStarType.Add(0);
            amountOfEachStarType.Add(0);
            CreateStars();
        }



    }

    void CreateStars()
    {
        //gets how many stars are needed and of which type
        foreach (var constellation in constellations)
        {
            if (constellation == null) break;
            amountOfStars += constellation.StarsInConstellation;
            foreach (var startype in constellation.CorrectStars)
            {
                amountOfEachStarType[((int)startype)] += 1;
            }
        }

        PackedScene starScene = GD.Load<PackedScene>(starPath);
        RandomNumberGenerator rand = new RandomNumberGenerator();
        Node3D star = starScene.Instantiate() as Node3D;
        foreach (var constellation in constellations)
        {
            for (int i = 0; i < constellation.StarsInConstellation; i++)
            {
                Stars.Add(star.Duplicate() as Node3D);
                //Stars[Stars.Count - 1] = Stars.Last<Node3D>().Duplicate() as Node3D;

                AddChild(Stars.Last<Node3D>());



                Godot.Vector3 pos = new Godot.Vector3(rand.RandfRange(randomXFloor, randomXCeiling), rand.RandfRange(randomYFloor, randomYCeiling), constellation.Camera.GlobalPosition.Z - constellation.StarDistanceFromCamera);
                Stars.Last<Node3D>().GlobalPosition = pos;
                Stars.Last<Node3D>().Scale *= starScale;
                (Stars.Last<Node3D>() as StarPrototype).TypeOfStar = constellation.CorrectStars[i];

                (Vector2, Godot.Color) starInfo = GetStarShape(constellation.CorrectStars[i]);




                (Stars.Last<Node3D>() as StarPrototype).Scale = new Vector3(starInfo.Item1.X, starInfo.Item1.Y, starInfo.Item1.Y);

                Color c = new Color(starInfo.Item2.R, starInfo.Item2.G, starInfo.Item2.B, 1);
                StandardMaterial3D s = (((Stars.Last<Node3D>().GetChild(0) as MeshInstance3D).Mesh as SphereMesh).Material as StandardMaterial3D).DuplicateDeep() as StandardMaterial3D;
                s.AlbedoColor = c;
                (Stars.Last<Node3D>().GetChild(0) as MeshInstance3D).MaterialOverride = s;


                (Stars.Last<Node3D>() as StarPrototype).StarIndex = index;
                index++;
                (Stars.Last<Node3D>() as StarPrototype).BelongsToConstellation = constellationIndex;
            }
            constellationIndex++;
        }


    }

    (Vector2, Godot.Color) GetStarShape(StarType typeOfStar)
    {
        Vector2 starSize = new Vector2();
        Godot.Color starColor = new Godot.Color();

        switch (typeOfStar)
        {
            case StarType.Blue_Giant:
                starSize = new Vector2(1f, 1f);
                starColor = new Godot.Color(0f, 0f, 1f, 1);
                break;
            case StarType.Blue_HyperGiant:
                starSize = new Vector2(1.4f, 1.4f);
                starColor = new Godot.Color(0f, 0f, 1f, 1);
                break;
            case StarType.Red_Dwarf:
                starColor = new Godot.Color(1f, 0f, 0f, 1);
                starSize = new Vector2(0.5f, 0.5f);
                break;
            case StarType.Red_Supergiant:
                starSize = new Vector2(1.2f, 1.2f);
                starColor = new Godot.Color(1f, 0f, 0f, 1);
                break;
            case StarType.Triple_Quasar:
                starSize = new Vector2(1.6f, 1.6f);
                starColor = Colors.Yellow;
                break;
            case StarType.White_Dwarf:
                starSize = new Vector2(0.5f, 0.5f);
                starColor = Colors.White;
                break;
        }

        return (starSize, starColor);

    }

    public void CheckCorrectPosition(int StarIndex)
    {

        constellations[GameProgression.Instance.GetCurrentConstellation()].CheckCorrectPositions((Stars[StarIndex] as StarPrototype).TypeOfStar, Stars[StarIndex].GlobalPosition, StarIndex);
        
    }

    public void ShowCompleteConstellation(int completeConstellation)
    {
        completeConstellations[completeConstellation].Visible = true;
        for(int i = 0; i < constellations[completeConstellation].correctStarsInConstellation.Count; i++)
        {
            (constellations[completeConstellation].correctStarsInConstellation[i].GetChild(0) as MeshInstance3D).Visible = false;
        }
        //reset all stars, bad for now
        foreach(var star in Stars)
        {
            (star.GetChild(0).GetChild(0).GetChild(0) as CollisionShape3D).Disabled = false;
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
        constellations.Clear();
        var nodeArray = GetParent().FindChildren("*Constellation*");
        foreach (var node in nodeArray)
        {
            constellations.Add(node as Constellation);
        }

    }
}
