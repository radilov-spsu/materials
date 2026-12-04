using LevelEditor.Model;

namespace LevelEditor.Ui;

/// <summary>
/// ЭТАП 0. Панель инструментов: шесть кнопок, и каждая знает, какой метод экрана
/// вызвать. Enum + switch — то есть панель знает все операции редактора по именам.
///
/// На этапе 1 кнопка должна знать только ICommand, а этот switch исчезнуть.
/// </summary>
public sealed class Toolbar
{
    private readonly EditorScreen _screen;

    public Toolbar(EditorScreen screen) => _screen = screen;

    public enum ButtonId { Place, Delete, Move, Paint, Brightness, Save, Undo, Redo }

    public void Click(ButtonId id)
    {
        switch (id)
        {
            case ButtonId.Place: _screen.OnPlaceEnemyClicked(); break;
            case ButtonId.Delete: _screen.OnDeleteEnemyClicked(); break;
            case ButtonId.Move: _screen.OnMoveEnemyClicked(new Point(5, 5)); break;
            case ButtonId.Paint: _screen.OnPaintTileClicked(); break;
            case ButtonId.Brightness: _screen.OnBrightnessChanged(0.5); break;
            case ButtonId.Save: _screen.OnSaveClicked(); break;
            case ButtonId.Undo: _screen.OnUndoClicked(); break;
            case ButtonId.Redo: _screen.OnRedoClicked(); break;
            default: throw new ArgumentOutOfRangeException(nameof(id));
        }
    }
}
