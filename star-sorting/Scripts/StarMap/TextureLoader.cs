using Godot;
using System;
using System.Drawing;

public partial class TextureLoader : SubViewport
{
    [Export] public StandardMaterial3D SharedSkyMaterial { get; set; }

    public override void _Ready()
    {
        if (SharedSkyMaterial != null)
        {
            SharedSkyMaterial.AlbedoTexture = GetTexture();
            SharedSkyMaterial.SetAlbedo(Godot.Color.Color8(255, 255, 255, 255));
           
        }
    }
}
