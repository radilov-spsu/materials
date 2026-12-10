using EnemyStates;
using Xunit;

namespace EnemyStates.Tests;

/// <summary>
/// Тесты, фиксирующие бессмыслицу этапа 0. После этапа 1 они должны начать
/// падать — состояния делают такие сочетания недостижимыми. Тогда инвертируйте их.
/// Остальное пишете вы — список в задании (минимум восемнадцать тестов).
/// </summary>
public class StateTests
{
    [Fact]
    public void Мёртвый_противник_остаётся_агрессивным()
    {
        var enemy = new Enemy("пробный", new Point(0, 0));
        enemy.SpotTarget(new Point(5, 0));

        enemy.TakeDamage(100);

        Assert.False(enemy.IsAlive);
        Assert.True(enemy.IsAggressive);   // бессмыслица
        Assert.True(enemy.HasTarget);      // и ещё одна
    }

    [Fact]
    public void Труп_можно_оглушить()
    {
        var enemy = new Enemy("пробный", new Point(0, 0));
        enemy.TakeDamage(100);

        enemy.Stun(3);

        Assert.False(enemy.IsAlive);
        Assert.True(enemy.IsStunned);      // бессмыслица
    }

    [Fact]
    public void Две_похожие_проверки_ведут_себя_по_разному()
    {
        var a = new Enemy("a", new Point(0, 0));
        a.Stun(5);
        a.StartPatrol();
        Assert.False(a.IsPatrolling);      // StartPatrol проверяет оглушение

        var b = new Enemy("b", new Point(0, 0));
        b.Stun(5);
        b.SpotTarget(new Point(1, 1));
        Assert.True(b.HasTarget);          // SpotTarget — не проверяет
    }

    // ЭТАП 1. Недопустимое действие — корректное бездействие, а не исключение.
    [Fact(Skip = "Этап 1: снимите Skip, когда появятся классы состояний")]
    public void Оглушить_мёртвого_ничего_не_меняет()
    {
        Assert.Fail("Реализуйте состояния и сделайте недопустимые действия безопасными.");
    }

    // ЭТАП 3.2. Перебор всех сочетаний состояние × событие по таблице переходов.
    [Fact(Skip = "Этап 3: снимите Skip, когда таблица переходов станет данными")]
    public void Переходов_вне_таблицы_не_существует()
    {
        Assert.Fail("Опишите переходы данными и переберите все 7×5 сочетаний через [Theory].");
    }
}
