using LevelEditor.Model;
using LevelEditor.Ui;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: редактор без истории ===\n");

var level = new Level();
var status = new StatusBar();
var screen = new EditorScreen(level, status);
var toolbar = new Toolbar(screen);

Console.WriteLine("Снимок пустого уровня:");
Console.WriteLine($"  {level.Snapshot()}\n");

Console.WriteLine("Дизайнер работает:");
screen.Cursor = new Point(2, 3);
screen.SelectedKind = EnemyKind.Archer;
toolbar.Click(Toolbar.ButtonId.Place);

screen.Cursor = new Point(4, 1);
screen.SelectedKind = EnemyKind.Brute;
toolbar.Click(Toolbar.ButtonId.Place);

screen.Cursor = new Point(2, 3);
screen.SelectedColor = TileColor.Lava;
toolbar.Click(Toolbar.ButtonId.Paint);

toolbar.Click(Toolbar.ButtonId.Brightness);

Console.WriteLine($"\nСнимок после правок:\n  {level.Snapshot()}\n");

Console.WriteLine("Дизайнер жмёт Ctrl+Z:");
toolbar.Click(Toolbar.ButtonId.Undo);

Console.WriteLine($"\nСнимок не изменился:\n  {level.Snapshot()}\n");

Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Сколько в EditorScreen методов-обработчиков и сколько прямых вызовов Level?");
Console.WriteLine("  2. Что нужно знать, чтобы отменить последнюю покраску плитки?");
Console.WriteLine("     А чтобы отменить удаление врага?");
Console.WriteLine("  3. Панель Toolbar знает все операции через enum + switch.");
Console.WriteLine("     Что должно появиться, чтобы кнопка не знала, что она делает?");
Console.WriteLine("  4. OnSaveClicked необратима по природе. Три варианта поведения —");
Console.WriteLine("     выберите один и обоснуйте в отчёте.");
