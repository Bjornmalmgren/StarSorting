using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[ExportCategory("References")]

    [Export]
    public Camera3D playerCamera;
    [Export]
    public InteractionRay playerInteractor;

    [Export]
    public Marker3D carryObjectMarker;
    [Export]
    public CanvasLayer Keyboard;

    [Export]
    public CanvasLayer PauseMenu;

    [Export]
    public CanvasLayer Crosshair;

    [ExportCategory("Variables")]
    [Export]
    public float Speed { get; set; } = 5.0f;
    [Export]
    public float JumpVelocity { get; set; } = 4.5f;
    [Export]
	public  float mouseSensitivity { get; set; } = 0.002f;

   
	private IPickable heldItem = null;

	public bool isReading = false;
    public bool isOperatingStarmap = false;
    public bool tabMenuOpen = true;



    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        GameEvents.Instance.ReadingStarted += StartReading;
        GameEvents.Instance.StarmapStarted += StartOperatingStarmap;
    }
    public override void _ExitTree()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingStarted -= StartReading;
            GameEvents.Instance.StarmapStarted -= StartOperatingStarmap;
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        if (isReading||isOperatingStarmap||tabMenuOpen||PauseMenu.Visible)
        {
            return;
        }
        Vector3 velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }


        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * Speed;
            velocity.Z = direction.Z * Speed;

        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion eventMouseMotion)
        {
            if (isReading || isOperatingStarmap || tabMenuOpen|| PauseMenu.Visible)
            {
               
            }
            else
            {
                RotateY(-eventMouseMotion.Relative.X * mouseSensitivity);
                playerCamera.RotateX(-eventMouseMotion.Relative.Y * mouseSensitivity);
                Vector3 vec = new Vector3(Mathf.Clamp(playerCamera.Rotation.X, -Mathf.DegToRad(80), Mathf.DegToRad(80)), playerCamera.Rotation.Y, playerCamera.Rotation.Z);
                playerCamera.Rotation = vec;
            }
           
        }
        if (InputManager.Instance.MouseLeftJustPressed)
        {
            if (isReading || isOperatingStarmap||PauseMenu.Visible)
            {
                return;

            }
            var snapSlot = playerInteractor.GetSnapSlot();
            if(snapSlot!=null)
            {
                GD.Print("Snapslot exists");
            }

            if (heldItem == null)
            {
                PickUpObject(playerInteractor.GetPickable());
            }
            else if (snapSlot != null)
            {
                GD.Print($"Success! Aiming at SnapSlot: {snapSlot.Name} while holding an item!");
               // PlaceHeldObject();
            }
            else
            {
                DropHeldObject();
            }

        }
        if (InputManager.Instance.InteractPressed)
        {
            if(PauseMenu.Visible)
            {
                return;
            }
            if(isReading)
            {
              
                StopReading();
               
                return;
                
            }
            if (isOperatingStarmap)
            {
                StopOperatingStarmap();
                return;
            }
            if (heldItem == null)
            {
                playerInteractor.Interact();
               // GD.Print("tried to interact");
            }
            else
            {
                
                if (heldItem is IInteractable interactable)
                {
                    interactable.Interact();
                }

            }

        }
        if (InputManager.Instance.OpenMenuPressed)
        {
            if(isReading)
            {
                StopReading();
             
                return;
            }
            if(isOperatingStarmap)
            {
                StopOperatingStarmap();
                return;
            }
            if(PauseMenu.Visible)
            {
                PauseMenu.Visible = false;
                Input.MouseMode = Input.MouseModeEnum.Captured;
                return;

            }
            PauseMenu.Visible = true;

            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        //show the menu describing inputs
        if (InputManager.Instance.TabMenuPressed && !isReading && !isOperatingStarmap)
        {
            InputManager.Instance.TabMenuPressed = false;
            tabMenuOpen = !Keyboard.Visible;
            Keyboard.Visible = !Keyboard.Visible;
            
        }

    }


    //----------------------------
    //General interaction code

  
    //-----------------------------
    //Starmap code
    public void StartOperatingStarmap()
    {
        isOperatingStarmap = true;
        Crosshair.Visible= false; 
        //(GetParent().GetNode<Node3D>("StarMapPrototype1") as StarMapPrototype1).OperateStarMap = true;
        //GetParent().GetNode<Node3D>("StarMapPrototype1").GetNode<Camera3D>("Camera3D").Current = true;
        GD.Print("Tried operating starmap");
    }
    public void StopOperatingStarmap()
    {
        GameEvents.Instance.EmitStarmapEnded();
        Crosshair.Visible = true;
        isOperatingStarmap = false;
        GD.Print("Tried leaving starmap");

    }


    //---------------------------
    //Reading code
    public void StartReading()
    {
        Crosshair.Visible = false;
        isReading = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void StopReading()
    {
        GameEvents.Instance.EmitReadingEnded();
        Crosshair.Visible = true;
        isReading = false;

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
	//-------------------------
	//pickup code
    public void PickUpObject(IPickable item)
	{
		if (item == null)
		{
			return;
		}

        
        item.OnPickUp(carryObjectMarker);
        if (item.CanPickUp)
        {
            heldItem = item;
        }
       
    }
    public void PlaceHeldObject()
    {
        if (heldItem == null) return;

      
        heldItem = null;
    }
    public void DropHeldObject()
    {
        if (heldItem == null) return;

        heldItem.OnDrop();
        heldItem = null;
 
    }
    //---------------
    private void OpenPauseMenu()
    {
        PauseMenu.Visible = true;
    }



}
