using CharacterScreen;
using CharacterScreen.Model;
using CharacterScreen.Widgets;
using Xunit;

namespace CharacterScreen.Tests;

/// <summary>
/// Примеры. Остальные тесты пишете вы — список в задании (минимум двенадцать).
/// </summary>
public class MediatorTests
{
    [Fact]
    public void Орк_не_может_быть_книжником()
    {
        var screen = new Screen();

        screen.Races.Select(Race.Orc);

        Assert.DoesNotContain(CharClass.Scholar, screen.Classes.Available);
    }

    [Fact]
    public void Кнопка_создать_недоступна_пока_очки_не_истрачены()
    {
        var screen = new Screen();
        screen.Races.Select(Race.Human);
        screen.Classes.Select(CharClass.Warrior);

        screen.Stats.Distribute(1, 1, 1);
        Assert.False(screen.Create.IsEnabled);

        screen.Stats.Distribute(4, 3, 3);
        Assert.True(screen.Create.IsEnabled);
    }

    [Fact]
    public void Элемент_нельзя_создать_в_одиночку()
    {
        // ЭТАП 0, пункт 5. Этот тест показывает проблему, а не проверяет поведение:
        // RaceList без остальных элементов падает на первом же изменении.
        // На этапе 1 удалите его и напишите настоящий изолированный тест
        // с поддельным посредником.
        var races = new RaceList();

        Assert.Throws<NullReferenceException>(() => races.Select(Race.Orc));
    }

    [Fact]
    public void Цикл_подменяет_выбор_пользователя()
    {
        // ЭТАП 0, пункт 3. Тест фиксирует БАГ, а не желаемое поведение:
        // пользователь выбирает жреца, а получает воина, потому что список
        // оружия подставил «удобный дефолт» и сам переключил класс.
        // На этапе 1 этот тест должен начать падать — и тогда вы его инвертируете.
        var screen = new Screen();
        screen.Races.Select(Race.Human);
        screen.Classes.Select(CharClass.Scholar);
        screen.Weapons.Select(Weapon.Dagger);

        screen.Classes.Select(CharClass.Priest);

        Assert.Equal(CharClass.Warrior, screen.Classes.Selected);   // а хотели Priest
        Assert.Equal(Weapon.Sword, screen.Weapons.Selected);
    }

    // ЭТАП 1. Изолированный тест с поддельным посредником.
    // Снимите Skip, когда появится ICharacterScreenMediator.
    [Fact(Skip = "Этап 1: снимите Skip, когда элемент будет знать только посредника")]
    public void Элемент_только_сообщает_посреднику_о_себе()
    {
        Assert.Fail("Напишите шпиона-посредника и проверьте, что элемент вызвал его один раз.");
    }
}
