namespace ClassExploder.Collection;

/// <summary>
/// Event arguments for when a child's property changes inside ObservableList.
/// </summary>
public sealed class ChildPropertyChangedEventArgs<TItem> : EventArgs
{
    public TItem Item { get; }
    public int Index { get; }
    public string? PropertyName { get; }

    public ChildPropertyChangedEventArgs(TItem item, int index, string? propertyName)
    {
        Item = item;
        Index = index;
        PropertyName = propertyName;
    }
}