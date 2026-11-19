using GameLaunch.Subsystems;

namespace GameLaunch.Clients;

/// <summary>
/// ЭТАП 0, копия оркестровки №1. Главное меню знает ВСЕ шесть подсистем,
/// их порядок и обработку ошибок.
/// </summary>
public sealed class MainMenu
{
    private readonly ConfigService _config = new();
    private readonly AssetLoader _assets = new();
    private readonly SaveStorage _saves = new();
    private readonly AudioMixer _audio = new();
    private readonly InputBinder _input = new();
    private readonly NetworkClient _net = new();

    public GameSession Start(string level, string saveName, bool networked)
    {
        Console.WriteLine("Главное меню: запуск");

        _config.Load();
        var save = _saves.Open(saveName);
        _assets.LoadLevel(level);
        _audio.Start(_config.MasterVolume);
        _input.Bind(_config.Layout);
        if (networked) _net.Connect();

        return new GameSession { Level = level, SaveName = save, Networked = networked };
    }
}
