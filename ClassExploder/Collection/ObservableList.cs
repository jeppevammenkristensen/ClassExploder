using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace ClassExploder.Collection;

public class ObservableList<T> :  IList<T>, IList, IReadOnlyList<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
    private readonly List<T> _items = new List<T>();

    private event NotifyCollectionChangedEventHandler? CollectionChanged;

    event NotifyCollectionChangedEventHandler? INotifyCollectionChanged.CollectionChanged
    {
        add => this.CollectionChanged += value;
        remove => this.CollectionChanged -= value;
    }

    public event EventHandler<NotifyCollectionChangedEventArgs<T>> TypedCollectionChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Raised when a child's property changed. Only works for children implementing INotifyPropertyChanged.
    /// </summary>
    public event EventHandler<ChildPropertyChangedEventArgs<T>>? ChildChanged;

    public ObservableList() { }

    public ObservableList(IEnumerable<T> items)
    {
        foreach (var item in items)
            Add(item);
    }

    private void HookChild(object? item)
    {
        if (item is INotifyPropertyChanged propertyChanged)
        {
            propertyChanged.PropertyChanged += Item_PropertyChanged;    
        }
    }

    private void UnhookChild(object? item)
    {
        if (item is INotifyPropertyChanged withPropertyChanged)
        {
            withPropertyChanged.PropertyChanged -= Item_PropertyChanged;
        }
    }

    private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is T item)
        {
            int index = _items.IndexOf(item);
            if (index >= 0)
                ChildChanged?.Invoke(this, new ChildPropertyChangedEventArgs<T>(item, index, e.PropertyName));
        }
    }

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void OnCollectionChanged(NotifyCollectionChangedEventArgs<T> args)
    {
        CollectionChanged?.Invoke(this, args);
        TypedCollectionChanged?.Invoke(this, args);   
    }

    public int Count => _items.Count;
    public bool IsReadOnly => false;

    public T this[int index]
    {
        get => _items[index];
        set
        {
            if (object.Equals(_items[index], value))
                return;

            UnhookChild(_items[index]);
            var old = _items[index];
            _items[index] = value;
            HookChild(value);

            OnPropertyChanged("Item[]");
            OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
                NotifyCollectionChangedAction.Replace, value, old, index));
        }
    }

    public void Add(T item)
    {
        _items.Add(item);
        HookChild(item as INotifyPropertyChanged);
        OnPropertyChanged(nameof(Count));
        OnPropertyChanged("Item[]");
        OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
            NotifyCollectionChangedAction.Add, item, _items.Count - 1));
    }

    public void Insert(int index, T item)
    {
        _items.Insert(index, item);
        HookChild(item as INotifyPropertyChanged);
        OnPropertyChanged(nameof(Count));
        OnPropertyChanged("Item[]");
        OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
            NotifyCollectionChangedAction.Add, item, index));
    }

    public bool Remove(T item)
    {
        int index = _items.IndexOf(item);
        if (index < 0)
            return false;
        UnhookChild(item as INotifyPropertyChanged);
        _items.RemoveAt(index);
        OnPropertyChanged(nameof(Count));
        OnPropertyChanged("Item[]");
        OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
            NotifyCollectionChangedAction.Remove, item, index));
        return true;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        var removed = _items[index];
        UnhookChild(removed as INotifyPropertyChanged);
        _items.RemoveAt(index);
        OnPropertyChanged(nameof(Count));
        OnPropertyChanged("Item[]");
        OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
            NotifyCollectionChangedAction.Remove, removed, index));
    }

    public void Clear()
    {
        foreach (var i in _items)
            UnhookChild(i as INotifyPropertyChanged);
        _items.Clear();
        OnPropertyChanged(nameof(Count));
        OnPropertyChanged("Item[]");
        OnCollectionChanged(new NotifyCollectionChangedEventArgs<T>(
            NotifyCollectionChangedAction.Reset));
    }

    public bool Contains(T item) => _items.Contains(item);
    public int IndexOf(T item) => _items.IndexOf(item);
    public void CopyTo(T[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

    #region Explicit interface implementations

    object? IList.this[int index]
    {
        get => this[index]!;
        set
        {
            if (value is not T t)
                throw new ArgumentException("value is not of the correct type.");
            this[index] = t;
        }
    }

    int IList.Add(object? value)
    {
        if (value is not T t)
            throw new ArgumentException("value is not of the correct type.");
        Add(t);
        return _items.Count - 1;
    }

    bool IList.Contains(object? value) => value is T t && Contains(t);

    int IList.IndexOf(object? value) => value is T t ? IndexOf(t) : -1;

    void IList.Insert(int index, object? value)
    {
        if (value is not T t)
            throw new ArgumentException("value is not of the correct type.");
        Insert(index, t);
    }

    void IList.Remove(object? value)
    {
        if (value is T t)
            Remove(t);
    }

    bool IList.IsFixedSize => false;
    bool IList.IsReadOnly => false;

    void ICollection.CopyTo(Array array, int index)
    {
        if (array is T[] tArr)
            CopyTo(tArr, index);
        else
            throw new ArgumentException("array is not of the correct type.");
    }

    bool ICollection.IsSynchronized => false;
    object ICollection.SyncRoot => this;

    #endregion

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}