namespace QuestConditions.Model;

/// <summary>
/// Игрок. Выражения НЕ должны знать про этот класс напрямую:
/// между ними стоит контекст интерпретации (этап 1).
/// </summary>
public sealed class Player
{
    public int Level { get; set; } = 1;
    public string Time { get; set; } = "день";

    public HashSet<string> Inventory { get; } = new();
    public HashSet<string> VisitedPlaces { get; } = new();
    public Dictionary<string, int> Reputation { get; } = new();

    public bool Has(string item) => Inventory.Contains(item);

    public bool Visited(string place) => VisitedPlaces.Contains(place);

    public int ReputationWith(string faction) =>
        Reputation.TryGetValue(faction, out var value) ? value : 0;

    public override string ToString() =>
        $"уровень {Level}, {Time}, предметов {Inventory.Count}, мест {VisitedPlaces.Count}";
}
