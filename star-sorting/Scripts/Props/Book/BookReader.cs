using Godot;
using System.Collections.Generic;

public enum UIMode
{
    FullScreen,
    PopupWindow
}

public partial class BookReader : CanvasLayer
{
    [Export]
    private Control bookRootControl;
    [Export]
    private Vector2 workstationWindowSize = new Vector2(550, 380);

    [Export]
    private ColorRect backgroundDimmer;

    [Export]
    private SubViewport leftSubViewport;
    [Export]
    private SubViewport rightSubViewport;

    [Export]
    private TextureRect leftPageRect;   // left TextureRect
    [Export]
    private TextureRect rightPageRect;   // Right TextureRect


    [Export]
    private Button prevButton;
    [Export]
    private Button nextButton;


    private bool isWorkstationWindow = false;
    private bool isDragging = false;
    private Vector2 dragOffset;

    private Texture2D coverPageTexture;
    
    public List<Control> pages = new();
    public int CurrentState = 0; // 0 = Closed cover, 1+ = Open spreads
    private int currentConstellation = 0;
    public void Initialize(BookData data)
    {
        if (data == null)
        {
            return;
        }
        if (data.RotateCover90Degrees)
        {
            coverPageTexture = RotateTexture90(data.FrontCoverTexture, data.RotateClockwise);
        }
        else
        {
            coverPageTexture = data.FrontCoverTexture;
        }

        pages.Clear();
        if (data.PagesContentScene != null)
        {
            Control contentRoot = data.PagesContentScene.Instantiate<Control>();

            foreach (Node child in contentRoot.GetChildren())
            {
                if (child is Control pageNode)
                    pages.Add(pageNode);
            }

            // Even indices (0, 2, 4...) -> Left container | Odd indices (1, 3, 5...) -> Right container
            for (int i = 0; i < pages.Count; i++)
            {
                SubViewport targetViewport = (i % 2 == 0) ? leftSubViewport : rightSubViewport;
                pages[i].Owner = null;
                pages[i].Reparent(targetViewport);

                pages[i].Visible = false;
                //get the blackouts in each page and make the correct ones visible
                //currently only works if each books has the same amount of pages as constellations and unlocks every book
                //will need redesign later
                foreach(var child in pages[i].GetChildren())
                {
                    //its going to be hardcoded for now
                    if(child.Name == "PageBlackout" && i == currentConstellation)
                    {
                        (child as TextureRect).Visible = false;
                    }else if(currentConstellation == 1 && i == 2 && child.Name == "PageBlackout")
                    {
                        (child as TextureRect).Visible = false;
                    }
                }
            }

            contentRoot.QueueFree();
        }


        CurrentState = data.LeftAtPage;
        UpdateBookDisplay();
    }
    public void UnlockNextConstellationPage(int nextConstellation)
    {
        currentConstellation = nextConstellation;
    }


    public override void _Ready()
    {
        if (bookRootControl != null)
        {
            bookRootControl.GuiInput += OnBookGuiInput;
            GameProgression.Instance.NewConstellationUnlocked += UnlockNextConstellationPage;
        }
        currentConstellation = GameProgression.Instance.GetCurrentConstellation();
    }
    public override void _Process(double delta)
    {
        if (isWorkstationWindow)
        {
            return;
        }
        if (InputManager.Instance.NextPressed)
        {
            InputManager.Instance.NextPressed = false;
            OnButtonNextPressed();
        }
        if (InputManager.Instance.ChangeToDrawingModePressed)
        {
            InputManager.Instance.ChangeToDrawingModePressed = false;
            OnButtonPreviousPressed();
        }
    }
    public void OnButtonPreviousPressed()
    {
        if (CurrentState <= 0)
        {
            return;
        }
        CurrentState--;

        UpdateBookDisplay();
    }
    public void OnButtonNextPressed()
    {
        int totalPages = Mathf.CeilToInt(pages.Count / 2f);
        if (CurrentState >= totalPages)
        {
            return;
        }
        CurrentState++;

        UpdateBookDisplay();
    }
    public void SetWindowMode(bool workstationMode, int layerIndex = 10)
    {
        isWorkstationWindow = workstationMode;
        Layer = layerIndex;
        if (backgroundDimmer != null)
        {
            backgroundDimmer.Visible = !workstationMode;
        }
        if (bookRootControl == null)
        {
            return;
        }
        if (isWorkstationWindow)
        {

            bookRootControl.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
            bookRootControl.Size = workstationWindowSize;


            Vector2 viewportSize = bookRootControl.GetViewportRect().Size;
            float offset = (float)GD.RandRange(-45.0, 45.0);
            bookRootControl.Position = (viewportSize - workstationWindowSize) * 0.5f + new Vector2(offset, offset);
        }
        else
        {

            bookRootControl.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        }
    }
    private void OnBookGuiInput(InputEvent @event)
    {
        if (!isWorkstationWindow || bookRootControl == null)
        {
            return;
        }


        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed)
            {
                isDragging = true;
                dragOffset = bookRootControl.GetGlobalMousePosition() - bookRootControl.GlobalPosition;
                Layer = 20;
            }
            else
            {
                isDragging = false;
            }
        }
        else if (@event is InputEventMouseMotion && isDragging)
        {
            Vector2 targetPos = bookRootControl.GetGlobalMousePosition() - dragOffset;
            Vector2 viewportSize = bookRootControl.GetViewportRect().Size;

            // Keep at least 80px of the book visible on any edge so it can never be lost off-screen
            float minVisibleMargin = 80f;

            Vector2 minPos = new Vector2(
                -bookRootControl.Size.X + minVisibleMargin,
                -bookRootControl.Size.Y + minVisibleMargin
            );
            Vector2 maxPos = new Vector2(
                viewportSize.X - minVisibleMargin,
                viewportSize.Y - minVisibleMargin
            );

            bookRootControl.GlobalPosition = targetPos.Clamp(minPos, maxPos);
        }
    }

    //Brings the canvaslayer to the front
    private void BringToFront()
    {

        Layer = 20;

    }






    private void UpdateBookDisplay()
    {
        bool isClosed = (CurrentState == 0);
        if (isClosed)
        {
            prevButton.Visible = false;
            leftPageRect.Visible = false;
            rightPageRect.Visible = true;
            rightPageRect.Texture = coverPageTexture;
        }
        else
        {

            if (rightPageRect != null)
            {
                rightPageRect.Visible = false;
            }
        }
        int leftIndex = (CurrentState - 1) * 2;
        int rightIndex = leftIndex + 1;
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Visible = !isClosed && (i == leftIndex || i == rightIndex);
        }
        int totalSpreads = Mathf.CeilToInt(pages.Count / 2f);
        if (prevButton != null)
        {
            prevButton.Visible = CurrentState > 0;
        }
        if (nextButton != null)
        {
            nextButton.Visible = CurrentState < totalSpreads;
        }
    }

    //Rotate texture helper
    private Texture2D RotateTexture90(Texture2D source, bool clockwise = true)
    {
        if (source == null) return null;

        Image img;

        // If it's an AtlasTexture, decompress the full atlas first before cropping
        if (source is AtlasTexture atlas && atlas.Atlas != null)
        {
            Image fullImg = atlas.Atlas.GetImage();
            if (fullImg.IsCompressed()) fullImg.Decompress();
            img = fullImg.GetRegion((Rect2I)atlas.Region);
        }
        else
        {
            img = source.GetImage();
            if (img.IsCompressed())
            {
                img.Decompress();
            }
        }

        img.Rotate90(clockwise ? ClockDirection.Clockwise : ClockDirection.Counterclockwise);
        return ImageTexture.CreateFromImage(img);
    }
}
