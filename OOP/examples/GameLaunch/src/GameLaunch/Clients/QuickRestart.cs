using GameLaunch.Subsystems;

namespace GameLaunch.Clients;

/// <summary>
/// ЭТАП 0, копия оркестровки №2. Быстрый перезапуск уровня.
///
/// Сравните порядок шагов с MainMenu построчно. Здесь есть расхождение —
/// найдите его и объясните в отчёте, чем оно обернётся в игре.
/// </summary>
public sealed class QuickRestart
{
    private readonly ConfigService _config = new();
    private readonly AssetLoader _assets = new();
    private readonly SaveStorage _saves = new();
    private readonly AudioMixer _audio = new();
    private readonly InputBinder _input = new();

    public GameSession Restart(string level, string saveName)
    {
        Console.WriteLine("Быстрый перезапуск");

        _assets.LoadLevel(level);              // уровень грузим ДО чтения настроек
        _config.Load();
        var save = _saves.Open(saveName);
        _audio.Start(_config.MasterVolume);
        // раскладка ввода не привязывается вовсе

        return new GameSession { Level = level, SaveName = save };
    }
}
