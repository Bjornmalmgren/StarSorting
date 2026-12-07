using Godot;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

[Tool]
[GlobalClass]
public partial class Book : RigidBody3D, IInteractable, IPickable
{

    [ExportCategory("BookData")]
    [Export]
    public BookData data;
    [ExportCategory("References")]
    [Export] private CollisionShape3D physicsCollision; 
    [Export] private CollisionShape3D areaCollision;
    [Export] private PackedScene bookReaderScene;
    [Export] private Node3D modelPivot;
    [Export] private Area3D interactableArea;

    [Export]
    private Label3D interactPrompt;

    [ExportCategory("Parameters")]
    [Export]
    public Vector3 modelRotationDegrees { get; set; } = Vector3.Zero;
    [Export]
    public float modelScale { get; set; } = 1.0f;

    public bool canInteract { get; set; } = true;
    public bool CanPickUp { get; set; } = true;


    public string promptMessage => data?.Title ?? "Book";
    [ExportToolButton("Refresh Book Visuals")]
    public Callable RefreshVisualsButton => Callable.From(UpdateBookVisuals);

    private BookReader activeBookUI; // to be replaced with bookreader

    private uint defaultCollisionLayer;
    private uint defaultCollisionMask;


    //-------------------------------------------------------------------------------
    //Book specific implementation
    public override void _Ready()
    {
        
       

        if (data != null)
        {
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
        
        if (data == null)
        {
            return;
        }
        if (!string.IsNullOrEmpty(data.Title))
        {
            Name = data.Title;
        }

        if (data.VisualModelScene != null || data.BookMesh != null)
        {
            foreach (Node child in modelPivot.GetChildren())
            {
                child.QueueFree();
            }
        }

        // 2. Spawn the new visual model
        if (data.VisualModelScene != null)
        {
            Node3D model = data.VisualModelScene.Instantiate<Node3D>();
            modelPivot.AddChild(model);
            modelPivot.RotationDegrees =modelRotationDegrees;
            model.Scale = new Vector3(modelScale,modelScale,modelScale);
            FitCollisionToModel(model);
        }
        else if (data.BookMesh != null)
        {
            MeshInstance3D meshInstance = new MeshInstance3D { Mesh = data.BookMesh };
            modelPivot.AddChild(meshInstance);
            modelPivot.RotationDegrees = modelRotationDegrees;
            meshInstance.Scale = new Vector3(modelScale, modelScale, modelScale);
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
        OpenReadingUI(BookOpenMode.FullScreen);


    }
    
    public void ShowPrompt()
    {
        if (!canInteract)
        {
            return;
        }
        interactPrompt.Text = promptMessage;
        interactPrompt.Visible = true;
    }

    public void HidePrompt()
    {
        interactPrompt.Visible = false;
    }
    //----------------------------------------------------------------------------------------
    //IReadable Implementation
    public void OpenReadingUI(BookOpenMode mode = BookOpenMode.FullScreen, Control customParent = null)
    {
        if (activeBookUI != null || bookReaderScene==null|| data == null)
        {
            return;
        }
        activeBookUI = bookReaderScene.Instantiate<BookReader>(); //replace canvaslayer with bookreader later
        if (mode == BookOpenMode.WorkstationWindow && customParent != null)
        {
            
            customParent.AddChild(activeBookUI);
            activeBookUI.SetWindowMode(true);
        }
        else
        {
            GetTree().Root.AddChild(activeBookUI);
            activeBookUI.SetWindowMode(false);
        }
        activeBookUI.Initialize(data);
        GameEvents.Instance.ReadingEnded += CloseReadingUI;
    }
    public void CloseReadingUI()
    {
        
        if (activeBookUI != null)
        {
            //saves the page the book was on
            data.leftAtPage = activeBookUI.currentState;
            activeBookUI.QueueFree();
            activeBookUI = null;
        }
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingEnded -= CloseReadingUI;
        }
    }
    public void OpenInWorkstation(Control workstationContainer)
    {
        OpenReadingUI(BookOpenMode.WorkstationWindow, workstationContainer);
    }
}
