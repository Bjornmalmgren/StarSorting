using Godot;
using Godot.Collections;

public partial class ImagePrototype : Node2D
{
    Sprite2D sprite;
    [Export]
    Array<CompressedTexture2D> textures;
    int currentImage = 0;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        sprite = GetNode<Sprite2D>("Sprite2D");
        sprite.Texture = textures[currentImage];

    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (InputManager.Instance.NextPressed)
        {
            currentImage++;
            sprite.Texture = textures[currentImage];
            if (currentImage == textures.Count - 1)
            {
                currentImage = -1;
            }
        }
    }
}
