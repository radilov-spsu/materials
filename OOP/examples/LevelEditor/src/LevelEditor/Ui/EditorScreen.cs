using LevelEditor.Model;

namespace LevelEditor.Ui;

/// <summary>
/// ЭТАП 0. Экран редактора вызывает методы уровня напрямую.
/// Следов не остаётся: ни отменить, ни повторить, ни записать в журнал.
///
/// Посчитайте: сколько здесь методов-обработчиков и сколько прямых вызовов
/// уровня. Столько мест придётся тронуть, чтобы добавить отмену «в лоб».
/// </summary>
public sealed class EditorScreen
{
    private readonly Level _level;
    private readonly StatusBar _status;

    public EnemyKind SelectedKind { get; set; } = EnemyKind.Grunt;
    public TileColor SelectedColor { get; set; } = TileColor.Stone;
    public Point Cursor { get; set; } = new(0, 0);
    public Guid? SelectedEnemy { get; set; }

    public EditorScreen(Level level, StatusBar status)
    {
        _level = level;
        _status = status;
    }

    public void OnPlaceEnemyClicked()
    {
        _level.PlaceEnemy(SelectedKind, Cursor);
        _status.Show($"Поставлен {SelectedKind} в {Cursor.X},{Cursor.Y}");
    }

    public void OnDeleteEnemyClicked()
    {
        if (SelectedEnemy is null)
        {
            _status.Show("Враг не выбран");
            return;
        }

        _level.RemoveEnemy(SelectedEnemy.Value);
        _status.Show("Враг удалён");
        SelectedEnemy = null;
    }

    public void OnMoveEnemyClicked(Point to)
    {
        if (SelectedEnemy is null)
        {
            _status.Show("Враг не выбран");
            return;
        }

        _level.MoveEnemy(SelectedEnemy.Value, to);
        _status.Show($"Враг перемещён в {to.X},{to.Y}");
    }

    public void OnPaintTileClicked()
    {
        _level.SetTile(Cursor, SelectedColor);
        _status.Show($"Плитка {Cursor.X},{Cursor.Y} покрашена в {SelectedColor}");
    }

    public void OnBrightnessChanged(double value)
    {
        _level.Brightness = value;
        _status.Show($"Яркость {value:0.##}");
    }

    public void OnSaveClicked()
    {
        // Необратимая по природе операция: файл уже записан на диск.
        // Решите на этапе 1, что с такими делать.
        File.WriteAllText("level.snapshot.txt", _level.Snapshot());
        _status.Show("Сохранено на диск");
    }

    public void OnUndoClicked()
    {
        // ЭТАП 0: отменить нечего — нет ни истории, ни того, что было до изменения.
        _status.Show("Отмена не реализована");
    }

    public void OnRedoClicked()
    {
        _status.Show("Повтор не реализован");
    }
}

public sealed class StatusBar
{
    public List<string> Lines { get; } = new();

    public void Show(string text)
    {
        Lines.Add(text);
        Console.WriteLine($"  [статус] {text}");
    }
}
