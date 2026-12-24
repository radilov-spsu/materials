using WorldInventory;
using WorldInventory.Model;
using WorldInventory.Storage;
using Xunit;

namespace WorldInventory.Tests;

/// <summary>
/// Примеры и тесты, фиксирующие проблемы этапа 0.
/// Остальное пишете вы — список в задании (минимум шестнадцать).
/// </summary>
public class IteratorTests
{
    private static Bag SampleTree()
    {
        var herbs = new Bag("сумка травника").Add(new Item("корень", 0.4)).Add(new Item("гриб", 0.1));
        var purse = new Bag("кошель").Add(new Item("монета", 0.01)).Add(new Item("самоцвет", 0.2));
        return new Bag("рюкзак").Add(herbs).Add(purse).Add(new Item("меч", 2.5));
    }

    [Fact]
    public void Вес_считается_по_всем_трём_хранилищам()
    {
        var belt = new Belt(4);
        belt.Put(0, new Item("зелье", 0.5));
        belt.Put(3, new Item("топор", 3.0));

        var log = new QuestLog();
        log.Append("крипта", new Item("ключ", 0.1));

        Assert.Equal(3.5, InventoryScreen.TotalWeight(belt), 6);
        Assert.Equal(0.1, InventoryScreen.TotalWeight(log), 6);
        Assert.Equal(3.21, InventoryScreen.TotalWeight(SampleTree()), 6);
    }

    [Fact]
    public void Подсчёт_веса_написан_трижды()
    {
        // ЭТАП 0, пункт 3. Тест ничего не проверяет в поведении — он фиксирует,
        // что перегрузок TotalWeight ровно три, по одной на хранилище.
        // После этапа 1 должно остаться ОДНО место, считающее вес через итератор,
        // и этот тест нужно будет переписать.
        var overloads = typeof(InventoryScreen)
            .GetMethods()
            .Count(m => m.Name == nameof(InventoryScreen.TotalWeight));

        Assert.Equal(3, overloads);
    }

    [Fact]
    public void Клиент_обязан_знать_про_дыры_в_поясе()
    {
        // Если убрать проверку на null из TotalWeight(Belt), код упадёт.
        // Знание о дырах живёт в клиенте, а не в поясе.
        var belt = new Belt(3);
        belt.Put(1, new Item("факел", 0.8));

        Assert.Null(belt[0]);
        Assert.Equal(0.8, InventoryScreen.TotalWeight(belt), 6);
    }

    // ЭТАП 1. Один клиентский код на все три хранилища.
    [Fact(Skip = "Этап 1: снимите Skip, когда появится IItemIterator")]
    public void Один_подсчёт_веса_работает_со_всеми_хранилищами()
    {
        Assert.Fail("Реализуйте IItemIterator и CreateIterator у каждого хранилища.");
    }

    // ЭТАП 2. Главный тест работы: два обхода одной коллекции одновременно.
    [Fact(Skip = "Этап 2: снимите Skip — тест падает, если состояние обхода лежит в коллекции")]
    public void Два_итератора_по_одной_коллекции_не_мешают_друг_другу()
    {
        Assert.Fail("Два независимых итератора должны иметь независимое состояние.");
    }

    // ЭТАП 4. Изменение коллекции во время обхода. Падение коммитится отдельно.
    [Fact(Skip = "Этап 4: снимите Skip, закоммитьте падение, потом исправьте")]
    public void Изменение_пояса_во_время_обхода_не_проходит_молча()
    {
        Assert.Fail("Реализуйте версионирование или снимок.");
    }
}
