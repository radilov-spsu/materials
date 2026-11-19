namespace GameLaunch.Subsystems;

public sealed class SaveStorage : Subsystem
{
    /// <summary>Версия формата сохранения — пригодится для правила на этапе 3.</summary>
    public int Version { get; set; } = 4;

    public string Open(string saveName)
    {
        Enter("открытие сохранения");
        Console.WriteLine($"  [saves] сохранение «{saveName}» открыто (версия {Version})");
        return saveName;
    }
}
