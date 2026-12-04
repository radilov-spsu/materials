using LevelEditor.Model;
using LevelEditor.Ui;
using Xunit;

namespace LevelEditor.Tests;

/// <summary>
/// Два примера. Остальные тесты пишете вы — список в задании.
/// Обратите внимание на приём «сравнение снимков»: он понадобится всюду.
/// </summary>
public class CommandTests
{
    [Fact]
    public void Снимок_ловит_разницу_состояний()
    {
        var level = new Level();
        var before = level.Snapshot();

        level.PlaceEnemy(EnemyKind.Grunt, new Point(1, 1));

        Assert.NotEqual(before, level.Snapshot());
    }

    [Fact]
    public void Снимок_не_зависит_от_идентификаторов_врагов()
    {
        // Два уровня собраны одинаковыми действиями, но Guid у врагов разные.
        // Для воспроизведения журнала (этап 4) они обязаны считаться равными.
        var a = new Level();
        a.PlaceEnemy(EnemyKind.Shaman, new Point(7, 7));

        var b = new Level();
        b.PlaceEnemy(EnemyKind.Shaman, new Point(7, 7));

        Assert.Equal(a.Snapshot(), b.Snapshot());
    }

    // ЭТАП 2. Главная ловушка истории. Снимите Skip, когда дойдёте до этапа 2:
    // тест обязан сначала падать, и этот падающий прогон идёт отдельным коммитом.
    [Fact(Skip = "Этап 2: снимите Skip, закоммитьте падение, потом исправьте")]
    public void Новая_команда_после_отмены_очищает_стек_повтора()
    {
        Assert.Fail("Реализуйте History и очистку стека повтора.");
    }
}
