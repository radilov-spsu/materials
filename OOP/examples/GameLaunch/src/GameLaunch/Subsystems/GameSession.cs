namespace GameLaunch.Subsystems;

/// <summary>Результат успешного запуска.</summary>
public sealed class GameSession
{
    public required string Level { get; init; }
    public required string SaveName { get; init; }
    public bool Networked { get; init; }

    public override string ToString() =>
        $"сессия: уровень «{Level}», сохранение «{SaveName}»" + (Networked ? ", сетевая" : "");
}

/// <summary>Общая база подсистем: учёт вызовов и управляемый сбой — для тестов.</summary>
public abstract class Subsystem
{
    public int Calls { get; private set; }
    public bool FailNext { get; set; }
    public bool Started { get; private set; }

    protected void Enter(string what)
    {
        Calls++;
        if (FailNext) throw new InvalidOperationException($"{GetType().Name}: сбой на шаге «{what}»");
        Started = true;
    }

    public virtual void Shutdown() => Started = false;
}
