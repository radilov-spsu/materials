namespace Inventory.Domain;

/// <summary>Лист дерева: обычный предмет. С сумкой его ничего не связывает.</summary>
public sealed class Item
{
    public required string Name { get; init; }
    public required double Weight { get; init; }
    public required int Value { get; init; }

    public override string ToString() => $"{Name} ({Weight} кг, {Value} зол.)";
}
