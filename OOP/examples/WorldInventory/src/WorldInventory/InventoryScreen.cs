using WorldInventory.Model;
using WorldInventory.Storage;

namespace WorldInventory;

/// <summary>
/// ЭТАП 0. Клиентский код, который обходит три хранилища тремя разными способами
/// и для этого знает, как каждое устроено.
///
/// Задание этапа 0:
///   - найти все места, где клиент знает внутреннее устройство хранилища;
///   - для каждого хранилища выписать, ЧТО именно клиент о нём знает;
///   - посчитать, сколько по смыслу совпадает в трёх методах подсчёта веса;
///   - прикинуть цену добавления четвёртого хранилища.
/// </summary>
public static class InventoryScreen
{
    // --- подсчёт веса: три метода, по одному на хранилище ---

    public static double TotalWeight(Belt belt)
    {
        var sum = 0.0;
        for (var i = 0; i < belt.Size; i++)
        {
            var item = belt[i];
            if (item is null) continue;      // знание: в поясе бывают дыры
            sum += item.Weight;
        }
        return sum;
    }

    public static double TotalWeight(QuestLog log)
    {
        var sum = 0.0;
        for (var node = log.Head; node is not null; node = node.Next)   // знание: связный список
            sum += node.Reward.Weight;
        return sum;
    }

    public static double TotalWeight(Bag bag)
    {
        var sum = 0.0;
        foreach (var child in bag.Children)      // знание: дети бывают двух видов
        {
            if (child is Item item) sum += item.Weight;
            else if (child is Bag inner) sum += TotalWeight(inner);   // знание: рекурсия
        }
        return sum;
    }

    // --- поиск: снова три реализации ---

    public static Item? FindHeavierThan(Belt belt, double kg)
    {
        for (var i = 0; i < belt.Size; i++)
        {
            var item = belt[i];
            if (item is null) continue;
            if (item.Weight > kg) return item;
        }
        return null;
    }

    public static Item? FindHeavierThan(QuestLog log, double kg)
    {
        for (var node = log.Head; node is not null; node = node.Next)
            if (node.Reward.Weight > kg) return node.Reward;
        return null;
    }

    public static Item? FindHeavierThan(Bag bag, double kg)
    {
        foreach (var child in bag.Children)
        {
            if (child is Item item && item.Weight > kg) return item;
            if (child is Bag inner)
            {
                var found = FindHeavierThan(inner, kg);
                if (found is not null) return found;
            }
        }
        return null;
    }

    /// <summary>
    /// «Найти первый предмет тяжелее килограмма В ЛЮБОМ хранилище».
    /// Три параметра и три ветки — ровно потому, что общего способа обойти
    /// хранилище не существует.
    /// </summary>
    public static Item? FindHeavierAnywhere(Belt belt, QuestLog log, Bag bag, double kg) =>
        FindHeavierThan(belt, kg)
        ?? FindHeavierThan(log, kg)
        ?? FindHeavierThan(bag, kg);

    // --- показать всё: и здесь по методу на хранилище ---

    public static List<string> Describe(Belt belt)
    {
        var lines = new List<string>();
        for (var i = 0; i < belt.Size; i++)
        {
            var item = belt[i];
            if (item is null) continue;
            lines.Add(item.ToString());
        }
        return lines;
    }

    public static List<string> Describe(QuestLog log)
    {
        var lines = new List<string>();
        for (var node = log.Head; node is not null; node = node.Next)
            lines.Add(node.Reward.ToString());
        return lines;
    }

    public static List<string> Describe(Bag bag)
    {
        var lines = new List<string>();
        foreach (var child in bag.Children)
        {
            if (child is Item item) lines.Add(item.ToString());
            else if (child is Bag inner) lines.AddRange(Describe(inner));
        }
        return lines;
    }
}
