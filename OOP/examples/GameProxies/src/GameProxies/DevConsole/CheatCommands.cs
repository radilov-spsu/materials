namespace GameProxies.DevConsole;

/// <summary>
/// ЭТАП 0. Консоль разработчика без единой проверки прав:
/// в релизной сборке это доступно кому угодно.
///
/// Задание этапа 0: описать, что сможет сделать игрок, и почему это проблема.
/// Задание этапа 2: вынести проверку прав в заместитель — ЗДЕСЬ не должно
/// появиться ни одного if по роли.
/// </summary>
public sealed class CheatCommands : ICheatCommands
{
    public List<string> Executed { get; } = [];

    public void GiveItem(string item, int count)
    {
        Executed.Add($"GiveItem({item},{count})");
        System.Console.WriteLine($"  выдано: {item} x{count}");
    }

    public void Teleport(string level)
    {
        Executed.Add($"Teleport({level})");
        System.Console.WriteLine($"  телепорт на «{level}»");
    }

    public void SetHealth(int value)
    {
        Executed.Add($"SetHealth({value})");
        System.Console.WriteLine($"  здоровье = {value}");
    }

    public void WipeSaves()
    {
        Executed.Add("WipeSaves()");
        System.Console.WriteLine("  все сохранения удалены");
    }
}
