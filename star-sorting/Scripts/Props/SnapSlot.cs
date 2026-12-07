using Godot;
using System;

public partial class SnapSlot : Area3D
{
    public event Action<SnapSlot, IPickable> ItemPlaced;
    public event Action<SnapSlot, IPickable> ItemRemoved;

    private IPickable placedItem;
    public IPickable PlacedItem => placedItem;
    public bool IsOccupied => placedItem != null;
    public void PlaceItem(IPickable item)
    {
        placedItem = item;
        SetDeferred(Area3D.PropertyName.Monitorable, false); //turns off being able to hit the slot when a book is there
        ItemPlaced?.Invoke(this, item);

    }
    public void ClearSlot()
    {
        if (placedItem == null)
        {  
            return; 
        }
          

        var removedItem = placedItem;
        placedItem = null;
        SetDeferred(Area3D.PropertyName.Monitorable, true);
        ItemRemoved?.Invoke(this, removedItem);
    }
}
