namespace Inventory.Domain;

/// <summary>
/// Узел дерева: сумка. Обратите внимание на тип содержимого — List&lt;object&gt;.
/// Именно он и заставляет клиента писать проверки типа.
/// </summary>
public sealed class Bag
{
    public required string Name { get; init; }
    public required double OwnWeight { get; init; }

    public List<object> Contents { get; } = [];

    public void Put(object entry) => Contents.Add(entry);

    public override string ToString() => $"{Name} (сумка, {OwnWeight} кг пустая)";
}
