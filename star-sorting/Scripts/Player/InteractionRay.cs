using Godot;
using System.Runtime.InteropServices.JavaScript;

public partial class InteractionRay : RayCast3D
{
    public IInteractable CurrentInteractable;
    public IPickable CurrentPickable;

    public SnapSlot CurrentSnapSlot;
    public bool IsLookingAtSomething = false;

    [Export]
    private Player player;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
       
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (!Enabled)
        {
            return;
        }

        IInteractable hitInteractable = null;
        IPickable hitPickable = null;
        SnapSlot hitSnapSlot = null;
        IsLookingAtSomething = IsColliding();
        if (IsColliding())
        {
            
            
            var collider = GetCollider() as Node;
            var target = (collider is IInteractable || collider is IPickable || collider is SnapSlot) ? collider : collider?.GetParent();

            if (target is IInteractable interactable && interactable.CanInteract)
            {
                hitInteractable = interactable;
                
            }

            if (target is IPickable pickable && pickable.CanPickUp)
            {
                hitPickable = pickable;
            }

            if (target is SnapSlot snapSlot && !snapSlot.IsOccupied)
            {
                hitSnapSlot = snapSlot;
            }
        }
        
        if (hitInteractable != CurrentInteractable)
        {
            CurrentInteractable?.HidePrompt();
            CurrentInteractable = hitInteractable;
            CurrentInteractable?.ShowPrompt();
        }
        CurrentSnapSlot = hitSnapSlot;
        CurrentPickable = hitPickable;


    }

    public void Interact()
    {
        if (CurrentInteractable != null && CurrentInteractable.CanInteract)
        {
            CurrentInteractable.Interact();
        }
    }

    public SnapSlot GetSnapSlot()
    {
        return CurrentSnapSlot;
    }
    public IPickable GetPickable()
    {
        return CurrentPickable;
    }
    public IInteractable GetInteractable()
    {
        return CurrentInteractable;
    }
}
