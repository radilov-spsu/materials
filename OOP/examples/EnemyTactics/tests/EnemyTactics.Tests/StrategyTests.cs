using EnemyTactics;
using EnemyTactics.Model;
using Xunit;

namespace EnemyTactics.Tests;

/// <summary>
/// Два примера. Остальные тесты пишете вы — список в задании.
/// </summary>
public class StrategyTests
{
    private static readonly Battlefield Field = new(new[] { new Point(3, 7) });

    [Fact]
    public void Мечник_на_сближении_идёт_к_цели()
    {
        var enemy = new Enemy("мечник", Behaviour.CloseIn, WeaponKind.Sword, new Point(0, 0));

        var decision = EnemyAi.DecideMove(enemy, new Point(10, 0), Field);

        Assert.True(decision.Target.X > enemy.Position.X);
    }

    [Fact]
    public void Лучник_и_шаман_на_сближении_ведут_себя_одинаково()
    {
        // ЭТАП 0, пункт 3. Тест фиксирует продублированную ветку.
        // Когда вы вынесете поведение в стратегии, дублирование должно исчезнуть,
        // а этот тест — остаться зелёным.
        var archer = new Enemy("лучник", Behaviour.CloseIn, WeaponKind.Bow, new Point(0, 0));
        var shaman = new Enemy("шаман", Behaviour.CloseIn, WeaponKind.Staff, new Point(0, 0));

        var a = EnemyAi.DecideMove(archer, new Point(30, 0), Field);
        var s = EnemyAi.DecideMove(shaman, new Point(30, 0), Field);

        Assert.Equal(a.Target.X, s.Target.X, 6);
        Assert.Equal(a.Target.Y, s.Target.Y, 6);
    }

    // ЭТАП 1. Подмена стратегии в рантайме.
    // Снимите Skip, когда появится IMoveStrategy.
    [Fact(Skip = "Этап 1: снимите Skip, когда стратегия будет подменяться на лету")]
    public void Стратегия_подменяется_у_готового_противника()
    {
        Assert.Fail("Реализуйте IMoveStrategy и SetMoveStrategy.");
    }

    // ЭТАП 4. Стратегия по умолчанию.
    [Fact(Skip = "Этап 4: снимите Skip, когда появится NullMoveStrategy")]
    public void Противник_без_стратегии_не_падает()
    {
        Assert.Fail("Реализуйте стратегию по умолчанию без проверок на null.");
    }
}
