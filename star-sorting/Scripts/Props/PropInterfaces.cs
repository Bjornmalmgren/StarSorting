using Godot;

public interface IInteractable
{
    string PromptMessage { get; }
    bool CanInteract { get; }
    void Interact();
    void ShowPrompt();
    void HidePrompt();
}

public interface IPickable
{
    bool CanPickUp { get; }
    void OnPickUp(Node3D holder);

    void OnPlace(SnapSlot slot);
    void OnDrop();
}


