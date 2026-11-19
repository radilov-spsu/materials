namespace GameLaunch.Subsystems;

public sealed class InputBinder : Subsystem
{
    public string? Layout { get; private set; }

    public void Bind(string layout)
    {
        Enter("привязка раскладки");
        Layout = layout;
        Console.WriteLine($"  [input] раскладка «{layout}» привязана");
    }

    public override void Shutdown()
    {
        if (Started) Console.WriteLine("  [input] ввод отвязан");
        base.Shutdown();
    }
}
