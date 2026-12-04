namespace InputChain.Damage;

/// <summary>
/// Цель урона. Всё, что нужно звеньям конвейера этапа 3:
/// щит, броня, сопротивления, здоровье.
/// </summary>
public sealed class Target
{
    public double Shield { get; set; }
    public double Armor { get; set; }
    public double Health { get; set; } = 100;
    public bool IsInvulnerable { get; set; }

    /// <summary>Сопротивление по типу урона: 0.25 означает «минус четверть».</summary>
    public Dictionary<DamageType, double> Resistance { get; } = new();

    public double ResistanceFor(DamageType type) =>
        Resistance.TryGetValue(type, out var value) ? value : 0;

    public bool IsAlive => Health > 0;

    public override string ToString() =>
        $"щит {Shield:0.##}, броня {Armor:0.##}, здоровье {Health:0.##}";
}
