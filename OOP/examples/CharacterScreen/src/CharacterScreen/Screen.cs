using CharacterScreen.Widgets;

namespace CharacterScreen;

/// <summary>
/// ЭТАП 0. Сборка экрана: восемь элементов и раздача ссылок друг на друга.
/// Обратите внимание на сам метод Wire — это и есть граф связей, выписанный руками.
/// Посчитайте в нём стрелки: это число идёт в отчёт этапа 0.
///
/// ЭТАП 1: здесь должен остаться только посредник, а Wire — исчезнуть.
/// </summary>
public sealed class Screen
{
    public RaceList Races { get; } = new();
    public ClassList Classes { get; } = new();
    public StatPanel Stats { get; } = new();
    public WeaponList Weapons { get; } = new();
    public MagicList Magic { get; } = new();
    public HardcoreToggle Hardcore { get; } = new();
    public CreateButton Create { get; } = new();
    public HintLabel Hint { get; } = new();
    public PreviewPane Preview { get; } = new();

    public Screen()
    {
        Races.Wire(Classes, Stats, Preview, Hint);
        Classes.Wire(Weapons, Magic, Create, Preview, Hint);
        Stats.Wire(Create, Preview, Hint);
        Weapons.Wire(Classes, Preview, Hint);
        Magic.Wire(Preview);
        Hardcore.Wire(Classes, Stats, Preview, Hint);
        Create.Wire(Stats, Classes);
        Preview.Wire(Races, Classes, Stats, Weapons, Magic);

        Classes.FilterBy(Races.Selected);
        Stats.ApplyRaceBonus(Races.Selected);
        Create.Recheck();
        Preview.Refresh();
    }

    public IEnumerable<Widget> AllWidgets()
    {
        yield return Races;
        yield return Classes;
        yield return Stats;
        yield return Weapons;
        yield return Magic;
        yield return Hardcore;
        yield return Create;
        yield return Preview;
        yield return Hint;
    }
}
