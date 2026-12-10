namespace Checkpoints.Model;

public readonly record struct Point(int X, int Y);

/// <summary>
/// ЭТАП 0. Партия в походе.
///
/// Обратите внимание на сеттеры: половина из них появилась ТОЛЬКО ради
/// CheckpointService, которому надо было читать и писать состояние.
/// Инварианты, которые соблюдают методы, сеттеры не соблюдают.
///
/// Задание этапа 0: выписать такие свойства, показать нарушение инварианта
/// и посчитать, сколько классов знают внутреннее устройство партии.
/// </summary>
public sealed class Party
{
    public const int MaxHealth = 100;
    public const int InventoryLimit = 12;

    private readonly List<string> _inventory = new();
    private readonly HashSet<string> _completedQuests = new();
    private readonly HashSet<string> _openedDoors = new();

    public string Name { get; set; } = "Отряд";

    /// <summary>
    /// ИНВАРИАНТ: 0 ≤ Health ≤ MaxHealth, и живая партия имеет Health > 0.
    /// Метод TakeDamage его соблюдает. Сеттер — нет.
    /// </summary>
    public int Health { get; set; } = MaxHealth;

    public Point Position { get; set; }

    /// <summary>
    /// Открыт ради сохранения. Возвращает ЖИВОЙ список: кто угодно может
    /// добавить в инвентарь мимо лимита.
    /// </summary>
    public List<string> Inventory => _inventory;

    public HashSet<string> CompletedQuests => _completedQuests;

    public HashSet<string> OpenedDoors => _openedDoors;

    public bool IsAlive => Health > 0;

    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void Pick(string item)
    {
        if (_inventory.Count >= InventoryLimit)
            throw new InvalidOperationException($"в инвентаре не больше {InventoryLimit} предметов");
        _inventory.Add(item);
    }

    public void MoveTo(Point p)
    {
        if (!IsAlive) throw new InvalidOperationException("мёртвая партия не ходит");
        Position = p;
    }

    public void CompleteQuest(string quest) => _completedQuests.Add(quest);

    public void OpenDoor(string door) => _openedDoors.Add(door);

    /// <summary>Снимок для сравнения в тестах. Не хранитель — просто строка.</summary>
    public string Snapshot() =>
        $"{Name} hp={Health} at={Position.X},{Position.Y} " +
        $"inv=[{string.Join(",", _inventory.OrderBy(x => x))}] " +
        $"quests=[{string.Join(",", _completedQuests.OrderBy(x => x))}] " +
        $"doors=[{string.Join(",", _openedDoors.OrderBy(x => x))}]";

    public override string ToString() => Snapshot();
}
