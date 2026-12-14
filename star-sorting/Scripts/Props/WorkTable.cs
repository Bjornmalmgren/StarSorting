using Godot;
using System;
using System.Collections.Generic;

public partial class WorkTable : Node3D
{
    [Export]
    public WorkArea workArea { get; private set; }
    public event Action BooksChanged;
    [Export] private Node3D slotsContainer;

    private readonly List<Book> placedBooks = new();
    public IReadOnlyList<Book> PlacedBooks => placedBooks;

    public override void _Ready()
    {
        Node searchRoot = slotsContainer != null ? slotsContainer : this;
        //workArea = GetNodeOrNull<WorkArea>("WorkArea");

        foreach (Node node in searchRoot.FindChildren("*", recursive: true, owned: false))
        {
            if (node is SnapSlot slot)
            {
                slot.ItemPlaced += OnSlotItemPlaced;
                slot.ItemRemoved += OnSlotItemRemoved;

            }
        }


    }
    private void OnSlotItemPlaced(SnapSlot slot, IPickable item)
    {

        if (item is Book book && !placedBooks.Contains(book))
        {

            placedBooks.Add(book);
            BooksChanged?.Invoke();
        }
    }

    private void OnSlotItemRemoved(SnapSlot slot, IPickable item)
    {
        if (item is Book book && placedBooks.Remove(book))
        {

            book.CloseReadingUI();
            BooksChanged?.Invoke();
        }
    }

    public void CloseAllBooks()
    {
        foreach (Book book in placedBooks)
        {
            book.CloseReadingUI();
        }
    }
}
