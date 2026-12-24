using WorldInventory;
using WorldInventory.Model;
using WorldInventory.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: три хранилища, три способа обойти ===\n");

var belt = new Belt(6);
belt.Put(0, new Item("зелье", 0.3));
belt.Put(2, new Item("факел", 0.8));      // ячейка 1 пустая — дыра
belt.Put(5, new Item("топор", 3.2));

var log = new QuestLog();
log.Append("крипта", new Item("ключ от склепа", 0.1));
log.Append("соляная дорога", new Item("грамота", 0.05));
log.Append("дуплистое дерево", new Item("самоцвет", 0.2));

var herbs = new Bag("сумка травника").Add(new Item("корень", 0.4)).Add(new Item("гриб", 0.1));
var purse = new Bag("кошель").Add(new Item("монета", 0.01)).Add(new Item("самоцвет", 0.2));
var backpack = new Bag("рюкзак").Add(herbs).Add(purse).Add(new Item("меч", 2.5));

Console.WriteLine("Пояс:");
foreach (var line in InventoryScreen.Describe(belt)) Console.WriteLine($"  {line}");
Console.WriteLine($"  вес: {InventoryScreen.TotalWeight(belt):0.##} кг\n");

Console.WriteLine("Журнал заданий:");
foreach (var line in InventoryScreen.Describe(log)) Console.WriteLine($"  {line}");
Console.WriteLine($"  вес: {InventoryScreen.TotalWeight(log):0.##} кг\n");

Console.WriteLine("Сумки:");
foreach (var line in InventoryScreen.Describe(backpack)) Console.WriteLine($"  {line}");
Console.WriteLine($"  вес: {InventoryScreen.TotalWeight(backpack):0.##} кг\n");

Console.WriteLine("Первый предмет тяжелее килограмма где угодно:");
Console.WriteLine($"  {InventoryScreen.FindHeavierAnywhere(belt, log, backpack, 1.0)}\n");

Console.WriteLine("--- а теперь то, чего клиент сделать не может ---\n");
Console.WriteLine("Найти два предмета с одинаковым названием в одном хранилище:");
Console.WriteLine("нужно обойти сумки ДВАЖДЫ ОДНОВРЕМЕННО, вложенными циклами.");
Console.WriteLine("Сейчас для этого пришлось бы собрать всё в список — попробуйте");
Console.WriteLine("написать это без промежуточного списка и посмотрите, что мешает.\n");

Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Сколько в InventoryScreen мест, знающих устройство хранилища?");
Console.WriteLine("  2. Что именно клиент знает про пояс? про журнал? про сумки?");
Console.WriteLine("  3. Три метода TotalWeight: сколько в них совпадает по смыслу?");
Console.WriteLine("  4. Добавьте кольцевой буфер последних подобранных вещей —");
Console.WriteLine("     сколько методов придётся дописать?");
Console.WriteLine("  5. У FindHeavierAnywhere три параметра. Что будет при пяти хранилищах?");
