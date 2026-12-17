using Godot;
using Godot.Collections;
using System;
using System.Linq;
using static Godot.TabContainer;
//using System.Numerics;

public partial class GridLabel : Resource
{
    public Label Label;
    public Vector3 WorldPosition;

    public string Orientation = "";
}


public partial class StarMapPrototype1 : Node3D
{
    [ExportCategory("Refrences")]
    [Export]
    Grid starMapGrid;
    [Export]
    Camera3D camera;
    [Export]
    Label gridLabel;
    [Export]
    Label holdingStarLabel;
    [Export]
    MeshInstance3D starHolder;
    //[Export]
    //Node2D drawSystem;
    [Export]
    public ConstellationManager ConstellationManager;
    [Export]
    public CanvasLayer GridOverlay;
    [Export]
    public CanvasLayer StarmapUI;
    [Export]
    public Book CelestialBook;
    //Worktable exports
    //[Export]
    //WorkTable bookTable;
    //[Export]
    //Control storedBookContainer;
    //[Export]
    //Container bookButtonContainer;
    //
    

    [ExportCategory("Variables")]
    [Export] private Vector2 mapMinBounds = new Vector2(100, 0);
    [Export] private Vector2 mapMaxBounds = new Vector2(200, 56);
    int currentHoveringStar = -1;
    bool currentlyHoveringStar = false;
    [Export]
    public Node3D CurrentlyHeldStar = null;
    RayCast3D rayCast;

    bool mouseCameraMovement = true;
    public bool OperateStarMap = false;
    //bool currentlyDrawing = false;
    int currentGrid = 44 + 7;
    float cameraSpeed = 0.06f;
    float cameraSpeedFaster = 0.04f;

    int currentHoverinStarIndex = 0;
    int currentHoveringConstellationIndex = 0;

    Array<GridLabel> gridLabels = new Array<GridLabel>();

    Array<Constellation> constellations = new Array<Constellation>();

    int sideOfScreen = 1; //1 for right and -1 for left
    bool dragScreen = false;

    Vector2 lastFramesMousePos = new Vector2();

    Vector2 mousePositionWhenExiting = new Vector2();
    float maxZoom = 38f;
    public float MinZoom = 13f;
    [Export]
    bool lmb = false;

    int pinnedPage = -1;
    public override void _Ready()
    {
        
        rayCast = new RayCast3D();
        AddChild(rayCast);
        
        var nodeArray = FindChildren("*Constellation*");

        foreach (var node in nodeArray)
        {
            if (node.Name != "ConstellationManager")
            {
                constellations.Add(node as Constellation);
            }

        }
        mousePositionWhenExiting = GetViewport().GetVisibleRect().Size * 0.5f;

        //Input.MouseMode = Input.MouseModeEnum.ConfinedHidden;

        //checks if this is the correct start position

        currentGrid = (int)(starMapGrid.GridSquares.Count() - 1) / 2 + (int)(starMapGrid.Scale.X) / 2;
        //CurrentGrid = TemporaryGrid.GridPosition(CurrentGrid, new Vector2(GetNode<Camera3D>("Camera3D").GlobalPosition.X, GetNode<Camera3D>("Camera3D").GlobalPosition.Y));

        //sets the labels to show the current grid and star thats held
        gridLabel.Text = "Grid: " + starMapGrid.GridSquares[currentGrid].Designation;
        holdingStarLabel.Text = "";


        //if (storedBookContainer != null)
        //{
        //    storedBookContainer.Visible = false;
        //}
        //
        //if (bookTable != null)
        //{
        //    bookTable.BooksChanged += RefreshBookButtons;
        //}
        

        //sets camera position to middle of the starting grid
        camera.GlobalPosition = new Vector3(starMapGrid.GridSquares[currentGrid].BLCorner.X, starMapGrid.GridSquares[currentGrid].BLCorner.Y, 0) + new Vector3(0.5f, 0.5f, 0);
        GameEvents.Instance.StarmapEnded += StarMapExit;
        GameEvents.Instance.StarmapStarted += StarMapEnter;
        GameEvents.Instance.MouseEnteredStar += MouseEnteredStar;
        GameEvents.Instance.MouseExitedStar += MouseExitedStar;
        if (mouseCameraMovement)
        {
            (camera.GetChild(0) as MeshInstance3D).Visible = false;
            (camera.GetChild(1) as MeshInstance3D).Visible = false;
        }
        GameEvents.Instance.PagePin += PinPage;
        Color newColor = (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor;
        newColor.A = 0;
        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
        CreateOverlay();
    }
    public override void _ExitTree()
    {
        GameEvents.Instance.StarmapEnded -= StarMapExit;
        GameEvents.Instance.StarmapStarted -= StarMapEnter;
        GameEvents.Instance.MouseEnteredStar -= MouseEnteredStar;
        GameEvents.Instance.MouseExitedStar -= MouseExitedStar;
        GameEvents.Instance.PagePin -= PinPage;
        //if (bookTable != null)
        //{
        //    bookTable.BooksChanged -= RefreshBookButtons;
        //}
    }
    //BOok overlay implementation

    //private void RefreshBookButtons()
    //{
    //    if (bookButtonContainer == null || bookTable == null)
    //        return;
    //
    //    // Clear old buttons
    //    foreach (Node child in bookButtonContainer.GetChildren())
    //    {
    //        child.QueueFree();
    //    }
    //
    //
    //    foreach (Book book in bookTable.PlacedBooks)
    //    {
    //
    //        Button btn = new Button
    //        {
    //            Text = book.Data?.Title ?? book.Name
    //        };
    //
    //
    //        btn.Pressed += () => ToggleBook(book);
    //        bookButtonContainer.AddChild(btn);
    //    }
    //}
    
    public void PinPage(int page)
    {
        pinnedPage = page;
    }

    

    private void ToggleBook(Book book)
    {

        
        if (book.IsReadingOpen)
        {
            book.ActiveBookUI.Visible = !book.ActiveBookUI.Visible;
        }
        else
        {
            book.OpenInWorkstation(pinnedPage);
            //book.ActiveBookUI.Visible = true;
            //book.ActiveBookUI.BookRootControl.Position = book.ActiveBookUI.BookRootControl.Size;
        }
    }
    //
    // End of book overlay Implementation
    public void CreateOverlay()
    {
        //spawn labels at the correct intreval in x and y direction
        //use controll labels that are anchored to a specific point in 3d space and then move them
        Vector3 startingPosition = new Vector3(starMapGrid.GlobalPosition.X - starMapGrid.Scale.X * 2.0f, starMapGrid.GlobalPosition.Y - starMapGrid.Scale.Y * 2.0f+0.4f, 0);
        //start with x
        for (int i = 0; i < starMapGrid.Scale.X; i++)
        {
            GridLabel label = new GridLabel();
            label.Label = new Label();
            label.Label.Text = ((char)(65 + i)).ToString();
            //Label.Label
            //ANCHOR
            label.WorldPosition = startingPosition + i * new Vector3(starMapGrid.GridSize, 0, 0);
            label.Label.Size = new Vector2(10, 10);
            label.Orientation = "X";
            GridOverlay.AddChild(label.Label);
            gridLabels.Add(label);
        }
        for (int i = 0; i < starMapGrid.Scale.Y; i++)
        {
            GridLabel label = new GridLabel();
            label.Label = new Label();
            label.Label.Text = i.ToString();
            //Label.Label
            //ANCHOR
            label.WorldPosition = startingPosition + i * new Vector3(0, starMapGrid.GridSize, 0);
            label.Label.Size = new Vector2(10, 10);
            label.Orientation = "Y";
            GridOverlay.AddChild(label.Label);
            gridLabels.Add(label);
        }
    }


    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        //move cam according to where mouse is might rework into a diffrent type of mouse movement
        if (!OperateStarMap) return;

        if (OperateStarMap && mouseCameraMovement)
        {
            //picking up stars


            starHolder.Position = camera.ProjectPosition(GetViewport().GetMousePosition(),9);
            gridLabel.Position = GetViewport().GetMousePosition()+new Vector2(-25,0) ;
            holdingStarLabel.Position = GetViewport().GetMousePosition() + new Vector2(-25, 0);
            holdingStarLabel.Position += new Vector2(100, 0);
            gridLabel.Position += new Vector2(100, 50);
            //pickup
            if (InputManager.Instance.MouseLeftJustPressed && currentlyHoveringStar && CurrentlyHeldStar == null)
            {

                CurrentlyHeldStar = ConstellationManager.Stars[currentHoverinStarIndex];
                string[] parts = ((ConstellationManager.Stars[currentHoverinStarIndex] as StarPrototype).TypeOfStar).ToString().Split("_");
                holdingStarLabel.Text = "Held star: " + parts[0] + " " + parts[1];
                InputManager.Instance.MouseLeftJustPressed = false;



            }
            else if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar != null)
            {

                Vector3 mouseToStar = camera.ProjectPosition(GetViewport().GetMousePosition(), 10);
                CurrentlyHeldStar.GlobalPosition = mouseToStar;
                (CurrentlyHeldStar.GetParent() as ConstellationManager).CheckCorrectPosition((CurrentlyHeldStar as StarPrototype).StarIndex);
                CurrentlyHeldStar = null;
                InputManager.Instance.MouseLeftJustPressed = false;
                holdingStarLabel.Text = "";
                holdingStarLabel.Size = new Vector2(10, 10);
                Color newColor = (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor;
                newColor.A = 0;
                (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
            }

            //setting held stars ro correct position
            float zoomDiff = camera.Size / MinZoom;
            if (zoomDiff == 0) zoomDiff = 1;

            //move grid lables
            if (OperateStarMap)
            {
                foreach (var gL in gridLabels)
                {
                    if (gL.Orientation == "X")
                    {

                        Vector2 unprojectedPositionChanger = camera.UnprojectPosition(camera.GlobalPosition) - camera.UnprojectPosition(gL.WorldPosition);
                        unprojectedPositionChanger.Y = 0;
                        gL.Label.Position = new Vector2(150 / zoomDiff, GetViewport().GetVisibleRect().Size.Y * 0.45f) - unprojectedPositionChanger + GetViewport().GetVisibleRect().Size * 0.5f;
                    }
                    if (gL.Orientation == "Y")
                    {
                        Vector2 unprojectedPositionChanger = camera.UnprojectPosition(camera.GlobalPosition) - camera.UnprojectPosition(gL.WorldPosition);
                        unprojectedPositionChanger.X = 0;
                        gL.Label.Position = new Vector2(-GetViewport().GetVisibleRect().Size.X * 0.45f, -150 / zoomDiff) - unprojectedPositionChanger + GetViewport().GetVisibleRect().Size * 0.5f;
                    }


                }
            }

            if (CurrentlyHeldStar != null)
            {

                Vector3 mouseToStar = camera.ProjectPosition(GetViewport().GetMousePosition(), 10);
                CurrentlyHeldStar.GlobalPosition = mouseToStar;
                //could cause performance issues later
                //loop and check if the mouse is close to the current constellation and held stars position

                //if there is multiple check which on eis closest amd onlt show that one
                Array<int> multiIndexes = new Array<int>();
                for(int i = 0; i < constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectStars.Count; i++) 
                {
                    if (constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectStars[i] == (CurrentlyHeldStar as StarPrototype).TypeOfStar)
                    {
                        multiIndexes.Add(i);
                    }
                }

                if(multiIndexes.Count == 1) 
                {
                    Vector2 starPosition = constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectPositions[multiIndexes[0]];
                    Color newColor = (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor;
                    if ((new Vector3(starPosition.X, starPosition.Y, -9)).DistanceTo(starHolder.Position) < 1.0f)
                    {
                        //100 opacity

                        newColor.A = 1;
                        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    }
                    else if ((new Vector3(starPosition.X, starPosition.Y, -9)).DistanceTo(starHolder.Position) < 5.0f)
                    {
                        //75 opacity
                        newColor.A = 0.35f;
                        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    }
                    else
                    {
                        //0 opacity
                        newColor.A = 0.25f;
                        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    }
                }
                else if(multiIndexes.Count > 1)
                {
                    int closestIndex = 0;
                    for(int i = 1; i < multiIndexes.Count; i++)
                    {
                        Vector2 starPositionCurrent = constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectPositions[multiIndexes[i]];
                        Vector2 starPositionClosest = constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectPositions[multiIndexes[closestIndex]];
                        float currentDistance = (new Vector3(starPositionCurrent.X, starPositionCurrent.Y, -9)).DistanceTo(starHolder.Position);
                        float closestDistance = (new Vector3(starPositionClosest.X, starPositionClosest.Y, -9)).DistanceTo(starHolder.Position);
                        
                        if(currentDistance < closestDistance) closestIndex = i;
                    }

                    Vector2 starPosition = constellations[GameProgression.Instance.GetCurrentConstellation()].CorrectPositions[multiIndexes[closestIndex]];
                    Color newColor = (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor;
                    if ((new Vector3(starPosition.X, starPosition.Y, -9)).DistanceTo(starHolder.Position) < 2)
                    {
                        //100 opacity

                        newColor.A = 1;
                        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    }
                    //else if ((new Vector3(starPosition.X, starPosition.Y, -9)).DistanceTo(starHolder.Position) < 5)
                    //{
                    //    //25 opacity
                    //    newColor.A = 0.25f;
                    //    (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    //}
                    else
                    {
                        //0 opacity
                        newColor.A = 0.1f;
                        (starHolder.Mesh.SurfaceGetMaterial(0) as StandardMaterial3D).AlbedoColor = newColor;
                    }
                }


                
               
            }


            //zoom
            if (InputManager.Instance.ScrollWheelUp)
            {
                InputManager.Instance.ScrollWheelUp = false;
                if (camera.Size > MinZoom)
                {
                    camera.Size -= 1f;
                }
            }
            if (InputManager.Instance.ScrollWheelDown)
            {
                InputManager.Instance.ScrollWheelDown = false;
                if (camera.Size < maxZoom)
                {
                    camera.Size += 1f;
                }
            }



            //drag the camera with the mouse and pick up stars
            if (InputManager.Instance.MouseRightJustPressed )
            {
                dragScreen = true;
                lastFramesMousePos = GetViewport().GetMousePosition();
            }
            else if (InputManager.Instance.MouseRightReleased)
            {

                dragScreen = false;
            }
            //drag the camera
            if (dragScreen)
            {
                Vector2 newFramesMousePos = GetViewport().GetMousePosition();
                Vector2 movement = newFramesMousePos - lastFramesMousePos;
                lastFramesMousePos = newFramesMousePos;

                camera.GlobalPosition += new Vector3(-movement.X * 0.01f * zoomDiff, movement.Y * 0.01f * zoomDiff, 0);

            }

           
            


            Vector3 projectMouse = camera.ProjectPosition(GetViewport().GetMousePosition(), 10);
            currentGrid = starMapGrid.GridPosition(currentGrid, new Vector2(projectMouse.X, projectMouse.Y));
            gridLabel.Text = "Grid: " + starMapGrid.GridSquares[currentGrid].Designation;
        }

        //WASD code
        if (OperateStarMap && !mouseCameraMovement)
        {
            if (InputManager.Instance.MoveFasterPressed)
            {
                cameraSpeedFaster = 0.04f;
            }

            if (InputManager.Instance.MoveLeftPressed)
            {
                camera.Position -= new Vector3(cameraSpeed + cameraSpeedFaster, 0, 0);
            }
            if (InputManager.Instance.MoveForwardPressed)
            {
                camera.Position += new Vector3(0, cameraSpeed + cameraSpeedFaster, 0);
            }
            if (InputManager.Instance.MoveRightPressed)
            {
                camera.Position += new Vector3(cameraSpeed + cameraSpeedFaster, 0, 0);
            }
            if (InputManager.Instance.MoveBackwardPressed)
            {
                camera.Position -= new Vector3(0, cameraSpeed + cameraSpeedFaster, 0);
            }

            currentGrid = starMapGrid.GridPosition(currentGrid, new Vector2(camera.GlobalPosition.X, camera.GlobalPosition.Y));
            gridLabel.Text = "Grid: " + starMapGrid.GridSquares[currentGrid].Designation;
        }
        if (OperateStarMap)
        {
            ClampCameraToMap();
        }
        cameraSpeedFaster = 0;

        if (InputManager.Instance.PreviousPressed && CurrentlyHeldStar == null)
        {
            InputManager.Instance.PreviousPressed = false;
            //starHolder.Visible = !starHolder.Visible;
            
            //open book
            //foreach (Book book in bookTable.PlacedBooks)
            //{
            //    ToggleBook(book);
            //}
        }
        if(InputManager.Instance.TabMenuPressed)
        {
            //bookTable?.workArea?.ToggleStarmapNotes();
            InputManager.Instance.TabMenuPressed = false;
        }
        if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar == null)
        {

            rayCast.ForceRaycastUpdate();
            if (rayCast.IsColliding())
            {
                //GD.Print("picking up");
                Node3D parent = ((rayCast.GetCollider() as Area3D).GetParent().GetParent() as Node3D);

                CurrentlyHeldStar = parent;
                string[] parts = ((parent as StarPrototype).TypeOfStar).ToString().Split("_");
                holdingStarLabel.Text = "Held star: " + parts[0] + " " + parts[1];

            }



        }
        else if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar != null && !mouseCameraMovement)
        {
            (CurrentlyHeldStar.GetParent() as ConstellationManager).CheckCorrectPosition((CurrentlyHeldStar as StarPrototype).StarIndex);
            CurrentlyHeldStar = null;
            holdingStarLabel.Text = "";

        }
        if (CurrentlyHeldStar != null  && !mouseCameraMovement)
        {
            Vector3 newPosition = camera.GlobalPosition;
            newPosition.Z = CurrentlyHeldStar.GlobalPosition.Z;
            CurrentlyHeldStar.GlobalPosition = newPosition;
        }
    }

    public void StarMapExit()
    {
        mousePositionWhenExiting = GetViewport().GetMousePosition();
        //(drawSystem as CanvasDraw).InDrawMode = false;
        //(drawSystem as CanvasDraw).Menu.Visible = false;
        //starHolder.Visible = false;
        //currentlyDrawing = false;
        GridOverlay.Visible = false;
        OperateStarMap = false;
        //if (storedBookContainer != null)
        //{
        //    storedBookContainer.Visible = false;
        //}
        //bookTable?.CloseAllBooks();
        //bookTable?.WorkArea?.CloseNotesUI();
        CelestialBook.CloseReadingUI();
        StarmapUI.Visible = false;
        camera.Current = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;

    }

    public void StarMapEnter()
    {
        Input.MouseMode = Input.MouseModeEnum.Confined;
        GridOverlay.Visible = true;
        OperateStarMap = true;
        camera.Current = true;
        //starHolder.Visible = true;
        ToggleBook(CelestialBook);
        //if (storedBookContainer != null)
        //{
        //    storedBookContainer.Visible = true;
        //}

        //RefreshBookButtons();
        StarmapUI.Visible = true;
       

        GetViewport().WarpMouse(mousePositionWhenExiting);
    }
    private void ClampCameraToMap()
    {
        if (camera == null)
        {
            return;
        }
        Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
        float aspect = viewportSize.Y > 0 ? viewportSize.X / viewportSize.Y : 16f / 9f;

        float halfViewHeight = camera.Size * 0.5f;
        float halfViewWidth = halfViewHeight * aspect;

        float minX = mapMinBounds.X + halfViewWidth;
        float maxX = mapMaxBounds.X - halfViewWidth;
        float minY = mapMinBounds.Y + halfViewHeight;
        float maxY = mapMaxBounds.Y - halfViewHeight;


        if (minX > maxX)
        {
            minX = maxX = (mapMinBounds.X + mapMaxBounds.X) * 0.5f;
        }
        if (minY > maxY)
        {
            minY = maxY = (mapMinBounds.Y + mapMaxBounds.Y) * 0.5f;
        }

        Vector3 pos = camera.GlobalPosition;
        pos.X = Mathf.Clamp(pos.X, minX, maxX);
        pos.Y = Mathf.Clamp(pos.Y, minY, maxY);
        camera.GlobalPosition = pos;
    }
    public override void _PhysicsProcess(double delta)
    {

        base._PhysicsProcess(delta);
        if (!mouseCameraMovement)
        {
            Vector3 pos1 = new Vector3();
            Vector3 pos2 = new Vector3();
            pos1 = (camera.GetChild(0) as MeshInstance3D).GlobalPosition;
            pos2 = (camera.GetChild(1) as MeshInstance3D).GlobalPosition;
            rayCast.GlobalPosition = pos1;
            rayCast.TargetPosition = new Vector3(0, 0, pos2.Z);
            //RayCast.ExcludeParent = true;
            rayCast.CollideWithAreas = true;
            rayCast.DebugShapeCustomColor = new Color(1, 0, 0, 1);
            rayCast.DebugShapeThickness = 1;
        }




    }

    public void MouseEnteredStar(int StarIndex, int ConstellationIndex)
    {
        currentlyHoveringStar = true;
        currentHoverinStarIndex = StarIndex;
        currentHoveringConstellationIndex = ConstellationIndex;
    }

    public void MouseExitedStar(int StarIndex, int ConstellationIndex)
    {
        currentlyHoveringStar = false;
        currentHoverinStarIndex = 0;
        currentHoveringConstellationIndex = 0;

    }


}
