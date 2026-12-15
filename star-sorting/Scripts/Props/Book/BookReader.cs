using Godot;
using Godot.Collections;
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
    
    public List<Control> Pages = new();
    public int CurrentState = 0; // 0 = Closed cover, 1+ = Open spreads
    private int currentConstellation = 0;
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

            foreach (Node child in contentRoot.GetChildren())
            {
                if (child is Control pageNode)
                    Pages.Add(pageNode);
            }

            // Even indices (0, 2, 4...) -> Left container | Odd indices (1, 3, 5...) -> Right container
            for (int i = 0; i < Pages.Count; i++)
            {
                SubViewport targetViewport = (i % 2 == 0) ? leftSubViewport : rightSubViewport;
                Pages[i].Owner = null;
                Pages[i].Reparent(targetViewport);

                Pages[i].Visible = false;


                
            }
            //handles the blackout of pages
            for (int i = 0; i < GameProgression.Instance.ConstellationsPages.Count; i++)
            {
                if (GameProgression.Instance.ConstellationsPages[i].X == currentConstellation || GameProgression.Instance.ConstellationsPages[i].X < currentConstellation)
                {

                    var blackoutChild = Pages[i].FindChild("PageBlackout");
                    (blackoutChild as TextureRect).Visible = false;
                }
            }

                contentRoot.QueueFree();
        }


        CurrentState = data.LeftAtPage;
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






    private void UpdateBookDisplay(int page = -1)
    {
        bool isClosed = (CurrentState == 0);
        if (isClosed && page == -1)
        {
            PrevButton.Visible = false;
            LeftPageRect.Visible = false;
            RightPageRect.Visible = true;
            RightPageRect.Texture = CoverPageTexture;

        }
        else if(page == -1)
        {

            if (RightPageRect != null)
            {
                RightPageRect.Visible = false;
            }
        }
        int leftIndex = (CurrentState - 1) * 2;
        int rightIndex = leftIndex + 1;
        bool hasLeftPage = (page != -1) ? (page == leftIndex && page >= 0 && page < Pages.Count): (!isClosed && leftIndex >= 0 && leftIndex < Pages.Count);

        bool hasRightPage = (page != -1) ? (page == rightIndex && page >= 0 && page < Pages.Count): (!isClosed && rightIndex >= 0 && rightIndex < Pages.Count);

        if (LeftPageView != null)
        {
            LeftPageView.Visible = hasLeftPage;

        }
        if (RightPageView != null)
        {
            RightPageView.Visible = hasRightPage;
        }
        for (int i = 0; i < Pages.Count; i++)
        {
            if(page != -1)
            {
                if(page == i)
                {
                    Pages[i].Visible = true;
                }
                else
                {
                    Pages[i].Visible =false;
                    
                }

                if( i == rightIndex && i != page)
                {
                    RightPageRect.Texture = null;
                }
                else if(i == leftIndex && i != page) 
                {
                    LeftPageRect.Texture = null;
                }
            }
            else
            {
                Pages[i].Visible = !isClosed && (i == leftIndex || i == rightIndex);
            }
            
        }
        int totalSpreads = Mathf.CeilToInt(Pages.Count / 2f);
        if (PrevButton != null)
        {
            PrevButton.Visible = CurrentState > 0;
            PinPageLeft.Visible = CurrentState > 0;
        }
        if (NextButton != null)
        {
            NextButton.Visible = CurrentState < totalSpreads;
            if(!isClosed)
                PinPageRight.Visible = CurrentState < totalSpreads;
            
        }
        if (CurrentState == 2)
            PinPageRight.Visible = true;
        if (page != -1)
        {
            PrevButton.Visible = false;
            NextButton.Visible = false;
            PinPageLeft.Visible = false;
            PinPageRight.Visible = false;
            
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

        int leftIndex = (CurrentState - 1) * 2;
        GameEvents.Instance.EmitPagePin(leftIndex);
    }

    public void PinPageNumberRight()
    {

        int leftIndex = (CurrentState - 1) * 2;
        int rightIndex = leftIndex + 1;
        GameEvents.Instance.EmitPagePin(rightIndex);
    }
}
