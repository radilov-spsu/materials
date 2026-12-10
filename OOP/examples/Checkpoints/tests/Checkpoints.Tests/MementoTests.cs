using Checkpoints;
using Checkpoints.Model;
using Xunit;

namespace Checkpoints.Tests;

/// <summary>
/// Тесты, фиксирующие проблемы этапа 0. Остальное пишете вы — список в задании.
/// </summary>
public class MementoTests
{
    [Fact]
    public void Снимок_разделяет_список_с_партией()
    {
        // ЭТАП 0. Тест фиксирует БАГ: чекпойнт хранит ту же ссылку на инвентарь,
        // что и партия. После этапа 1 он должен начать падать.
        var party = new Party();
        party.Pick("меч");

        var service = new CheckpointService();
        service.Save(party, "точка");

        party.Pick("щит");

        Assert.Equal(2, service.Checkpoints[0].Inventory.Count);   // снимок «тоже подобрал щит»
    }

    [Fact]
    public void Восстановление_теряет_инвентарь()
    {
        // Прямое следствие предыдущего: Restore чистит список, который сам же
        // и является источником данных. После этапа 1 тест должен падать.
        var party = new Party();
        party.Pick("меч");
        party.Pick("верёвка");

        var service = new CheckpointService();
        service.Save(party, "точка");
        party.Pick("факел");

        service.Restore(party, "точка");

        Assert.Empty(party.Inventory);   // а ожидали два предмета
    }

    [Fact]
    public void Сеттер_обходит_инвариант_здоровья()
    {
        var party = new Party();

        party.Health = -500;

        Assert.Equal(-500, party.Health);
        Assert.False(party.IsAlive);
    }

    // ЭТАП 1. Снимок неизменяем и не разделяет коллекции с хозяином.
    [Fact(Skip = "Этап 1: снимите Skip, когда появится IPartyMemento")]
    public void Снимок_не_меняется_вслед_за_партией()
    {
        Assert.Fail("Реализуйте вложенный приватный хранитель с копией коллекций.");
    }

    // ЭТАП 2. Опекун не видит состояния.
    [Fact(Skip = "Этап 2: снимите Skip, когда опекун будет работать через узкий интерфейс")]
    public void Тип_снимка_не_является_публичным()
    {
        Assert.Fail("Проверьте рефлексией, что тип снимка не публичный.");
    }
}
