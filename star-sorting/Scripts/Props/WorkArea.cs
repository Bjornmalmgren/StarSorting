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


    private WorkTable workTable;
    private Notes activeNotesUI;
    public override void _Ready()
    {
        workTable = GetParent() as WorkTable;
        if (workTable == null)
        {
            GD.PrintErr("WorkArea expects its direct parent to be a WorkTable.");
        }
    }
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
