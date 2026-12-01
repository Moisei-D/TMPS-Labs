namespace TMPSLabs.Lab4.Domain.Mementos;

// Caretaker: manages a LIFO history of saved checkpoints without knowing or
// mutating the internal details of the captured game state.
public sealed class CheckpointHistory
{
    private readonly Stack<IGameMemento> _checkpoints = new();

    public int Count => _checkpoints.Count;

    public bool HasCheckpoints => _checkpoints.Count > 0;

    public void Save(IGameMemento memento)
    {
        _checkpoints.Push(memento);
    }

    public bool TryRestore(out IGameMemento? memento)
    {
        return _checkpoints.TryPop(out memento);
    }
}
