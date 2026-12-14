using Godot;
using System;
using System.Collections.Generic;

public partial class NoteData : Resource
{ 
    public List<Vector2[]> Strokes { get; set; } = new();
}
