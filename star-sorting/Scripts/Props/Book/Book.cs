using Godot;
using Godot.Collections;
//using static System.Runtime.InteropServices.JavaScript.JSType;

[Tool]
[GlobalClass]
public partial class Book : RigidBody3D, IInteractable, IPickable
{

    [ExportCategory("BookData")]
    [Export]
    public BookData Data;
    [ExportCategory("References")]
    [Export] private CollisionShape3D physicsCollision;
    [Export] private CollisionShape3D areaCollision;
    [Export] private PackedScene bookReaderScene;
    [Export] private Node3D modelPivot;
    [Export] private Area3D interactableArea;
   
   // [Export]
   // private Label3D interactPrompt;

    [ExportCategory("Parameters")]
    [Export]
    public Vector3 ModelRotationDegrees { get; set; } = Vector3.Zero;
    [Export]
    public float ModelScale { get; set; } = 1.0f;

    public bool CanInteract { get; set; } = true;
    public bool CanPickUp { get; set; } = true;


    public string PromptMessage => Data?.Title ?? "Book";
    [ExportToolButton("Refresh Book Visuals")]
    public Callable RefreshVisualsButton => Callable.From(UpdateBookVisuals);

    public BookReader ActiveBookUI;
    public bool IsReadingOpen => ActiveBookUI != null;

    private uint defaultCollisionLayer;
    private uint defaultCollisionMask;


    //-------------------------------------------------------------------------------
    //Book specific implementation
    public override void _Ready()
    {



        if (Data != null)
        {
            Data = (BookData)Data.Duplicate();
            UpdateBookVisuals();
        }
        if (Engine.IsEditorHint())
        {
            return;
        }
        defaultCollisionLayer = CollisionLayer;
        defaultCollisionMask = CollisionMask;
        

    }
    public override void _ExitTree()
    {
        if (!Engine.IsEditorHint() && GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingEnded -= CloseReadingUI;
        }
       
    }
    private void UpdateBookVisuals()
    {
        //if node is not ready
        if (modelPivot == null)
        {
            return;
        }

        if (Data == null)
        {
            return;
        }
        if (!string.IsNullOrEmpty(Data.Title))
        {
            Name = Data.Title;
        }

        if (Data.VisualModelScene != null || Data.BookMesh != null)
        {
            foreach (Node child in modelPivot.GetChildren())
            {
                child.QueueFree();
            }
        }

        // 2. Spawn the new visual model
        if (Data.VisualModelScene != null)
        {
            Node3D model = Data.VisualModelScene.Instantiate<Node3D>();
            modelPivot.AddChild(model);
            modelPivot.RotationDegrees = ModelRotationDegrees;
            model.Scale = new Vector3(ModelScale, ModelScale, ModelScale);
            FitCollisionToModel(model);
        }
        else if (Data.BookMesh != null)
        {
            MeshInstance3D meshInstance = new MeshInstance3D { Mesh = Data.BookMesh };
            modelPivot.AddChild(meshInstance);
            modelPivot.RotationDegrees = ModelRotationDegrees;
            meshInstance.Scale = new Vector3(ModelScale, ModelScale, ModelScale);
            FitCollisionToModel(meshInstance);


        }

    }


    //Dynamic collision resizing
    private void FitCollisionToModel(Node modelRoot)
    {

        physicsCollision ??= GetNodeOrNull<CollisionShape3D>("CollisionShape3D");
        areaCollision ??= GetNodeOrNull<CollisionShape3D>("Area3D/CollisionShape3D");

        Aabb combinedAabb = new Aabb();
        bool hasAabb = false;


        CollectMeshAabbs(modelRoot, modelPivot.Transform, ref combinedAabb, ref hasAabb);

        if (!hasAabb) return;


        BoxShape3D box = new BoxShape3D { Size = combinedAabb.Size };
        Vector3 centerOffset = combinedAabb.GetCenter();

        if (physicsCollision != null)
        {
            physicsCollision.Shape = box;
            physicsCollision.Transform = new Transform3D(Basis.Identity, centerOffset);
        }

        if (areaCollision != null)
        {
            areaCollision.Shape = new BoxShape3D { Size = new Vector3(combinedAabb.Size.X * 1.5f, combinedAabb.Size.Y, combinedAabb.Size.Z * 1.5f) };
            // Convert from Book root space to Area3D local space in case Area3D isn't at (0,0,0)
            if (areaCollision.GetParent() is Node3D areaNode)
            {
                areaCollision.Position = areaNode.ToLocal(ToGlobal(centerOffset));
            }
            else
            {
                areaCollision.Position = centerOffset;
            }
        }
    }
    private void CollectMeshAabbs(Node current, Transform3D parentTransform, ref Aabb totalAabb, ref bool hasAabb)
    {
        Transform3D currentTransform = parentTransform;
        if (current is Node3D node3D)
        {
            currentTransform = parentTransform * node3D.Transform;
        }

        if (current is MeshInstance3D meshInstance && meshInstance.Mesh != null)
        {
            // Transform the mesh's local AABB into _modelPivot space
            Aabb meshAabb = currentTransform * meshInstance.GetAabb();
            totalAabb = hasAabb ? totalAabb.Merge(meshAabb) : meshAabb;
            hasAabb = true;
        }

        foreach (Node child in current.GetChildren())
        {
            CollectMeshAabbs(child, currentTransform, ref totalAabb, ref hasAabb);
        }
    }
    //------------------------------------------------------------------------------------
    //IPickable implementation
    public void OnPickUp(Node3D holder)
    {
        if (GetParent() is SnapSlot previousSlot)
        {
            previousSlot.ClearSlot();
        }

        Freeze = true;
        CollisionLayer = 0;
        CollisionMask = 0;
        interactableArea.CollisionLayer = 0;
        interactableArea.CollisionMask = 0;
        HidePrompt();

        Reparent(holder);
        GlobalPosition = holder.GlobalPosition;
        GlobalRotation = holder.GlobalRotation;
    }
    public void OnPlace(SnapSlot slot)
    {
        Freeze = true;


        CollisionLayer = defaultCollisionLayer;
        CollisionMask = defaultCollisionMask;
        interactableArea.CollisionLayer = 2;
        interactableArea.CollisionMask = 2;


        slot.PlaceItem(this);


        Reparent(slot);
        GlobalPosition = slot.GlobalPosition;
        GlobalRotation = slot.GlobalRotation;
    }
    public void OnDrop()
    {
        Reparent(GetTree().CurrentScene);
        Freeze = false;
        interactableArea.CollisionLayer = 2;
        interactableArea.CollisionMask = 2;
        CollisionLayer = defaultCollisionLayer;
        CollisionMask = defaultCollisionMask;
    }
    //--------------------------------------------------------------------------------------
    //IInteractable implementation
    public void Interact()
    {
        GameEvents.Instance.EmitReadingStarted();
        OpenReadingUI(UIMode.FullScreen);


    }

    public void ShowPrompt()
    {
        if (!CanInteract)
        {
            return;
        }
       // interactPrompt.Text = PromptMessage;
       // interactPrompt.Visible = true;
    }

    public void HidePrompt()
    {
        //interactPrompt.Visible = false;
    }
    //----------------------------------------------------------------------------------------
    //IReadable Implementation
    public void OpenReadingUI(UIMode mode = UIMode.FullScreen, int page = 0)
    {
        if (ActiveBookUI != null || bookReaderScene == null || Data == null)
        {
            return;
        }
        ActiveBookUI = bookReaderScene.Instantiate<BookReader>();
        GetTree().Root.AddChild(ActiveBookUI);
        if (mode == UIMode.PopupWindow)
        {

            ActiveBookUI.SetWindowMode(true);

        }
        else
        {

            ActiveBookUI.SetWindowMode(false);

        }
        ActiveBookUI.Initialize(Data, page);
        
        GameEvents.Instance.ReadingEnded += CloseReadingUI;
    }
    public void CloseReadingUI()
    {
        GD.Print("close book");
        if (ActiveBookUI != null)
        {
            //saves the page the book was on
            Data.LeftAtPage = ActiveBookUI.CurrentState;
            ActiveBookUI.QueueFree();
            ActiveBookUI = null;
            
        }
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingEnded -= CloseReadingUI;
        }
    }
    public void OpenInWorkstation(int page = 0)
    {
        OpenReadingUI(UIMode.PopupWindow,page); 
    }
}
