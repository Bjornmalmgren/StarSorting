using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
   
    public void OnResumePressed()
    {
        Visible = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public void OnClosePressed()
    {
        GetTree().Quit();
    }
    
}
