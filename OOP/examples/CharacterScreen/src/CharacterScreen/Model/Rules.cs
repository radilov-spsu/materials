namespace CharacterScreen.Model;

public enum Race { Human, Orc, Elf, Dwarf }

public enum CharClass { Warrior, Berserker, Scholar, Ranger, Priest }

public enum Weapon { Sword, Axe, Bow, Staff, Dagger, Mace }

public enum MagicSchool { None, Fire, Water, Life }

/// <summary>
/// Справочник правил: что с чем совместимо. Вынесен отдельно, чтобы
/// логика зависимостей не смешивалась с хранением данных.
/// На этапе 1 правилами пользуется посредник; сейчас — сами элементы.
/// </summary>
public static class Rules
{
    public static IReadOnlyList<CharClass> ClassesFor(Race race) => race switch
    {
        Race.Orc => new[] { CharClass.Warrior, CharClass.Berserker },
        Race.Elf => new[] { CharClass.Scholar, CharClass.Ranger, CharClass.Priest },
        Race.Dwarf => new[] { CharClass.Warrior, CharClass.Berserker, CharClass.Priest },
        _ => Enum.GetValues<CharClass>()
    };

    public static IReadOnlyList<Weapon> WeaponsFor(CharClass cls) => cls switch
    {
        CharClass.Warrior => new[] { Weapon.Sword, Weapon.Axe },
        CharClass.Berserker => new[] { Weapon.Axe },
        CharClass.Scholar => new[] { Weapon.Staff, Weapon.Dagger },
        CharClass.Ranger => new[] { Weapon.Bow, Weapon.Dagger },
        CharClass.Priest => new[] { Weapon.Mace, Weapon.Staff },
        _ => Enum.GetValues<Weapon>()
    };

    /// <summary>
    /// Классы, которым доступно это оружие. Обратите внимание: у меча, лука
    /// и булавы владелец ровно один — именно на этом держится «удобная функция»
    /// списка оружия и возникающий из неё цикл.
    /// </summary>
    public static IReadOnlyList<CharClass> ClassesOwning(Weapon weapon) =>
        Enum.GetValues<CharClass>().Where(c => WeaponsFor(c).Contains(weapon)).ToList();

    public static IReadOnlyList<MagicSchool> MagicFor(CharClass cls) => cls switch
    {
        CharClass.Scholar => new[] { MagicSchool.Fire, MagicSchool.Water },
        CharClass.Priest => new[] { MagicSchool.Life, MagicSchool.Water },
        _ => new[] { MagicSchool.None }
    };

    /// <summary>Классы, запрещённые в хардкоре.</summary>
    public static readonly CharClass[] ForbiddenInHardcore = { CharClass.Scholar, CharClass.Priest };

    /// <summary>Бонус к характеристикам от расы: сила, ловкость, разум.</summary>
    public static (int Str, int Dex, int Int) BonusFor(Race race) => race switch
    {
        Race.Orc => (3, 0, -1),
        Race.Elf => (-1, 2, 2),
        Race.Dwarf => (2, -1, 0),
        _ => (0, 0, 0)
    };

    public const int StatPointBudget = 10;
}
