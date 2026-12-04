using QuestConditions.Model;

namespace QuestConditions.Expressions;

/// <summary>
/// ЭТАП 1. Контекст интерпретации: всё, что выражения могут спросить, —
/// и ничего больше. Выражения не знают про <see cref="Player"/>.
///
/// Заготовка собирает контекст из игрока, но это не единственный способ:
/// контекст можно построить из строки сохранения, из тестовых данных
/// или из заглушки. Именно поэтому он отдельный тип.
///
/// Соблазн, которому не надо поддаваться: положить сюда ссылку на Player,
/// World и GameSession. Тогда контекст перестаёт быть контекстом.
/// </summary>
public sealed class Context
{
    public Context(int level, string time,
                   IReadOnlySet<string> items,
                   IReadOnlySet<string> visited,
                   IReadOnlyDictionary<string, int> reputation)
    {
        Level = level;
        Time = time;
        _items = items;
        _visited = visited;
        _reputation = reputation;
    }

    private readonly IReadOnlySet<string> _items;
    private readonly IReadOnlySet<string> _visited;
    private readonly IReadOnlyDictionary<string, int> _reputation;

    public int Level { get; }
    public string Time { get; }

    public bool Has(string item) => _items.Contains(item);

    public bool Visited(string place) => _visited.Contains(place);

    public int Reputation(string faction) =>
        _reputation.TryGetValue(faction, out var value) ? value : 0;

    /// <summary>Удобная сборка из игрока. Не единственная возможная.</summary>
    public static Context From(Player player) =>
        new(player.Level, player.Time, player.Inventory, player.VisitedPlaces, player.Reputation);
}
