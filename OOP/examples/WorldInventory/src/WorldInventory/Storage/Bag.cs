using WorldInventory.Model;

namespace WorldInventory.Storage;

/// <summary>
/// Узел дерева сумок — компоновщик из лабораторной 7.
/// Сумка содержит предметы и другие сумки.
///
/// ЭТАП 5: по этому дереву нужны три обхода — в глубину, в ширину
/// и только по листьям. Сейчас обход живёт в клиентском коде рекурсией.
/// </summary>
public sealed class Bag
{
    private readonly List<object> _children = new();   // Item или Bag

    public Bag(string name) => Name = name;

    public string Name { get; }

    public int Version { get; private set; }

    public IReadOnlyList<object> Children => _children;

    public Bag Add(Item item)
    {
        _children.Add(item);
        Version++;
        return this;
    }

    public Bag Add(Bag bag)
    {
        _children.Add(bag);
        Version++;
        return this;
    }

    public void RemoveAt(int index)
    {
        _children.RemoveAt(index);
        Version++;
    }
}
