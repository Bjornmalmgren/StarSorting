using Godot;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

public enum BookOpenMode
{
    FullScreen,
    WorkstationWindow
}

public partial class BookReader : CanvasLayer
{
    [Export] private Control bookRootControl; // The main Control node inside your CanvasLayer
    [Export] private Vector2 workstationWindowSize = new Vector2(550, 380);

    [Export] 
    private Control leftPageContainer;   // Left MarginContainer
    
    [Export] 
    private Control rightPageContainer;  // Right MarginContainer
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
    private List<Control> pages = new();
    public int currentState = 0; // 0 = Closed cover, 1+ = Open spreads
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
        if (rightPageContainer != null)
        {
            rightPageContainer.PivotOffset = new Vector2(0, rightPageContainer.Size.Y / 2f);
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
                Control targetContainer = (i % 2 == 0) ? leftPageContainer : rightPageContainer;
                pages[i].Owner = null;
                pages[i].Reparent(targetContainer);
                pages[i].Visible = false;
            }

            contentRoot.QueueFree();
        }

        
        currentState = data.leftAtPage;
        UpdateBookDisplay();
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
        if(currentState<=0)
        {
            return;
        }
        currentState--;

        UpdateBookDisplay();
    }
    public void OnButtonNextPressed()
    {
        int totalPages = Mathf.CeilToInt(pages.Count / 2f);
        if (currentState >= totalPages)
        {
            return;
        }
        currentState++;

        UpdateBookDisplay();
    }
    public void SetWindowMode(bool workstationMode, int layerIndex = 10)
    {
        isWorkstationWindow = workstationMode;
        Layer = layerIndex; 

        if (bookRootControl == null)
            return;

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
            bookRootControl.OffsetLeft = 0;
            bookRootControl.OffsetTop = 0;
            bookRootControl.OffsetRight = 0;
            bookRootControl.OffsetBottom = 0;
        }
    }


    //Brings the canvaslayer to the front
    private void BringToFront()
    {
        
        Layer = 20;
     
    }






    private void UpdateBookDisplay()
    {
        bool isClosed = (currentState == 0);
        if(isClosed)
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
        int leftIndex = (currentState - 1) * 2;
        int rightIndex = leftIndex + 1;
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Visible = !isClosed && (i == leftIndex || i == rightIndex);
        }
        int totalSpreads = Mathf.CeilToInt(pages.Count / 2f);
        if (prevButton != null)
        {
            prevButton.Visible = currentState > 0;
        }
        if (nextButton != null)
        {
            nextButton.Visible = currentState < totalSpreads;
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
