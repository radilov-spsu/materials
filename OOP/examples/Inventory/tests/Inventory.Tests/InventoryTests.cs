using Inventory;
using Inventory.Domain;
using Xunit;

namespace Inventory.Tests;

public class InventoryTests
{
    private static Bag SampleBag()
    {
        var pouch = new Bag { Name = "Подсумок", OwnWeight = 0.3 };
        pouch.Put(new Item { Name = "Зелье", Weight = 0.5, Value = 50 });

        var backpack = new Bag { Name = "Рюкзак", OwnWeight = 1.5 };
        backpack.Put(new Item { Name = "Меч", Weight = 3.2, Value = 40 });
        backpack.Put(pouch);

        return backpack;
    }

    [Fact]
    public void Вес_считается_по_всем_уровням()
    {
        var weight = InventoryCalculator.TotalWeight([SampleBag()]);

        Assert.Equal(1.5 + 3.2 + 0.3 + 0.5, weight, precision: 3);
    }

    [Fact]
    public void Поиск_находит_предмет_на_глубине()
    {
        var found = InventoryCalculator.FindByName([SampleBag()], "Зелье");

        Assert.NotNull(found);
    }

    // TODO этап 1: те же проверки, но через общий интерфейс (без InventoryCalculator)
    // TODO этап 2: вызов Add на листе — что происходит в прозрачном варианте
    // TODO этап 2: клиенту безопасного варианта пришлось вернуть проверку типа
    // TODO этап 3: foreach обходит все узлы дерева
    // TODO этап 3: ПАДАЮЩИЙ тест — сумка внутри самой себя
    // TODO этап 3: после исправления Add отвергает попытку создать цикл
}
