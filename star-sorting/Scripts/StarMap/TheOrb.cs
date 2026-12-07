using Godot;


public partial class TheOrb : MeshInstance3D, IInteractable
{
    [Export]
    private Label3D interactPrompt;



    //add reference to starmap here 

    public string PromptMessage => $"The ORB";
    public bool CanInteract { get; set; } = true;
    //IInteractable implementation
    public void Interact()
    {

        GameEvents.Instance.EmitStarmapStarted();

    }

    public void ShowPrompt()
    {
        if (!CanInteract)
        {
            return;
        }
        interactPrompt.Text = PromptMessage;
        interactPrompt.Visible = true;
    }

    public void HidePrompt()
    {
        interactPrompt.Visible = false;
    }
}
