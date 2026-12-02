using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Linq;
using static Godot.BaseButton;
//using System.Numerics;


public partial class StarMapPrototype1 : Node3D
{
    [ExportCategory("Refrences")]
    [Export]
    Grid StarMapGrid;
    [Export]
    Camera3D Camera;
    [Export]
    Label GridLabel;
    [Export]
    Label HoldingStarLabel;
    [Export]
    Sprite2D StarHolder;
    [Export]
    Node2D DrawSystem;
    [Export]
    public ConstellationManager ConstellationManager;
    [ExportCategory("Variables")]
   
    int CurrentHoveringStar = -1;
    bool CurrentlyHoveringStar = false;
    [Export]
    public Node3D CurrentlyHeldStar = null;
    RayCast3D RayCast;
    
    bool MouseCameraMovement = true;
    public bool OperateStarMap = false;
    bool CurrentlyDrawing = false;
    int CurrentGrid = 44+7;
    float CameraSpeed = 0.06f;
    float CameraSpeedFaster = 0.04f;

    int CurrentHoverinStarIndex = 0;
    int CurrentHoveringConstellationIndex = 0;

    Array<Constellation> Constellations = new Array<Constellation>();
   
    int SideOfScreen = 1; //1 for right and -1 for left
    bool DragScreen = false;

    Vector2 LastFramesMousePos = new Vector2();

    Vector2 MousePositionWhenExiting = new Vector2();
    float MaxZoom = 26f;
    float MinZoom = 13f;
    [Export]
    bool Lmb = false;
    public override void _Ready()
    {
        RayCast = new RayCast3D();
        AddChild(RayCast);

        var NodeArray = FindChildren("*Constellation*");
        
        foreach (var node in NodeArray)
        {
            if(node.Name != "ConstellationManager")
            {
                Constellations.Add(node as Constellation);
            }
            
        }
        MousePositionWhenExiting = GetViewport().GetVisibleRect().Size * 0.5f;

        Input.MouseMode = Input.MouseModeEnum.Captured;

        //checks if this is the correct start position
 
        CurrentGrid = (int)(StarMapGrid.GridSquares.Count() - 1) / 2 + (int)(StarMapGrid.scale.X)/2;
        //CurrentGrid = TemporaryGrid.GridPosition(CurrentGrid, new Vector2(GetNode<Camera3D>("Camera3D").GlobalPosition.X, GetNode<Camera3D>("Camera3D").GlobalPosition.Y));
        
        //sets the labels to show the current grid and star thats held
        GridLabel.Text = "Grid: " + StarMapGrid.GridSquares[CurrentGrid].Designation;
        HoldingStarLabel.Text = "";
       
        //sets camera position to middle of the starting grid
       Camera.GlobalPosition = new Vector3(StarMapGrid.GridSquares[CurrentGrid].BLCorner.X, StarMapGrid.GridSquares[CurrentGrid].BLCorner.Y, 0) + new Vector3(0.5f, 0.5f, 0);
        GameEvents.Instance.StarmapEnded += StarMapExit;
        GameEvents.Instance.StarmapStarted += StarMapEnter;
        GameEvents.Instance.MouseEnteredStar += MouseEnteredStar;
        GameEvents.Instance.MouseExitedStar += MouseExitedStar;
        if (MouseCameraMovement)
        {
            (Camera.GetChild(0) as MeshInstance3D).Visible = false;
            (Camera.GetChild(1) as MeshInstance3D).Visible = false;
        }
    }

    

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        //move cam according to where mouse is might rework into a diffrent type of mouse movement
        if (!OperateStarMap) return;

        if (OperateStarMap && MouseCameraMovement)
        {
            //picking up stars
            if(GetViewport().GetMousePosition().X > GetViewport().GetVisibleRect().Size.X / 2 && SideOfScreen != -1)
            {
                SideOfScreen = -1;
                HoldingStarLabel.Position = new Vector2(-100- HoldingStarLabel.Size.X, 0);
                GridLabel.Position = new Vector2(-200, 50);
                StarHolder.FlipH = true;

            }else if(GetViewport().GetMousePosition().X < GetViewport().GetVisibleRect().Size.X / 2 && SideOfScreen != 1)
            {
                SideOfScreen = 1;
                StarHolder.FlipH = false;
                HoldingStarLabel.Position = new Vector2(100, 0);
                GridLabel.Position = new Vector2(100, 50);
            }
            StarHolder.Position = GetViewport().GetMousePosition() + new Vector2(50*SideOfScreen, 0);
            //pickup
            if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHoveringStar && CurrentlyHeldStar == null)
            {
             
                CurrentlyHeldStar = ConstellationManager.Stars[CurrentHoverinStarIndex];
                string[] Parts = ((ConstellationManager.Stars[CurrentHoverinStarIndex] as StarPrototype).TypeOfStar).ToString().Split("_");
                HoldingStarLabel.Text = "Held star: " + Parts[0] + " " + Parts[1];
                InputManager.Instance.MouseLeftJustPressed = false;
                if (SideOfScreen == -1)
                {
                    
                    HoldingStarLabel.Position = new Vector2(-100 - HoldingStarLabel.Size.X, 0);

                }


            }
            else if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar != null && !CurrentlyDrawing)
            {
                
                Vector3 MouseToStar = Camera.ProjectPosition(GetViewport().GetMousePosition(), 10);
                CurrentlyHeldStar.GlobalPosition = MouseToStar;
                (CurrentlyHeldStar.GetParent() as ConstellationManager).CheckCorrectPosition((CurrentlyHeldStar as StarPrototype).StarIndex);
                CurrentlyHeldStar = null;
                InputManager.Instance.MouseLeftJustPressed = false;
                HoldingStarLabel.Text = "";
                HoldingStarLabel.Size = new Vector2(10, 10);
            }
            
            //setting held stars ro correct position
            float ZoomDiff = Camera.Size / MinZoom;
            if (ZoomDiff == 0) ZoomDiff = 1;
            if (CurrentlyHeldStar != null)
            {
               
                Vector3 MouseToStar = Camera.ProjectPosition(GetViewport().GetMousePosition(), 10) + new Vector3(1 * SideOfScreen * ZoomDiff,-0.15f,0);
                CurrentlyHeldStar.GlobalPosition = MouseToStar;
            }
            //zoom
            if (InputManager.Instance.ScrollWheelUp)
            {
                InputManager.Instance.ScrollWheelUp = false;
                if (Camera.Size > MinZoom)
                {
                    Camera.Size -= 1f;
                }
            }
            if (InputManager.Instance.ScrollWheelDown)
            {
                InputManager.Instance.ScrollWheelDown = false;
                if (Camera.Size < MaxZoom)
                {
                    Camera.Size += 1f;
                }
            }


            //drag the camera with the mouse and pick up stars
            if (InputManager.Instance.MouseRightJustPressed && !CurrentlyHoveringStar)
            {
                DragScreen = true;
                LastFramesMousePos = GetViewport().GetMousePosition();
            }
            else if (InputManager.Instance.MouseRightReleased)
            {
                
                DragScreen = false;
            }
            //drag the camera
            if (DragScreen && !CurrentlyDrawing)
            {
                Vector2 NewFramesMousePos = GetViewport().GetMousePosition();
                Vector2 Movement = NewFramesMousePos-LastFramesMousePos;
                LastFramesMousePos = NewFramesMousePos;
                
                Camera.GlobalPosition += new Vector3(-Movement.X*0.01f*ZoomDiff, Movement.Y * 0.01f * ZoomDiff, 0);

            }
            Vector3 ProjectMouse = Camera.ProjectPosition(GetViewport().GetMousePosition(), 10);
            CurrentGrid = StarMapGrid.GridPosition(CurrentGrid, new Vector2(ProjectMouse.X, ProjectMouse.Y));
            GridLabel.Text = "Grid: " + StarMapGrid.GridSquares[CurrentGrid].Designation;
        }

            //WASD code
            if (OperateStarMap && !MouseCameraMovement)
        {
            if (InputManager.Instance.MoveFasterPressed)
            {
                CameraSpeedFaster = 0.04f;
            }

            if (InputManager.Instance.MoveLeftPressed)
            {
                Camera.Position -= new Vector3(CameraSpeed + CameraSpeedFaster, 0, 0);
            }
            if (InputManager.Instance.MoveForwardPressed)
            {
                Camera.Position += new Vector3(0, CameraSpeed + CameraSpeedFaster, 0);
            }
            if (InputManager.Instance.MoveRightPressed)
            {
                Camera.Position += new Vector3(CameraSpeed + CameraSpeedFaster, 0, 0);
            }
            if (InputManager.Instance.MoveBackwardPressed)
            {
                Camera.Position -= new Vector3(0, CameraSpeed + CameraSpeedFaster, 0);
            }

            CurrentGrid = StarMapGrid.GridPosition(CurrentGrid, new Vector2(Camera.GlobalPosition.X, Camera.GlobalPosition.Y));
            GridLabel.Text = "Grid: " + StarMapGrid.GridSquares[CurrentGrid].Designation;
        }
        CameraSpeedFaster = 0;

        if (InputManager.Instance.ChangeToDrawingModePressed && CurrentlyHeldStar == null)
        {
            CurrentlyDrawing = !CurrentlyDrawing;
            StarHolder.Visible = !StarHolder.Visible;
        }

        if (InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar == null && !CurrentlyDrawing)
        {
            
            RayCast.ForceRaycastUpdate();
            if (RayCast.IsColliding())
            {
                //GD.Print("picking up");
                Node3D Parent = ((RayCast.GetCollider() as Area3D).GetParent().GetParent() as Node3D);

                CurrentlyHeldStar = Parent;
                string[] Parts = ((Parent as StarPrototype).TypeOfStar).ToString().Split("_");
                HoldingStarLabel.Text = "Held star: " +Parts[0] + " " + Parts[1];

            }
            
            
            
        }
        else if(InputManager.Instance.MouseLeftJustPressed && CurrentlyHeldStar != null && !CurrentlyDrawing && !MouseCameraMovement)
        {
            (CurrentlyHeldStar.GetParent() as ConstellationManager).CheckCorrectPosition((CurrentlyHeldStar as StarPrototype).StarIndex);
            CurrentlyHeldStar = null;
            HoldingStarLabel.Text = "";

        }
        if(CurrentlyHeldStar != null && !CurrentlyDrawing && !MouseCameraMovement)
        {
            Vector3 NewPosition = Camera.GlobalPosition;
            NewPosition.Z = CurrentlyHeldStar.GlobalPosition.Z;
            CurrentlyHeldStar.GlobalPosition = NewPosition;
        }
    }

    public void StarMapExit()
    {
        MousePositionWhenExiting = GetViewport().GetMousePosition();
        (DrawSystem as CanvasDraw).InDrawMode = false;
        (DrawSystem as CanvasDraw).Menu.Visible = false;
        StarHolder.Visible = false;
        CurrentlyDrawing = false;
        OperateStarMap = false;
        Camera.Current = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
        
    }

    public void StarMapEnter()
    {
        Input.MouseMode = Input.MouseModeEnum.Confined;
        OperateStarMap = true;
        Camera.Current = true;
        StarHolder.Visible = true;
        GetViewport().WarpMouse(MousePositionWhenExiting);
    }

    public override void _PhysicsProcess(double delta)
    {
    
        base._PhysicsProcess(delta);
        if (!MouseCameraMovement)
        {
            Vector3 Pos1 = new Vector3();
            Vector3 Pos2 = new Vector3();
            Pos1 = (Camera.GetChild(0) as MeshInstance3D).GlobalPosition;
            Pos2 = (Camera.GetChild(1) as MeshInstance3D).GlobalPosition;
            RayCast.GlobalPosition = Pos1;
            RayCast.TargetPosition = new Vector3(0, 0, Pos2.Z);
            //RayCast.ExcludeParent = true;
            RayCast.CollideWithAreas = true;
            RayCast.DebugShapeCustomColor = new Color(1, 0, 0, 1);
            RayCast.DebugShapeThickness = 1;
        }
        
        
        

    }

    public void MouseEnteredStar(int StarIndex, int ConstellationIndex)
    {
        CurrentlyHoveringStar = true;
        CurrentHoverinStarIndex = StarIndex;
        CurrentHoveringConstellationIndex = ConstellationIndex;
    }

    public void MouseExitedStar(int StarIndex, int ConstellationIndex)
    {
        CurrentlyHoveringStar = false;
        CurrentHoverinStarIndex = 0;
        CurrentHoveringConstellationIndex = 0;

    }


}