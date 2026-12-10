namespace CombatEvents.Subsystems;

/// <summary>Полоса здоровья над противником.</summary>
public sealed class HealthBar
{
    public int UpdateCount { get; private set; }
    public double LastShown { get; private set; } = 1.0;

    public void Show(double fraction)
    {
        UpdateCount++;
        LastShown = fraction;
    }

    public void Hide() => UpdateCount++;
}

/// <summary>Журнал боя: строки, которые видит игрок.</summary>
public sealed class CombatLog
{
    public List<string> Lines { get; } = new();

    public void Write(string line) => Lines.Add(line);
}

/// <summary>Счётчик достижений. Сам является источником событий — отсюда каскад.</summary>
public sealed class AchievementTracker
{
    private readonly SoundSystem _sound;
    private readonly CombatLog _log;

    public AchievementTracker(SoundSystem sound, CombatLog log)
    {
        _sound = sound;
        _log = log;
    }

    public int Kills { get; private set; }
    public List<string> Unlocked { get; } = new();

    public void OnKill()
    {
        Kills++;

        if (Kills == 1) Unlock("Первая кровь");
        if (Kills == 10) Unlock("Десяток");
        if (Kills == 100) Unlock("Сотня");
    }

    private void Unlock(string title)
    {
        Unlocked.Add(title);
        // достижение само порождает два вызова — это и есть каскад,
        // который на этапе 4 надо будет посчитать
        _sound.Play("achievement");
        _log.Write($"достижение: {title}");
    }
}

public sealed class SoundSystem
{
    public List<string> Played { get; } = new();

    public void Play(string cue) => Played.Add(cue);
}

/// <summary>Аналитика. Нужна только в отладочной сборке — смотрите, как это сделано.</summary>
public sealed class Analytics
{
    public List<string> Events { get; } = new();

    public void Track(string name, double value) => Events.Add($"{name}={value:0.##}");
}

/// <summary>ИИ союзников: реагирует на гибель противника.</summary>
public sealed class AllyAi
{
    public int RetargetCount { get; private set; }

    public void Retarget() => RetargetCount++;
}
