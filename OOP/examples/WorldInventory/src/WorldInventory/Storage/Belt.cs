using WorldInventory.Model;

namespace WorldInventory.Storage;

/// <summary>
/// Пояс быстрого доступа: массив фиксированной длины, в котором бывают дыры.
/// Пустая ячейка — null, и об этом знает каждый, кто его обходит.
///
/// ЭТАП 1: сюда приходит CreateIterator, и знание про дыры и длину
/// запирается внутри итератора.
/// ЭТАП 4: Version нужен для стратегии версионирования — он уже считается.
/// </summary>
public sealed class Belt
{
    private readonly Item?[] _slots;

    public Belt(int size) => _slots = new Item?[size];

    public int Size => _slots.Length;

    /// <summary>Счётчик изменений. Понадобится на этапе 4, сейчас им никто не пользуется.</summary>
    public int Version { get; private set; }

    /// <summary>Доступ по индексу: именно он заставляет клиента знать про дыры.</summary>
    public Item? this[int index] => _slots[index];

    public void Put(int index, Item item)
    {
        _slots[index] = item;
        Version++;
    }

    public void Remove(int index)
    {
        _slots[index] = null;
        Version++;
    }

    /// <summary>Положить в первую свободную ячейку. Бросает, если свободных нет.</summary>
    public int Add(Item item)
    {
        for (var i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] is not null) continue;
            _slots[i] = item;
            Version++;
            return i;
        }

        throw new InvalidOperationException("на поясе нет свободных ячеек");
    }
}
