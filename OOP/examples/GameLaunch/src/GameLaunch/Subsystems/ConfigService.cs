namespace GameLaunch.Subsystems;

public sealed class ConfigService : Subsystem
{
    public int MasterVolume { get; private set; } = 80;
    public string Layout { get; private set; } = "qwerty";
    public int MinSaveVersion { get; private set; } = 3;

    public void Load()
    {
        Enter("чтение настроек");
        Console.WriteLine("  [config] настройки прочитаны");
    }
}
