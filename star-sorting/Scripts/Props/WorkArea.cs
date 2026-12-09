using Godot;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class WorkArea : Node3D, IInteractable
{
    [Export]
    private PackedScene notesScene;
    [Export]
    private Label3D interactPrompt;


    public string PromptMessage => "Take notes";

    public bool CanInteract { get; set; } = true;
    public void Interact()
    {
        GD.Print("Tried taking notes");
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
