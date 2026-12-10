using Checkpoints.Model;

namespace Checkpoints;

/// <summary>
/// ЭТАП 0. Сохранение «как получилось»: служба лезет в партию напрямую,
/// читает и пишет её поля, и ничто не мешает ей (или кому угодно другому)
/// записать туда невалидное состояние.
///
/// Задание этапа 0: посчитать, сколько свойств Party открыты только ради
/// этого класса, и показать нарушение инварианта.
/// </summary>
public sealed class CheckpointService
{
    private readonly List<Checkpoint> _checkpoints = new();

    public IReadOnlyList<Checkpoint> Checkpoints => _checkpoints;

    /// <summary>Открытая структура: кто угодно может прочитать и поправить.</summary>
    public sealed class Checkpoint
    {
        public string Label { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int Health { get; set; }
        public Point Position { get; set; }
        public List<string> Inventory { get; set; } = new();
        public HashSet<string> Quests { get; set; } = new();
        public HashSet<string> Doors { get; set; } = new();
    }

    public void Save(Party party, string label)
    {
        _checkpoints.Add(new Checkpoint
        {
            Label = label,
            CreatedAt = DateTime.UtcNow,
            Health = party.Health,
            Position = party.Position,

            // ЛОВУШКА ЭТАПА 0: это КОПИЯ списка или та же ссылка?
            // Посмотрите внимательно и проверьте тестом.
            Inventory = party.Inventory,
            Quests = party.CompletedQuests,
            Doors = party.OpenedDoors
        });
    }

    public void Restore(Party party, string label)
    {
        var cp = _checkpoints.LastOrDefault(c => c.Label == label)
                 ?? throw new InvalidOperationException($"чекпойнта «{label}» нет");

        // Восстановление через публичные сеттеры — ни одна проверка партии
        // при этом не выполняется.
        party.Health = cp.Health;
        party.Position = cp.Position;

        party.Inventory.Clear();
        party.Inventory.AddRange(cp.Inventory);

        party.CompletedQuests.Clear();
        foreach (var q in cp.Quests) party.CompletedQuests.Add(q);

        party.OpenedDoors.Clear();
        foreach (var d in cp.Doors) party.OpenedDoors.Add(d);
    }
}
