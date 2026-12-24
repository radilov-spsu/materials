namespace WorldInventory.Model;

public sealed record Item(string Name, double Weight)
{
    public override string ToString() => $"{Name} ({Weight:0.##} кг)";
}
