using Godot;
using System;

public partial class SnapSlot : Area3D
{
    private IPickable placedItem;
    public bool IsOccupied => placedItem != null;

}
