namespace TMPSLabs.Lab4.Domain.Mementos;

// Narrow Memento interface: exposes only display metadata to the Caretaker
// while keeping captured player and room state hidden inside GameMemento.
public interface IGameMemento
{
    string RoomName { get; }

    int PlayerHealth { get; }
}
