using CombatEvents;
using CombatEvents.Subsystems;
using Xunit;

namespace CombatEvents.Tests;

/// <summary>
/// Примеры. Остальные тесты пишете вы — список в задании (минимум пятнадцать).
/// </summary>
public class ObserverTests
{
    private static Enemy Build(out HealthBar bar, out CombatLog log,
                               out SoundSystem sound, out AllyAi allies)
    {
        bar = new HealthBar();
        log = new CombatLog();
        sound = new SoundSystem();
        allies = new AllyAi();
        return new Enemy("пробный", bar, log,
            new AchievementTracker(sound, log), sound, allies);
    }

    [Fact]
    public void Смерть_противника_доходит_до_всех_подсистем()
    {
        var enemy = Build(out var bar, out var log, out var sound, out var allies);

        enemy.TakeDamage(100);

        Assert.Contains(sound.Played, s => s == "death");
        Assert.Equal(1, allies.RetargetCount);
        Assert.Contains(log.Lines, l => l.Contains("повержен"));
        Assert.True(bar.UpdateCount >= 2);
    }

    [Fact]
    public void Нулевой_урон_всё_равно_дёргает_все_подсистемы()
    {
        // ЭТАП 4, пункт 3. Тест фиксирует лишнюю работу: ничего не изменилось,
        // а подсистемы отработали. После оптимизации он должен начать падать.
        var enemy = Build(out var bar, out var log, out var sound, out _);

        enemy.TakeDamage(0);

        Assert.Equal(1, bar.UpdateCount);
        Assert.Single(log.Lines);
        Assert.Single(sound.Played);
    }

    // ЭТАП 1. Изолированный тест с одним наблюдателем-шпионом.
    [Fact(Skip = "Этап 1: снимите Skip, когда появится IObserver")]
    public void Противник_уведомляет_подписчика_и_не_знает_его_типа()
    {
        Assert.Fail("Реализуйте подписку и шпиона.");
    }

    // ЭТАП 2. Утечка подписки. Этот тест обязан СНАЧАЛА падать —
    // падение коммитится отдельно, потом исправление.
    [Fact(Skip = "Этап 2: снимите Skip, закоммитьте падение, потом исправьте")]
    public void Отписанный_наблюдатель_может_быть_собран_сборщиком_мусора()
    {
        Assert.Fail("Проверьте через WeakReference, что наблюдатель не удерживается.");
    }

    // ЭТАП 2, пункт 5. Ловушка C#.
    [Fact(Skip = "Этап 2: снимите Skip, когда будете разбирать event и лямбды")]
    public void Отписка_новой_лямбдой_не_работает()
    {
        Assert.Fail("Покажите, что -= с новой лямбдой не снимает подписку.");
    }
}
