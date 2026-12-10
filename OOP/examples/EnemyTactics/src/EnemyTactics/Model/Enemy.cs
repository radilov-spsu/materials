namespace EnemyTactics.Model;

public sealed class Enemy
{
    public Enemy(string name, Behaviour behaviour, WeaponKind weapon, Point at, double health = 100)
    {
        Name = name;
        Behaviour = behaviour;
        Weapon = weapon;
        Position = at;
        Health = health;
    }

    public string Name { get; }
    public Behaviour Behaviour { get; set; }
    public WeaponKind Weapon { get; set; }
    public Point Position { get; set; }
    public double Health { get; set; }
    public double MaxHealth { get; init; } = 100;

    public double HealthFraction => MaxHealth <= 0 ? 0 : Health / MaxHealth;

    public double PreferredRange => Weapon switch
    {
        WeaponKind.Sword => 1.5,
        WeaponKind.Bow => 8.0,
        WeaponKind.Staff => 6.0,
        _ => 3.0
    };

    public double Speed => Weapon == WeaponKind.Sword ? 1.2 : 0.9;

    public override string ToString() =>
        $"{Name} ({Behaviour}, {Weapon}, {Health:0}/{MaxHealth:0} hp)";
}
