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

    public void OpenNotes(UIMode mode = UIMode.FullScreen)
    {
        if (activeNotesUI != null || notesScene == null)
        {
            return;
        }
        activeNotesUI = notesScene.Instantiate<Notes>();
        GetTree().Root.AddChild(activeNotesUI);
        if (mode == UIMode.PopupWindow)
        {

            activeNotesUI.SetWindowMode(true);

        }
        else
        {

            activeNotesUI.SetWindowMode(false);

        }
        
        GameEvents.Instance.ReadingEnded += CloseReadingUI;
    }
    public void CloseReadingUI()
    {

        if (activeNotesUI != null)
        {
            //saves the page the book was on
            
            activeNotesUI.QueueFree();
            activeNotesUI = null;
        }
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingEnded -= CloseReadingUI;
        }
    }

    //IInteractable implementation
    public void Interact()
    {
       
        OpenNotes(UIMode.FullScreen);
        GameEvents.Instance.EmitReadingStarted();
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
