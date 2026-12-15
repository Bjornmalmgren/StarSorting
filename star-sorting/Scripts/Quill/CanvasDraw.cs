using Godot;
using Godot.Collections;
using System;
using System.Linq;

public partial class Line : Resource
{
    public Vector2 StartPosition;
    public Vector2 EndPosition;
    public Vector3 Color;
    public Vector3 WorldSpaceDrawnIn;
    public float Width;

}

public partial class Circle : Resource
{
    public Vector2 Center;
    public float Radius;
    public Vector3 Color;
    public Vector3 WorldSpaceDrawnIn;
    public float Width;
}

public partial class CanvasDraw : Node2D
{

    public bool InDrawMode = false;

    [ExportCategory("Refrences")]
    [Export]
    Camera3D camera;
    [Export]
    public Control Menu;
    [Export]
    HSlider slider;
    [Export]
    OptionButton brush;
    [Export]
    OptionButton color;
    [Export]
    StarMapPrototype1 starMap;


    [ExportCategory("Variables")]
    Vector2 lastMousePos;
    Vector2 currentMousePosition;

    [Export]
    bool canDraw = true;
    Array<Line> lines;
    Array<Circle> circles;
    [Export]
    Array<Line> linesBetweenStars = new Array<Line>();

    Vector2 circleIndicatorPosition;
    float circleIndicatorRadius;


    int selectedBrush = -1;
    int selectedColor = -1;
    Vector3 brushColor;


    public override void _Ready()
    {
        GameEvents.Instance.ConstellationDone += AddContellationsToDraw;
        lines = new Array<Line>();
        circles = new Array<Circle>();
        GameEvents.Instance.StarmapEnded += ExitQuill;

        circleIndicatorPosition = Vector2.Zero;
        circleIndicatorRadius = -1;
        Menu.Visible = false;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (InputManager.Instance.ChangeToDrawingModePressed && starMap.CurrentlyHeldStar == null && starMap.OperateStarMap)
        {
            InDrawMode = !InDrawMode;
            ShowDrawMenu(!Menu.Visible);
            InputManager.Instance.ChangeToDrawingModePressed = false;
        }
        if (brush.Selected != selectedBrush)
        {
            selectedBrush = brush.Selected;
        }

        if (color.Selected != selectedColor)
        {
            selectedColor = color.Selected;
            ColorPicker();
        }

        lastMousePos = currentMousePosition;
        currentMousePosition = GetGlobalMousePosition();
        QueueRedraw();
        GameEvents.Instance.HoveringPage += HoveringGUI;
        GameEvents.Instance.EndHoveringPage += NotHoveringGUI;

    }

    void ColorPicker()
    {
        //this is for color test, probably hone in on one color later and remove this
        switch (selectedColor)
        {
            case 0:
                //emerald
                brushColor = new Vector3(69, 203, 133);
                break;
            case 1:
                //neon ice
                brushColor = new Vector3(87, 226, 229);
                break;
            case 2:
                //cerulean
                brushColor = new Vector3(0, 129, 167);
                break;
            case 3:
                //Harvest gold
                brushColor = new Vector3(218, 153, 47);
                break;
            case 4:
                //pink mist
                brushColor = new Vector3(221, 154, 194);
                break;
        }
    }

    public void ClearDrawing()
    {
        lines.Clear();
        circles.Clear();

    }

    public void AddContellationsToDraw(string[] OrderToDrawBetweenStars, Vector2[] Positions, Array<Node3D> Stars)
    {

        GD.Print(OrderToDrawBetweenStars.Count());


        for (int i = 0; i < OrderToDrawBetweenStars.Length; i++)
        {

            string[] parts = OrderToDrawBetweenStars[i].Split(',');
            linesBetweenStars.Add(new Line());
            linesBetweenStars.Last<Line>().StartPosition = camera.UnprojectPosition(new Vector3(Stars[Convert.ToInt32(parts[0])].GlobalPosition.X, Stars[Convert.ToInt32(parts[0])].GlobalPosition.Y, Stars[Convert.ToInt32(parts[0])].GlobalPosition.Z));
            linesBetweenStars.Last<Line>().EndPosition = camera.UnprojectPosition(new Vector3(Stars[Convert.ToInt32(parts[1])].GlobalPosition.X, Stars[Convert.ToInt32(parts[1])].GlobalPosition.Y, Stars[Convert.ToInt32(parts[1])].GlobalPosition.Z));
            linesBetweenStars.Last<Line>().Color = new Vector3(255, 255, 255);
            linesBetweenStars.Last<Line>().Width = 2;
            linesBetweenStars.Last<Line>().WorldSpaceDrawnIn = camera.GlobalPosition;
        }
    }


    public void ExitQuill()
    {
        InDrawMode = false;

    }

    public override void _Draw()
    {
        if (!starMap.OperateStarMap)
        {
            return;
        }

        DrawSetTransformMatrix(GetGlobalTransform().AffineInverse());

        if (InDrawMode && canDraw && InputManager.Instance.MouseLeftPressed)
        {
            if (selectedBrush == 0)
            {
                //line
                lines.Add(new Line());
                lines.Last<Line>().StartPosition = lastMousePos;
                lines.Last<Line>().EndPosition = currentMousePosition;
                lines.Last<Line>().Color = brushColor;
                Vector3 worldSpace = camera.GlobalPosition;
                lines.Last<Line>().WorldSpaceDrawnIn = worldSpace;
                lines.Last<Line>().Width = (float)slider.Value;
            }

            if (selectedBrush == 1)
            {
                //circle
                circleIndicatorRadius = (float)Math.Sqrt(Math.Pow(currentMousePosition.X - circleIndicatorPosition.X, 2) + Math.Pow(currentMousePosition.Y - circleIndicatorPosition.Y, 2));
            }

            if (selectedBrush == 2)
            {
                //find the nearest line or circle and delete it
                //needs more research
                Array<int> linesToDelete = new Array<int>();
                Array<int> circlesToDelete = new Array<int>();

                Vector3 worldSpace = camera.GlobalPosition;
                Vector2 unprojectedPositionChanger = camera.UnprojectPosition(worldSpace);
                circleIndicatorPosition = currentMousePosition;
                circleIndicatorRadius = 20;
                for (int i = 0; i < lines.Count; i++)
                {
                    //finding where we are erasing in refrence to the cameras position
                    Vector2 lineUnprojectedPositionChanger = camera.UnprojectPosition(worldSpace) - camera.UnprojectPosition(lines[i].WorldSpaceDrawnIn);
                    //we need to manually change it wo half viewport size as it was off by that much
                    //this also gets how far away the eraser is from the line
                    Vector2 v = (lines[i].StartPosition - lineUnprojectedPositionChanger) - (currentMousePosition - unprojectedPositionChanger + (GetViewport().GetVisibleRect().Size * 0.5f));

                    if (Math.Abs(v.X) < 20 && Math.Abs(v.Y) < 20)
                    {
                        for (int j = i; j < lines.Count - 1; j++)
                        {
                            //move everything one forward and pop the end
                            lines[j].StartPosition = lines[j + 1].StartPosition;
                            lines[j].EndPosition = lines[j + 1].EndPosition;
                            lines[j].Color = lines[j + 1].Color;
                            lines[j].WorldSpaceDrawnIn = lines[j + 1].WorldSpaceDrawnIn;
                            lines[j].Width = lines[j + 1].Width;
                        }
                        lines.RemoveAt(lines.Count - 1);
                    }
                }

                //same as line
                for (int i = 0; i < circles.Count; i++)
                {
                    Vector2 lineUnprojectedPositionChanger = camera.UnprojectPosition(worldSpace) - camera.UnprojectPosition(circles[i].WorldSpaceDrawnIn);
                    Vector2 v = (circles[i].Center - lineUnprojectedPositionChanger) - (currentMousePosition - unprojectedPositionChanger + (GetViewport().GetVisibleRect().Size * 0.5f));
                    //except we add the circles radius
                    if (Math.Abs(v.X) < 20 + circles[i].Radius && Math.Abs(v.Y) < 20 + circles[i].Radius)
                    {
                        for (int j = i; j < circles.Count - 1; j++)
                        {
                            //
                            circles[j].Center = circles[j + 1].Center;
                            circles[j].Radius = circles[j + 1].Radius;
                            circles[j].Color = circles[j + 1].Color;
                            circles[j].WorldSpaceDrawnIn = circles[j + 1].WorldSpaceDrawnIn;
                            circles[j].Width = circles[j + 1].Width;
                        }
                        circles.RemoveAt(circles.Count - 1);
                    }
                }


            }
        }

        //permanent circle
        if (InDrawMode && InputManager.Instance.MouseLeftJustPressed && canDraw)
        {
            if (selectedBrush == 1)
            {
                //circle
                circles.Add(new Circle());
                circles.Last<Circle>().Center = currentMousePosition;
                circleIndicatorPosition = currentMousePosition;
            }
        }
        if (InDrawMode && InputManager.Instance.MouseLeftReleased && canDraw)
        {
            if (selectedBrush == 1 && circleIndicatorPosition != Vector2.Zero)
            {
                //circle

                if (circles.Count != 0)
                {

                    float distance = (float)Math.Sqrt(Math.Pow(currentMousePosition.X - circles.Last<Circle>().Center.X, 2) + Math.Pow(currentMousePosition.Y - circles.Last<Circle>().Center.Y, 2));

                    circles.Last<Circle>().Radius = distance;
                    circles.Last<Circle>().Color = brushColor;
                    circleIndicatorPosition = Vector2.Zero;
                    circleIndicatorRadius = -1;
                    Vector3 worldSpace = camera.GlobalPosition;
                    circles.Last<Circle>().WorldSpaceDrawnIn = worldSpace;
                    circles.Last<Circle>().Width = (float)slider.Value;
                }

            }
            if (selectedBrush == 2)
            {
                circleIndicatorPosition = Vector2.Zero;
                circleIndicatorRadius = -1;
            }
        }


        //Vector2 ZoomAmount = new Vector2(Camera.Size / StarMap.MinZoom, Camera.Size / StarMap.MinZoom);
        //ZoomAmount.X -= 1;
        //ZoomAmount.Y -= 1;
        //if (ZoomAmount.X == 0) ZoomAmount.X = 1;

        for (int i = 0; i < lines.Count; i++)
        {

            Vector3 worldSpace = camera.GlobalPosition;
            Vector2 unprojectedPositionChanger = camera.UnprojectPosition(worldSpace) - camera.UnprojectPosition(lines[i].WorldSpaceDrawnIn);
            DrawDashedLine(lines[i].StartPosition - unprojectedPositionChanger, lines[i].EndPosition - unprojectedPositionChanger, new Color(lines[i].Color.X / 255.0f, lines[i].Color.Y / 255.0f, lines[i].Color.Z / 255.0f, 1), lines[i].Width, 2, true, true);

        }

        for (int i = 0; i < circles.Count; i++)
        {
            if (circles.Last<Circle>().Radius == 0 && i == circles.Count - 1)
            {
                break;
            }

            Vector3 worldSpace = camera.GlobalPosition;
            Vector2 unprojectedPositionChanger = camera.UnprojectPosition(worldSpace) - camera.UnprojectPosition(circles[i].WorldSpaceDrawnIn);
            DrawCircle(circles[i].Center - unprojectedPositionChanger, circles[i].Radius, new Color(circles[i].Color.X / 255.0f, circles[i].Color.Y / 255.0f, circles[i].Color.Z / 255.0f, 1), false, circles[i].Width, true);

        }

        for (int i = 0; i < linesBetweenStars.Count; i++)
        {


            Vector3 worldSpace = camera.GlobalPosition;
            Vector2 unprojectedPositionChanger = camera.UnprojectPosition(worldSpace) - camera.UnprojectPosition(linesBetweenStars[i].WorldSpaceDrawnIn);
            DrawDashedLine(linesBetweenStars[i].StartPosition - unprojectedPositionChanger, linesBetweenStars[i].EndPosition - unprojectedPositionChanger, new Color(linesBetweenStars[i].Color.X / 255.0f, linesBetweenStars[i].Color.Y / 255.0f, linesBetweenStars[i].Color.Z / 255.0f, 1), linesBetweenStars[i].Width, 2, true, true);

        }


        if (circleIndicatorPosition != Vector2.Zero && circleIndicatorRadius != -1)
        {
            DrawCircle(circleIndicatorPosition, circleIndicatorRadius, new Color(brushColor.X / 255.0f, brushColor.Y / 255.0f, brushColor.Z / 255.0f, 0.5f), false, 1, true);

        }

    }

    public void ShowDrawMenu(bool show)
    {
        Menu.Visible = show;
    }

    public void HoveringGUI()
    {
        canDraw = false;
    }
    public void NotHoveringGUI()
    {
        canDraw = true;
    }
}
