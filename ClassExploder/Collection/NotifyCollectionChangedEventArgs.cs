using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

namespace ClassExploder.Collection;

public class NotifyCollectionChangedEventArgs<T> : EventArgs
{
    private readonly NotifyCollectionChangedAction _action;
    private readonly IList<T>? _newItems;
    private readonly IList<T>? _oldItems;
    private readonly int _newStartingIndex = -1;
    private readonly int _oldStartingIndex = -1;

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a reset change.
    /// </summary>
    /// <param name="action">The action that caused the event (must be Reset).</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
    {
        if (action != NotifyCollectionChangedAction.Reset)
        {
            throw new ArgumentException("Not allowed for non reset", nameof(action));
        }

        _action = action;
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a one-item change.
    /// </summary>
    /// <param name="action">The action that caused the event.</param>
    /// <param name="changedItem">The item affected by the change.</param>
    /// <param name="index">The index where the change occurred.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, T changedItem, int index = -1)
    {
        ThrowIfParameterMismatch(action, changedItem, index);
        
        switch (action)
        {
            case NotifyCollectionChangedAction.Reset:
                break;

            case NotifyCollectionChangedAction.Add:
                _newItems = new ReadOnlyCollection<T>([changedItem]);
                _newStartingIndex = index;
                break;

            case NotifyCollectionChangedAction.Remove:
                _oldItems = new ReadOnlyCollection<T>([changedItem]);
                _oldStartingIndex = index;
                break;
        }

        _action = action;
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a multi-item change.
    /// </summary>
    /// <param name="action">The action that caused the event.</param>
    /// <param name="changedItems">The items affected by the change.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList<T>? changedItems) :
        this(action, changedItems, -1)
    {
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a multi-item change (or a reset).
    /// </summary>
    /// <param name="action">The action that caused the event.</param>
    /// <param name="changedItems">The items affected by the change.</param>
    /// <param name="startingIndex">The index where the change occurred.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList<T>? changedItems,
        int startingIndex)
    {
        ThrowIfParameterMismatch(action, changedItems, startingIndex);
        
        switch (action)
        {
            case NotifyCollectionChangedAction.Reset:
                break;

            case NotifyCollectionChangedAction.Add:
            case NotifyCollectionChangedAction.Remove:

                if (action == NotifyCollectionChangedAction.Add)
                {
                    _newItems = new ReadOnlyCollection<T>(changedItems);
                    _newStartingIndex = startingIndex;
                }
                else
                {
                    _oldItems = new ReadOnlyCollection<T>(changedItems);
                    _oldStartingIndex = startingIndex;
                }

                break;
        }

        _action = action;
    }
    
    public void ThrowIfParameterMismatch<T>(NotifyCollectionChangedAction action, IList<T>? changedItem, int index, [CallerArgumentExpression(nameof(action))] string? actionParameter = null) 
    {
        if (action == NotifyCollectionChangedAction.Reset)
        {
            if (changedItem != null)
            {
                throw new ArgumentException("Reset required that changedItem is null", actionParameter);
            }

            if (index > -1)
            {
                throw new ArgumentException("Negative index not allowed for reset", actionParameter);    
            }
            
        }
        else if (action is NotifyCollectionChangedAction.Add or NotifyCollectionChangedAction.Remove)
        {
            ArgumentNullException.ThrowIfNull(changedItem);
            ArgumentOutOfRangeException.ThrowIfLessThan(index, -1);
        }
        
        else
        {
            throw new ArgumentException("Must be Reset,Add or Remove", actionParameter);
        }
    }
    
    public void ThrowIfParameterMismatch<T>(NotifyCollectionChangedAction action, T changedItem, int? index, [CallerArgumentExpression(nameof(action))] string? actionParameter = null) 
    {
        if (action == NotifyCollectionChangedAction.Reset)
        {
            if (changedItem != null)
            {
                throw new ArgumentException("Reset required that changedItem is null", actionParameter);
            }

            if (index > -1)
            {
                throw new ArgumentException("Negative index not allowed for reset", actionParameter);    
            }
            
        }
        else if (action is not NotifyCollectionChangedAction.Add and not NotifyCollectionChangedAction.Remove)
        {
            throw new ArgumentException("Must be Reset,Add or Remove", actionParameter);
        }
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a one-item Replace event.
    /// </summary>
    /// <param name="action">Can only be a Replace action.</param>
    /// <param name="newItem">The new item replacing the original item.</param>
    /// <param name="oldItem">The original item that is replaced.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, T newItem, T oldItem) :
        this(action, newItem, oldItem, -1)
    {
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a one-item Replace event.
    /// </summary>
    /// <param name="action">Can only be a Replace action.</param>
    /// <param name="newItem">The new item replacing the original item.</param>
    /// <param name="oldItem">The original item that is replaced.</param>
    /// <param name="index">The index of the item being replaced.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, T newItem, T oldItem,
        int index)
    {
        if (action != NotifyCollectionChangedAction.Replace)
        {
            throw new ArgumentException("Wrong action",nameof(action));
        }

        _action = action;
        _newItems = new ReadOnlyCollection<T>([newItem]);
        _oldItems = new ReadOnlyCollection<T>([oldItem]);
        _newStartingIndex = _oldStartingIndex = index;
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a multi-item Replace event.
    /// </summary>
    /// <param name="action">Can only be a Replace action.</param>
    /// <param name="newItems">The new items replacing the original items.</param>
    /// <param name="oldItems">The original items that are replaced.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList<T> newItems, IList<T> oldItems) :
        this(action, newItems, oldItems, -1)
    {
    }

    private void ThrowIfUnexpectedAction(NotifyCollectionChangedAction action,
        NotifyCollectionChangedAction expectedAction, [CallerArgumentExpression(nameof(action))] string? actionParameter = null)
    {
        if (action != expectedAction)
        {
            throw new ArgumentException($"Wrong action. Expected {expectedAction} got {action}", actionParameter);   
        }
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a multi-item Replace event.
    /// </summary>
    /// <param name="action">Can only be a Replace action.</param>
    /// <param name="newItems">The new items replacing the original items.</param>
    /// <param name="oldItems">The original items that are replaced.</param>
    /// <param name="startingIndex">The starting index of the items being replaced.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList<T> newItems, IList<T> oldItems,
        int startingIndex)
    {
        ThrowIfUnexpectedAction(action, NotifyCollectionChangedAction.Replace);

        ArgumentNullException.ThrowIfNull(newItems);
        ArgumentNullException.ThrowIfNull(oldItems);

        _action = action;
        _newItems = new ReadOnlyCollection<T>(newItems);
        _oldItems = new ReadOnlyCollection<T>(oldItems);
        _newStartingIndex = _oldStartingIndex = startingIndex;
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a one-item Move event.
    /// </summary>
    /// <param name="action">Can only be a Move action.</param>
    /// <param name="changedItem">The item affected by the change.</param>
    /// <param name="index">The new index for the changed item.</param>
    /// <param name="oldIndex">The old index for the changed item.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, T changedItem, int index,
        int oldIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        _action = action;
        _newItems = _oldItems = new ReadOnlyCollection<T>([changedItem]);
        _newStartingIndex = index;
        _oldStartingIndex = oldIndex;
    }

    /// <summary>
    /// Construct a NotifyCollectionChangedEventArgs that describes a multi-item Move event.
    /// </summary>
    /// <param name="action">The action that caused the event.</param>
    /// <param name="changedItems">The items affected by the change.</param>
    /// <param name="index">The new index for the changed items.</param>
    /// <param name="oldIndex">The old index for the changed items.</param>
    public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList<T>? changedItems, int index,
        int oldIndex)
    {
        ThrowIfUnexpectedAction(action, NotifyCollectionChangedAction.Move);

        ArgumentOutOfRangeException.ThrowIfNegative(index);

        _action = action;
        _newItems = _oldItems = changedItems is not null ? new ReadOnlyCollection<T>(changedItems) : null;
        _newStartingIndex = index;
        _oldStartingIndex = oldIndex;
    }

    /// <summary>
    /// The action that caused the event.
    /// </summary>
    public NotifyCollectionChangedAction Action => _action;

    /// <summary>
    /// The items affected by the change.
    /// </summary>
    public IList<T>? NewItems => _newItems;

    /// <summary>
    /// The old items affected by the change (for Replace events).
    /// </summary>
    public IList<T>? OldItems => _oldItems;

    /// <summary>
    /// The index where the change occurred.
    /// </summary>
    public int NewStartingIndex => _newStartingIndex;

    /// <summary>
    /// The old index where the change occurred (for Move events).
    /// </summary>
    public int OldStartingIndex => _oldStartingIndex;

    public static implicit operator System.Collections.Specialized.NotifyCollectionChangedEventArgs(
        NotifyCollectionChangedEventArgs<T> args)
    {
        return args.Action switch
        {
            NotifyCollectionChangedAction.Reset => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset),
            NotifyCollectionChangedAction.Add => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add,
                args.NewItems, args.NewStartingIndex),
            NotifyCollectionChangedAction.Remove => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove,
                args.OldItems, args.OldStartingIndex),
            NotifyCollectionChangedAction.Replace => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace,
                args.NewItems, args.OldItems, args.NewStartingIndex),
            NotifyCollectionChangedAction.Move => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Move,
                args.NewItems, args.NewStartingIndex, args.OldStartingIndex),
            _ => throw new ArgumentException("Invalid action", nameof(args))
        };
    }  
}