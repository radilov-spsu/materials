namespace LevelEditor.Model;

public readonly record struct Point(int X, int Y);

public enum EnemyKind { Grunt, Archer, Brute, Shaman }

public enum TileColor { Grass, Stone, Water, Lava }

public sealed record Enemy(Guid Id, EnemyKind Kind, Point At);

/// <summary>
/// Уровень: враги, цвета плиток, освещение. Всё, что меняют команды.
/// Методы намеренно «тупые»: они только меняют состояние и ничего не знают
/// ни про отмену, ни про журнал.
/// </summary>
public sealed class Level
{
    private readonly Dictionary<Guid, Enemy> _enemies = new();
    private readonly Dictionary<Point, TileColor> _tiles = new();

    public double Brightness { get; set; } = 1.0;

    public IReadOnlyCollection<Enemy> Enemies => _enemies.Values;

    public Guid PlaceEnemy(EnemyKind kind, Point at)
    {
        var enemy = new Enemy(Guid.NewGuid(), kind, at);
        _enemies.Add(enemy.Id, enemy);
        return enemy.Id;
    }

    /// <summary>Вставляет врага с заранее известным идентификатором: нужно для отмены удаления.</summary>
    public void RestoreEnemy(Enemy enemy) => _enemies.Add(enemy.Id, enemy);

    public Enemy GetEnemy(Guid id) => _enemies[id];

    public bool TryGetEnemy(Guid id, out Enemy enemy) => _enemies.TryGetValue(id, out enemy!);

    public void RemoveEnemy(Guid id) => _enemies.Remove(id);

    public void MoveEnemy(Guid id, Point to)
    {
        var enemy = _enemies[id];
        _enemies[id] = enemy with { At = to };
    }

    public TileColor GetTile(Point at) => _tiles.TryGetValue(at, out var color) ? color : TileColor.Grass;

    public void SetTile(Point at, TileColor color) => _tiles[at] = color;

    /// <summary>
    /// Снимок состояния. Тесты сравнивают снимки: это надёжнее, чем сверять
    /// по одному полю, и ловит случай «отменили, но не до конца».
    ///
    /// Идентификаторы врагов в снимок намеренно НЕ входят: при воспроизведении
    /// журнала (этап 4) создаются новые Guid, и уровень должен считаться
    /// тем же самым. Если вам покажется, что идентификаторы нужны, — сначала
    /// объясните в отчёте, как тогда сравнивать воспроизведённый уровень.
    /// </summary>
    public string Snapshot()
    {
        var enemies = _enemies.Values
            .OrderBy(e => e.At.X).ThenBy(e => e.At.Y).ThenBy(e => e.Kind)
            .Select(e => $"{e.Kind}@{e.At.X},{e.At.Y}");

        var tiles = _tiles
            .OrderBy(p => p.Key.X).ThenBy(p => p.Key.Y)
            .Select(p => $"{p.Key.X},{p.Key.Y}={p.Value}");

        return string.Join("|", enemies) + " // " + string.Join("|", tiles)
             + $" // яркость {Brightness:0.##}";
    }
}
