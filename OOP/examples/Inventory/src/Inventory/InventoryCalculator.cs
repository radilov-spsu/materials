using Inventory.Domain;

namespace Inventory;

/// <summary>
/// ЭТАП 0. Вся работа с деревом — здесь, у клиента, с проверками типа и ручной рекурсией.
///
/// Задание этапа 0 — НЕ переписывать сразу, а сначала разобрать:
///   1) выписать ВСЕ методы, где встречается is Item или is Bag;
///   2) прикинуть, что придётся добавить при третьем виде содержимого
///      (например, колчан, куда влезают только стрелы);
///   3) назвать запах кода из лекции 2 и нарушенный принцип SOLID.
/// </summary>
public static class InventoryCalculator
{
    public static double TotalWeight(IEnumerable<object> contents)
    {
        double total = 0;

        foreach (var entry in contents)
        {
            if (entry is Item item)                           // проверка типа
            {
                total += item.Weight;
            }
            else if (entry is Bag bag)                        // проверка типа
            {
                total += bag.OwnWeight;
                total += TotalWeight(bag.Contents);           // рекурсия руками
            }
        }

        return total;
    }

    public static int TotalValue(IEnumerable<object> contents)
    {
        var total = 0;

        foreach (var entry in contents)
        {
            if (entry is Item item) total += item.Value;      // снова проверка типа
            else if (entry is Bag bag) total += TotalValue(bag.Contents);
        }

        return total;
    }

    public static object? FindByName(IEnumerable<object> contents, string name)
    {
        foreach (var entry in contents)
        {
            if (entry is Item item)                           // и снова
            {
                if (item.Name == name) return item;
            }
            else if (entry is Bag bag)
            {
                if (bag.Name == name) return bag;
                var found = FindByName(bag.Contents, name);
                if (found is not null) return found;
            }
        }

        return null;
    }

    public static void Print(IEnumerable<object> contents, int depth = 0)
    {
        var pad = new string(' ', depth * 2);

        foreach (var entry in contents)
        {
            if (entry is Item item)                           // четвёртый раз
            {
                Console.WriteLine($"{pad}- {item}");
            }
            else if (entry is Bag bag)
            {
                Console.WriteLine($"{pad}+ {bag}");
                Print(bag.Contents, depth + 1);
            }
        }
    }
}
