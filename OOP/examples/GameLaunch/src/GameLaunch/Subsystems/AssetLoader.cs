namespace GameLaunch.Subsystems;

public sealed class AssetLoader : Subsystem
{
    public string? LoadedLevel { get; private set; }

    public void LoadLevel(string level)
    {
        Enter("загрузка уровня");
        LoadedLevel = level;
        Console.WriteLine($"  [assets] уровень «{level}» загружен");
    }

    public override void Shutdown()
    {
        if (Started) Console.WriteLine("  [assets] ресурсы выгружены");
        LoadedLevel = null;
        base.Shutdown();
    }
}
