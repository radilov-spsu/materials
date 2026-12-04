using CharacterScreen.Model;

namespace CharacterScreen.Widgets;

/// <summary>
/// ЭТАП 0. Распределение характеристик. Знает про кнопку, предпросмотр и подсказку.
///
/// Этап 2.3 требует использовать этот класс на другом экране («повышение уровня»)
/// БЕЗ единой правки. Посмотрите на поля ниже и оцените, насколько это сейчас реально.
/// </summary>
public sealed class StatPanel : Widget
{
    private CreateButton _create = null!;
    private PreviewPane _preview = null!;
    private HintLabel _hint = null!;

    public StatPanel() : base("характеристики") { }

    public int Strength { get; private set; }
    public int Dexterity { get; private set; }
    public int Intellect { get; private set; }

    private (int Str, int Dex, int Int) _raceBonus;

    public int Spent => Strength + Dexterity + Intellect;
    public int Remaining => Rules.StatPointBudget - Spent;
    public bool AllPointsSpent => Remaining == 0;

    public bool Locked { get; private set; }

    public void Wire(CreateButton create, PreviewPane preview, HintLabel hint)
    {
        _create = create;
        _preview = preview;
        _hint = hint;
    }

    public void ApplyRaceBonus(Race race)
    {
        CountRefresh();
        _raceBonus = Rules.BonusFor(race);
        _preview.Refresh();
    }

    public (int Str, int Dex, int Int) Totals =>
        (Strength + _raceBonus.Str, Dexterity + _raceBonus.Dex, Intellect + _raceBonus.Int);

    public void Lock(bool locked)
    {
        CountRefresh();
        Locked = locked;
        IsEnabled = !locked;
    }

    public void Distribute(int str, int dex, int intel)
    {
        if (Locked)
        {
            _hint.Show("В хардкоре характеристики не переназначить");
            return;
        }

        if (str < 0 || dex < 0 || intel < 0)
            throw new ArgumentOutOfRangeException(nameof(str), "Очки не могут быть отрицательными");

        if (str + dex + intel > Rules.StatPointBudget)
            throw new ArgumentOutOfRangeException(nameof(str),
                $"Бюджет очков — {Rules.StatPointBudget}, запрошено {str + dex + intel}");

        Strength = str;
        Dexterity = dex;
        Intellect = intel;
        Changed();
    }

    protected override void OnChanged()
    {
        _create.Recheck();
        _preview.Refresh();
        _hint.Show(AllPointsSpent ? "Очки распределены" : $"Осталось очков: {Remaining}");
    }
}

/// <summary>ЭТАП 0. Переключатель хардкора: влияет на классы и на характеристики.</summary>
public sealed class HardcoreToggle : Widget
{
    private ClassList _classes = null!;
    private StatPanel _stats = null!;
    private PreviewPane _preview = null!;
    private HintLabel _hint = null!;

    public HardcoreToggle() : base("хардкор") { }

    public bool IsOn { get; private set; }

    public void Wire(ClassList classes, StatPanel stats, PreviewPane preview, HintLabel hint)
    {
        _classes = classes;
        _stats = stats;
        _preview = preview;
        _hint = hint;
    }

    public void Toggle(bool on)
    {
        IsOn = on;
        Changed();
    }

    protected override void OnChanged()
    {
        if (IsOn)
            _classes.Forbid(Rules.ForbiddenInHardcore);

        _stats.Lock(IsOn);
        _preview.Refresh();
        _hint.Show(IsOn ? "Хардкор включён" : "Хардкор выключен");
    }
}

/// <summary>
/// ЭТАП 0. Кнопка «Создать». Знает про характеристики и класс, чтобы спросить их сама.
/// </summary>
public sealed class CreateButton : Widget
{
    private StatPanel _stats = null!;
    private ClassList _classes = null!;

    public CreateButton() : base("создать") { }

    public void Wire(StatPanel stats, ClassList classes)
    {
        _stats = stats;
        _classes = classes;
    }

    public void Recheck()
    {
        CountRefresh();
        IsEnabled = _stats.AllPointsSpent && _classes.Selected is not null;
    }

    protected override void OnChanged() { }
}

/// <summary>
/// ЭТАП 0. Предпросмотр. Читает ПЯТЬ элементов, чтобы собрать описание персонажа.
/// </summary>
public sealed class PreviewPane : Widget
{
    private RaceList _races = null!;
    private ClassList _classes = null!;
    private StatPanel _stats = null!;
    private WeaponList _weapons = null!;
    private MagicList _magic = null!;

    public PreviewPane() : base("предпросмотр") { }

    public string Text { get; private set; } = "";

    public void Wire(RaceList races, ClassList classes, StatPanel stats,
                     WeaponList weapons, MagicList magic)
    {
        _races = races;
        _classes = classes;
        _stats = stats;
        _weapons = weapons;
        _magic = magic;
    }

    public void Refresh()
    {
        CountRefresh();
        var (str, dex, intel) = _stats.Totals;
        Text = $"{_races.Selected} / {_classes.Selected?.ToString() ?? "класс не выбран"} / " +
               $"{_weapons.Selected?.ToString() ?? "без оружия"} / {_magic.Selected} / " +
               $"сила {str}, ловкость {dex}, разум {intel}";
    }

    protected override void OnChanged() => Refresh();
}

/// <summary>ЭТАП 0. Подсказка внизу экрана. Единственный элемент, который ничего не знает.</summary>
public sealed class HintLabel : Widget
{
    public HintLabel() : base("подсказка") { }

    public List<string> Lines { get; } = new();

    public string Last => Lines.Count == 0 ? "" : Lines[^1];

    public void Show(string text)
    {
        CountRefresh();
        Lines.Add(text);
    }

    protected override void OnChanged() { }
}
