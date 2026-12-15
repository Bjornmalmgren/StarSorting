using Godot;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class WorkArea : Node3D, IInteractable
{
    [Export]
    private PackedScene notesScene;
    [Export]
    private Label3D interactPrompt;
    [Export] 
    private NoteData notesData;

    public string PromptMessage => "Scratchpad";
    public bool CanInteract { get; set; } = true;
    [Signal]
    public delegate void PagedPinnedEventHandler(int page);

    private WorkTable workTable;
    private Notes activeNotesUI;
    public override void _Ready()
    {
        workTable = GetParent() as WorkTable;
        if (workTable == null)
        {
            GD.PrintErr("WorkArea expects its direct parent to be a WorkTable.");
        }
        notesData ??= new NoteData();
    }
    public override void _ExitTree()
    {
        if (!Engine.IsEditorHint() && GameEvents.Instance != null)
        {
            GameEvents.Instance.ReadingEnded -= CloseNotesUI;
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
            activeNotesUI.Initialize(notesData, null);
            activeNotesUI.SetWindowMode(true, 11);
            
        }
        else
        {
            activeNotesUI.Initialize(notesData, workTable);
            activeNotesUI.SetWindowMode(false, 11);

        }
        
        
    }
    public void ToggleStarmapNotes()
    {
       
        if (activeNotesUI == null)
        {
            OpenNotes(UIMode.PopupWindow);
            return;
        }
        activeNotesUI.Visible = !activeNotesUI.Visible;
    }
    public void CloseNotesUI()
    {

        if (activeNotesUI != null)
        {
            //saves the page the book was on
            workTable?.CloseAllBooks();
            activeNotesUI.QueueFree();
            activeNotesUI = null;
        }
        if (GameEvents.Instance != null)
        {
            //GameEvents.Instance.ReadingEnded -= workTable.PlacedBooks[0].CloseReadingUI;
        }
    }

    //IInteractable implementation
    public void Interact()
    {
        if (workTable.PlacedBooks.Count== 0) return;
        if (workTable.PlacedBooks[0].ActiveBookUI != null) return;
        //OpenNotes(UIMode.FullScreen);
        if(workTable.PlacedBooks.Count > 0)
        {
           
            workTable.PlacedBooks[0].OpenReadingUI(UIMode.FullScreen);

            workTable.PlacedBooks[0].ActiveBookUI.PinPageLeft.Pressed += PinPageNumberLeft;
            workTable.PlacedBooks[0].ActiveBookUI.PinPageRight.Pressed += PinPageNumberRight;
            workTable.PlacedBooks[0].ActiveBookUI.InWorkStation = true;

            GameEvents.Instance.EmitReadingStarted();
        }
        
        
    }

    public void PinPageNumberLeft()
    {
        
        int leftIndex = (workTable.PlacedBooks[0].ActiveBookUI.CurrentState - 1) * 2;
        EmitSignal(SignalName.PagedPinned, leftIndex);
    }

    public void PinPageNumberRight()
    {
        
        int leftIndex = (workTable.PlacedBooks[0].ActiveBookUI.CurrentState - 1) * 2;
        int rightIndex = leftIndex + 1;
        EmitSignal(SignalName.PagedPinned, rightIndex);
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
