using Godot;

public partial class Player : CharacterBody3D
{
    [ExportCategory("References")]

    [Export]
    public Camera3D PlayerCamera;
    [Export]
    public InteractionRay PlayerInteractor;

    [Export]
    public Marker3D CarryObjectMarker;
  

    [Export]
    public CanvasLayer PauseMenu;

    [Export]
    public CanvasLayer PlayerUI;

    [Export]
    public RichTextLabel PlayerInteractLabel;
    [Export]
    public RichTextLabel PlayerPickupLabel;

    [ExportCategory("Variables")]
    [Export]
    public float Speed { get; set; } = 5.0f;
    [Export]
    public float JumpVelocity { get; set; } = 4.5f;
    [Export]
    public float MouseSensitivity { get; set; } = 0.002f;


    private IPickable heldItem = null;

    public bool IsReading = false;
    public bool IsOperatingStarmap = false;
  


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
        if (IsReading || IsOperatingStarmap || PauseMenu.Visible)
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
        if (PlayerInteractor.IsLookingAtSomething||heldItem!=null)
        {
            if (heldItem != null)
            {
                PlayerInteractLabel.Visible = true;
                PlayerInteractLabel.Text = "Press F to interact with held item";
                PlayerPickupLabel.Visible = true;
                if (PlayerInteractor.CurrentSnapSlot != null)
                {
                    PlayerPickupLabel.Text = "Press LMB to place held item";
                }
                else
                {
                    PlayerPickupLabel.Text = "Press LMB to drop held item";
                   
                }
               
                
            }
            else
            {
                PlayerInteractLabel.Visible = false;
                PlayerPickupLabel.Visible = false;
            }

            if(heldItem==null&&PlayerInteractor.CurrentInteractable!=null)
            {
                PlayerInteractLabel.Visible = true;
                PlayerInteractLabel.Text = "Press F to interact with item";
            }

            if (heldItem == null && PlayerInteractor.CurrentPickable != null)
            {
                PlayerPickupLabel.Visible = true;
                PlayerPickupLabel.Text = "Press LMB to pick up item";
            }

        }
        else
        {
            PlayerInteractLabel.Visible = false;
            PlayerPickupLabel.Visible = false;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion eventMouseMotion)
        {
            if (IsReading || IsOperatingStarmap || PauseMenu.Visible)
            {

            }
            else
            {
                RotateY(-eventMouseMotion.Relative.X * MouseSensitivity);
                PlayerCamera.RotateX(-eventMouseMotion.Relative.Y * MouseSensitivity);
                Vector3 vec = new Vector3(Mathf.Clamp(PlayerCamera.Rotation.X, -Mathf.DegToRad(80), Mathf.DegToRad(80)), PlayerCamera.Rotation.Y, PlayerCamera.Rotation.Z);
                PlayerCamera.Rotation = vec;
            }

        }
        if (InputManager.Instance.MouseLeftJustPressed)
        {
            if (IsReading || IsOperatingStarmap || PauseMenu.Visible)
            {
                return;

            }
            var snapSlot = PlayerInteractor.GetSnapSlot();


            if (heldItem == null)
            {
                PickUpObject(PlayerInteractor.GetPickable());
            }
            else if (snapSlot != null)
            {

                PlaceHeldObject(snapSlot);
            }
            else
            {
                DropHeldObject();
            }

        }
        if (InputManager.Instance.InteractPressed)
        {
            if (PauseMenu.Visible)
            {
                return;
            }
            if (IsReading)
            {

                StopReading();

                return;

            }
            if (IsOperatingStarmap)
            {
                StopOperatingStarmap();
                return;
            }
            if (heldItem == null)
            {
                PlayerInteractor.Interact();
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
            if (IsReading)
            {
                StopReading();

                return;
            }
            if (IsOperatingStarmap)
            {
                StopOperatingStarmap();
                return;
            }
            if (PauseMenu.Visible)
            {
                var pause = (PauseMenu)PauseMenu;
                pause.OnResumePressed();
                return;

            }
            PauseMenu.Visible = true;

            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        //show the menu describing inputs
      

    }


    //----------------------------
    //General interaction code


    //-----------------------------
    //Starmap code
    public void StartOperatingStarmap()
    {
        IsOperatingStarmap = true;
        PlayerUI.Visible = false;
        //(GetParent().GetNode<Node3D>("StarMapPrototype1") as StarMapPrototype1).OperateStarMap = true;
        //GetParent().GetNode<Node3D>("StarMapPrototype1").GetNode<Camera3D>("Camera3D").Current = true;
      
    }
    public void StopOperatingStarmap()
    {
        GameEvents.Instance.EmitStarmapEnded();
        PlayerUI.Visible = true;
        IsOperatingStarmap = false;
        

    }


    //---------------------------
    //Reading code
    public void StartReading()
    {
        PlayerUI.Visible = false;
        IsReading = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void StopReading()
    {
        GameEvents.Instance.EmitReadingEnded();
        PlayerUI.Visible = true;
        IsReading = false;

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


        item.OnPickUp(CarryObjectMarker);
        if (item.CanPickUp)
        {
            heldItem = item;
        }

    }
    public void PlaceHeldObject(SnapSlot slot)
    {
        if (heldItem == null || slot == null)
        {
            return;
        }

        heldItem.OnPlace(slot);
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
