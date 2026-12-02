using Godot;
using System;

public partial class InputManager : Node
{
    public static InputManager Instance { get; private set; }

    
    public bool PickupPressed = false;
    public bool MoveFasterPressed = false;
    public bool NextPressed = false;
    public bool ChangeToDrawingModePressed = false;
    public InputEventMouseMotion MouseMotion = new InputEventMouseMotion();
    public bool ScrollWheelUp = false;
    public bool ScrollWheelDown = false;
    public bool MouseLeftJustPressed = false;
    public bool MouseLeftPressed = false;
    public bool MouseLeftReleased = false;

    public bool MouseRightJustPressed = false;
    public bool MouseRightPressed = false;
    public bool MouseRightReleased = false;
    public bool InteractPressed = false;
    public bool OpenMenuPressed = false;
    public bool MoveForwardPressed = false;
    public bool MoveLeftPressed = false;
    public bool MoveBackwardPressed = false;
    public bool MoveRightPressed = false;
    public bool TabMenuPressed = false;

    public override void _Ready()
    {
        Instance = this;
    }

    public override void _Process(double delta)
    {
        
    }

    public override void _Input(InputEvent @event)
    {
        //space bar
        PickupPressed = Input.IsActionJustPressed("pickup");
        
        //left shift
        MoveFasterPressed = Input.IsActionPressed("move_faster");
        //E
        NextPressed = Input.IsActionJustPressed("next");
        //Q
        ChangeToDrawingModePressed = Input.IsActionJustPressed("change_to_drawing_mode");

        TabMenuPressed = Input.IsActionJustPressed("tab_menu");
        //mouse motion
        //if (@event is InputEventMouseMotion eventMouseMotion)
        //{
        //    MouseMotion = eventMouseMotion;
        //}
        //mouse scroll wheel
        ScrollWheelUp = Input.IsActionJustReleased("scroll_wheel_up");
        ScrollWheelDown = Input.IsActionJustReleased("scroll_wheel_down");
        //mouse buttons
        MouseLeftJustPressed = Input.IsActionJustPressed("mouse_left_click");
        MouseLeftPressed = Input.IsActionPressed("mouse_left_click");
        MouseLeftReleased = Input.IsActionJustReleased("mouse_left_click");

        MouseRightJustPressed = Input.IsActionJustPressed("mouse_right_click");
        MouseRightPressed = Input.IsActionPressed("mouse_right_click");
        MouseRightReleased = Input.IsActionJustReleased("mouse_right_click");



        //f
        InteractPressed = Input.IsActionJustPressed("interact");
        //escape
        OpenMenuPressed  = Input.IsActionJustPressed("open_menu");

        //WASD
        MoveForwardPressed = Input.IsActionPressed("move_forward");
        MoveLeftPressed = Input.IsActionPressed("move_left");
        MoveBackwardPressed = Input.IsActionPressed("move_backward");
        MoveRightPressed = Input.IsActionPressed("move_right");
    }

    
}
