using Godot;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;

[Tool]
public partial class SkyDome : MeshInstance3D
{
    [Export] public float Radius = 100.0f;

    [Export] public float Height = 20.0f;
    [Export] public int Rings = 16;
    [Export] public int Segments = 32;

    [ExportToolButton("Load Dome")]
    public Callable LoadDome => Callable.From(UpdateMesh);

    public override void _Ready()
    {
        UpdateMesh();
    }

    public void UpdateMesh()
    {
        Mesh = CreateCurvedPlaneDome(); 
    }

    private ArrayMesh CreateCurvedPlaneDome()
    {
        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var indices = new List<int>();

        for (int r = 0; r <= Rings; r++)
        {
            float v = (float)r / Rings;
            float phi = v * (Mathf.Pi / 2.0f);

            // Use _height for vertical depth and _radius for horizontal width
            float y = Mathf.Cos(phi) * Height;
            float ringRadius = Mathf.Sin(phi) * Radius;

            for (int s = 0; s <= Segments; s++)
            {
                float u = (float)s / Segments;
                float theta = u * Mathf.Tau;

                float x = Mathf.Cos(theta) * ringRadius;
                float z = Mathf.Sin(theta) * ringRadius;

                vertices.Add(new Vector3(x, y, z));

                // Divide by _radius so the UV texture still spans 0 to 1 cleanly
                float uvX = (x / Radius) * 0.5f + 0.5f;
                float uvY = (z / Radius) * 0.5f + 0.5f;
                uvs.Add(new Vector2(uvX, uvY));
            }
        }

        int stride = Segments + 1;
        for (int r = 0; r < Rings; r++)
        {
            for (int s = 0; s < Segments; s++)
            {
                int current = r * stride + s;
                int next = current + stride;

                indices.Add(current);
                indices.Add(current + 1);
                indices.Add(next);

                indices.Add(current + 1);
                indices.Add(next + 1);
                indices.Add(next);
            }
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}
