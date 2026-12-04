namespace InputChain.Damage;

public enum DamageType
{
    Physical,
    Fire,
    Poison,
    Arcane
}

/// <summary>
/// Запрос на нанесение урона. На этапе 3 он проходит через всю цепочку,
/// и каждое звено может его изменить, усилить или прервать.
/// Поле Amount изменяемое намеренно: звенья правят величину по пути.
/// </summary>
public sealed class DamageRequest
{
    public DamageRequest(double amount, DamageType type, bool isCritical = false)
    {
        Amount = amount;
        Type = type;
        IsCritical = isCritical;
    }

    public double Amount { get; set; }
    public DamageType Type { get; }
    public bool IsCritical { get; }

    /// <summary>Поставлено звеном, которое решило, что дальше идти не надо.</summary>
    public bool Blocked { get; set; }

    /// <summary>Журнал того, что сделало каждое звено. Нужен отчёту и тестам.</summary>
    public List<string> Trace { get; } = new();

    public void Log(string line) => Trace.Add(line);

    public override string ToString() =>
        $"{Amount:0.##} {Type}{(IsCritical ? " (крит)" : "")}{(Blocked ? " [остановлен]" : "")}";
}
