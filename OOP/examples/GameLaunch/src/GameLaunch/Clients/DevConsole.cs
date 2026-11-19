using GameLaunch.Subsystems;

namespace GameLaunch.Clients;

/// <summary>
/// ЭТАП 0, копия оркестровки №3 — и одновременно сценарий, который на этапе 2
/// должен остаться работающим В ОБХОД фасада.
///
/// Консоли разработчика нужен тонкий контроль: загрузить уровень без сохранения,
/// подменить микшер заглушкой, не трогать сеть. В две операции фасада это не ляжет —
/// и это нормально: фасад упрощает, но не запирает.
/// </summary>
public sealed class DevConsole
{
    public AssetLoader Assets { get; } = new();
    public ConfigService Config { get; } = new();
    public AudioMixer Audio { get; } = new();

    public GameSession LoadLevelOnly(string level)
    {
        Console.WriteLine("Консоль разработчика: загрузка уровня без сохранения");

        Config.Load();
        Assets.LoadLevel(level);
        Audio.Start(volume: 0);                // тишина — специально для отладки

        return new GameSession { Level = level, SaveName = "(нет)" };
    }
}
