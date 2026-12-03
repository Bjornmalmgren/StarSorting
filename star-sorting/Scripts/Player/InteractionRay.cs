using Godot;
using System;
using System.Diagnostics;

public partial class InteractionRay : RayCast3D
{
    private IInteractable currentInteractable;
    private IPickable currentPickable;

    private SnapSlot currentSnapSlot;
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

        if (IsColliding())
        {
            var collider = GetCollider() as Node;
            var target = (collider is IInteractable || collider is IPickable || collider is SnapSlot)? collider: collider?.GetParent();

            if (target is IInteractable interactable && interactable.canInteract)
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

        if (hitInteractable != currentInteractable)
        {
            currentInteractable?.HidePrompt();
            currentInteractable = hitInteractable;
            currentInteractable?.ShowPrompt();
        }
        currentSnapSlot = hitSnapSlot;
        currentPickable = hitPickable;
    }

    public void Interact()
    {
        if (currentInteractable != null && currentInteractable.canInteract)
        {
            currentInteractable.Interact();
        }
    }

    public SnapSlot GetSnapSlot()
    {
        return currentSnapSlot;
    }
    public IPickable GetPickable()
    {
        return currentPickable;
    }
    public IInteractable GetInteractable()
    {
        return currentInteractable;
    }
}
