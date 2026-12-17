using Godot;
using Godot.Collections;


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
    private Vector2 popUpWindowSize = new Vector2(500, 350);

    [Export]
    private ColorRect backgroundDimmer;

    [Export]
    private SubViewport leftSubViewport;
    [Export]
    private SubViewport rightSubViewport;

    [Export]
    public TextureRect LeftPageRect;   // left TextureRect
    [Export]
    public TextureRect RightPageRect;   // Right TextureRect
    [Export]
    public TextureRect LeftPageView;   // left TextureRect
    [Export]
    public TextureRect RightPageView;   // Right TextureRect


    [Export]
    public Button PrevButton;
    [Export]
    public Button NextButton;
    [Export]
    public Button PinPageLeft;
    [Export]
    public Button PinPageRight;


    private bool isWorkstationWindow = false;
    private bool isDragging = false;
    private Vector2 dragOffset;

    public Texture2D CoverPageTexture;
    
    public Dictionary<int, Control> Pages = new();
    public int CurrentState = 0; // 0 = Closed cover, 1+ = Open spreads
    private int currentConstellation = 0;

    private Color pressedButton = new Color(0, 1, 0);


    public void Initialize(BookData data, int page = -1)
    {
        if (data == null)
        {
            return;
        }
        if (data.RotateCover90Degrees)
        {
            CoverPageTexture = RotateTexture90(data.FrontCoverTexture, data.RotateClockwise);
        }
        else
        {
            CoverPageTexture = data.FrontCoverTexture;
        }

        Pages.Clear();
        if (data.PagesContentScene != null)
        {
            Control contentRoot = data.PagesContentScene.Instantiate<Control>();

            int pageNumber = 1; //First page is page 1
            foreach (Node child in contentRoot.GetChildren())
            {
                if (child is Control pageNode)
                {
                    // Odd page numbers (1, 3, 5...) -> Left | Even (2, 4, 6...) -> Right
                    SubViewport targetViewport = (pageNumber % 2 != 0) ? leftSubViewport : rightSubViewport;
                    pageNode.Owner = null;
                    pageNode.Reparent(targetViewport);
                    pageNode.Visible = false;

                    Pages[pageNumber] = pageNode;
                    pageNumber++;
                }
            }



            //handles the blackout of pages
            for (int i = 0; i < GameProgression.Instance.ConstellationsPages.Count; i++)
            {
                int targetPage = i + 1;
                if (Pages.ContainsKey(targetPage) && GameProgression.Instance.ConstellationsPages[i].X <= currentConstellation)
                {
                    if (Pages[targetPage].FindChild("PageBlackout") is TextureRect blackout)
                    {
                        blackout.Visible = false;
                    }
                }
            }

            contentRoot.QueueFree();
        }


        CurrentState = (page > 0) ? Mathf.CeilToInt(page / 2f) : data.LeftAtPage;
        UpdateBookDisplay(page);
    }
    public void UnlockNextConstellationPage(int nextConstellation)
    {
        currentConstellation = nextConstellation;
    }


    public override void _Ready()
    {
        if (bookRootControl != null)
        {
            Control[] dragHandles = {LeftPageView, RightPageView};
            foreach (Control handle in dragHandles)
            {
                if (handle != null)
                {
                    handle.GuiInput += OnBookGuiInput;
                }
            }
            GameProgression.Instance.NewConstellationUnlocked += UnlockNextConstellationPage;
        }
        currentConstellation = GameProgression.Instance.GetCurrentConstellation();
    }
    public override void _ExitTree()
    {
        if (GameProgression.Instance != null)
        {
            GameProgression.Instance.NewConstellationUnlocked -= UnlockNextConstellationPage;
        }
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
        if (InputManager.Instance.PreviousPressed)
        {
            InputManager.Instance.PreviousPressed = false;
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
        int totalPages = Mathf.CeilToInt(Pages.Count / 2f);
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
            bookRootControl.Size = popUpWindowSize;


            Vector2 viewportSize = bookRootControl.GetViewportRect().Size;
            float offset = (float)GD.RandRange(-45.0, 45.0);
            bookRootControl.Position = (viewportSize - popUpWindowSize) * 0.5f + new Vector2(offset, offset);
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

    private void UpdateBookDisplay(int page = 0)
    {
        bool isPinned = page > 0;
        bool isClosed = (CurrentState == 0);
        if (isClosed && !isPinned)
        {
            PrevButton.Visible = false;
            LeftPageRect.Visible = false;
            RightPageRect.Visible = true;
            
            
            RightPageRect.Texture = CoverPageTexture;
            
            
        }
        else if (RightPageRect != null)
        {
            RightPageRect.Visible = false;
        } 



        int leftPage = (CurrentState * 2) - 1;
        int rightPage = CurrentState * 2;
        bool hasLeftPage = isPinned? (page == leftPage && Pages.ContainsKey(leftPage)): (!isClosed && Pages.ContainsKey(leftPage));

        bool hasRightPage = isPinned? (page == rightPage && Pages.ContainsKey(rightPage)) : (!isClosed && Pages.ContainsKey(rightPage));

        if (LeftPageView != null)
        {
            LeftPageView.Visible = hasLeftPage;
        }
        if (RightPageView != null)
        { 
            RightPageView.Visible = hasRightPage;   
        }
        

        foreach (var (pageNum, pageNode) in Pages)
        {
            GD.Print(isPinned);
            pageNode.Visible = isPinned? (pageNum == page): (!isClosed && (pageNum == leftPage || pageNum == rightPage));
        }

        int totalSpreads = Mathf.CeilToInt(Pages.Count / 2f);
        if (PrevButton != null)
        {
            PrevButton.Visible = !isPinned && CurrentState > 0;
            PinPageLeft.Visible = !isPinned && hasLeftPage;
        }
        if (NextButton != null)
        {
            NextButton.Visible = !isPinned && CurrentState < totalSpreads;
            PinPageRight.Visible = !isPinned && hasRightPage;
        }
        //dont remove make sure we dont have any pinning on startup
        if (page == -1)
        {
            RightPageRect.Texture = null;
            RightPageRect.Visible = false;
            NextButton.Visible = false;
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

    public void HoveringPages()
    {
        GameEvents.Instance.EmitHoveringPage();
    }

    public void EndHoveringPages()
    {
        if(!isDragging)
            GameEvents.Instance.EmitEndHoveringPage();
    }

    public void PinPageNumberLeft()
    {
        CleanUpPin();
        PinPageLeft.AddThemeColorOverride("icon_normal_color", pressedButton);
        PinPageLeft.AddThemeColorOverride("icon_hovered_color", pressedButton);
        PinPageLeft.AddThemeColorOverride("icon_focused_color", pressedButton);
        int leftPage = (CurrentState * 2) - 1; 
        GameEvents.Instance.EmitPagePin(leftPage);
    }

    public void PinPageNumberRight()
    {
        CleanUpPin();
        int rightPage = CurrentState * 2;
        PinPageRight.AddThemeColorOverride("icon_normal_color", pressedButton);
        GameEvents.Instance.EmitPagePin(rightPage);
    }

    void CleanUpPin()
    {
        PinPageLeft.RemoveThemeColorOverride("icon_normal_color");
        PinPageRight.RemoveThemeColorOverride("icon_normal_color");
    }

}
