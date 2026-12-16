using Godot;

public partial class PauseMenu : CanvasLayer
{
    [Export]
    private Panel inputPanel;
    public void OnResumePressed()
    {
        Visible = false;
        inputPanel.Visible = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
    public void OnInputsPressed()
    {
        inputPanel.Visible = true;
    }
    public void OnRestartPressed()
    {
        GetTree().ReloadCurrentScene();
        GameProgression.Instance.ResetGameProgression();
    }
    public void OnClosePressed()
    {
        GetTree().Quit();
    }

}
