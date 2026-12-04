using CharacterScreen.Model;

namespace CharacterScreen.Widgets;

/// <summary>
/// ЭТАП 0. Список расы. Знает про ЧЕТЫРЕ других элемента.
/// Попробуйте написать тест на этот класс, не создавая остальные семь.
/// </summary>
public sealed class RaceList : Widget
{
    private ClassList _classes = null!;
    private StatPanel _stats = null!;
    private PreviewPane _preview = null!;
    private HintLabel _hint = null!;

    public RaceList() : base("раса") { }

    public Race Selected { get; private set; } = Race.Human;

    public IReadOnlyList<Race> Available { get; private set; } = Enum.GetValues<Race>();

    /// <summary>Связи раздаются после создания всех элементов: иначе не собрать цикл.</summary>
    public void Wire(ClassList classes, StatPanel stats, PreviewPane preview, HintLabel hint)
    {
        _classes = classes;
        _stats = stats;
        _preview = preview;
        _hint = hint;
    }

    public void Select(Race race)
    {
        if (!Available.Contains(race)) return;
        Selected = race;
        Changed();
    }

    protected override void OnChanged()
    {
        _classes.FilterBy(Selected);
        _stats.ApplyRaceBonus(Selected);
        _preview.Refresh();
        _hint.Show($"Раса: {Selected}");
    }
}

/// <summary>
/// ЭТАП 0. Список класса. Знает про ПЯТЬ других элементов
/// и участвует в циклической зависимости с <see cref="WeaponList"/>.
/// </summary>
public sealed class ClassList : Widget
{
    private WeaponList _weapons = null!;
    private MagicList _magic = null!;
    private CreateButton _create = null!;
    private PreviewPane _preview = null!;
    private HintLabel _hint = null!;

    public ClassList() : base("класс") { }

    public CharClass? Selected { get; private set; }

    public IReadOnlyList<CharClass> Available { get; private set; } = Enum.GetValues<CharClass>();

    public void Wire(WeaponList weapons, MagicList magic, CreateButton create,
                     PreviewPane preview, HintLabel hint)
    {
        _weapons = weapons;
        _magic = magic;
        _create = create;
        _preview = preview;
        _hint = hint;
    }

    public void FilterBy(Race race)
    {
        CountRefresh();
        Available = Rules.ClassesFor(race);

        if (Selected is not null && !Available.Contains(Selected.Value))
        {
            // Выбранный класс стал недопустим. Сбрасываем — и это тоже изменение,
            // о котором надо сообщить. Кому именно — приходится помнить руками.
            Selected = null;
            _weapons.FilterBy(null);
            _magic.FilterBy(null);
            _create.Recheck();
            _hint.Show("Класс сброшен: раса его не допускает");
        }
    }

    public void Forbid(IEnumerable<CharClass> forbidden)
    {
        CountRefresh();
        Available = Available.Except(forbidden).ToList();

        if (Selected is not null && !Available.Contains(Selected.Value))
        {
            Selected = null;
            _weapons.FilterBy(null);
            _magic.FilterBy(null);
            _create.Recheck();
            _hint.Show("Класс сброшен: хардкор его не допускает");
        }
    }

    public void Select(CharClass cls)
    {
        if (!Available.Contains(cls)) return;
        Selected = cls;
        Changed();
    }

    protected override void OnChanged()
    {
        _weapons.FilterBy(Selected);
        _magic.FilterBy(Selected);
        _create.Recheck();
        _preview.Refresh();
        _hint.Show($"Класс: {Selected}");
    }
}

/// <summary>
/// ЭТАП 0. Список оружия. Вторая половина цикла: если оружие доступно
/// ровно одному классу, список сам выбирает этот класс — удобная функция,
/// из-за которой появляется ClassList → WeaponList → ClassList.
/// </summary>
public sealed class WeaponList : Widget
{
    private ClassList _classes = null!;
    private PreviewPane _preview = null!;
    private HintLabel _hint = null!;

    /// <summary>
    /// ЗАГЛУШКА от повторного входа. Цепочка вызовов сюда возвращается:
    /// FilterBy → Changed → OnChanged → ClassList.Select → OnChanged → FilterBy.
    /// Этап 0 просит объяснить, почему это всё-таки не бесконечный цикл.
    /// Этап 1 требует разрешить цикл структурно, а не флагом,
    /// либо обосновать, почему здесь флаг оправдан.
    /// </summary>
    private bool _updating;

    public WeaponList() : base("оружие") { }

    public Weapon? Selected { get; private set; }

    public IReadOnlyList<Weapon> Available { get; private set; } = Array.Empty<Weapon>();

    public void Wire(ClassList classes, PreviewPane preview, HintLabel hint)
    {
        _classes = classes;
        _preview = preview;
        _hint = hint;
    }

    public void FilterBy(CharClass? cls)
    {
        CountRefresh();
        Available = cls is null ? Array.Empty<Weapon>() : Rules.WeaponsFor(cls.Value);

        if (Selected is null || Available.Contains(Selected.Value))
            return;

        // «Удобный дефолт»: выбранное оружие больше не подходит — подставим
        // первое из общего перечисления, чтобы поле не осталось пустым.
        // Именно здесь начинается неприятность: подставленное оружие может
        // принадлежать совсем другому классу, и список сообщит об изменении.
        Selected = Enum.GetValues<Weapon>()[0];
        Changed();
    }

    public void Select(Weapon weapon)
    {
        Selected = weapon;
        Changed();
    }

    protected override void OnChanged()
    {
        if (_updating) return;

        var owners = Selected is null
            ? Array.Empty<CharClass>()
            : Rules.ClassesOwning(Selected.Value).ToArray();

        if (owners.Length == 1 && _classes.Selected != owners[0])
        {
            _updating = true;
            try
            {
                _classes.Select(owners[0]);
            }
            finally
            {
                _updating = false;
            }
        }

        _preview.Refresh();
        _hint.Show($"Оружие: {Selected}");
    }
}

/// <summary>ЭТАП 0. Школы магии: зависят от класса, влияют на предпросмотр.</summary>
public sealed class MagicList : Widget
{
    private PreviewPane _preview = null!;

    public MagicList() : base("магия") { }

    public MagicSchool Selected { get; private set; } = MagicSchool.None;

    public IReadOnlyList<MagicSchool> Available { get; private set; } = new[] { MagicSchool.None };

    public void Wire(PreviewPane preview) => _preview = preview;

    public void FilterBy(CharClass? cls)
    {
        CountRefresh();
        Available = cls is null ? new[] { MagicSchool.None } : Rules.MagicFor(cls.Value);
        IsEnabled = Available.Count > 1;

        if (!Available.Contains(Selected))
            Selected = Available[0];
    }

    public void Select(MagicSchool school)
    {
        if (!Available.Contains(school)) return;
        Selected = school;
        Changed();
    }

    protected override void OnChanged() => _preview.Refresh();
}
