using Inventory;
using Inventory.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var pouch = new Bag { Name = "Поясной подсумок", OwnWeight = 0.3 };
pouch.Put(new Item { Name = "Зелье лечения", Weight = 0.5, Value = 50 });
pouch.Put(new Item { Name = "Отмычка", Weight = 0.1, Value = 15 });

var purse = new Bag { Name = "Кошель", OwnWeight = 0.1 };
purse.Put(new Item { Name = "Горсть монет", Weight = 0.4, Value = 120 });
pouch.Put(purse);                                  // третий уровень вложенности

var backpack = new Bag { Name = "Рюкзак", OwnWeight = 1.5 };
backpack.Put(new Item { Name = "Ржавый меч", Weight = 3.2, Value = 40 });
backpack.Put(new Item { Name = "Верёвка", Weight = 1.0, Value = 10 });
backpack.Put(pouch);

var inventory = new List<object> { backpack, new Item { Name = "Факел", Weight = 0.6, Value = 5 } };

InventoryCalculator.Print(inventory);
Console.WriteLine();
Console.WriteLine($"Общий вес: {InventoryCalculator.TotalWeight(inventory):F1} кг");
Console.WriteLine($"Общая стоимость: {InventoryCalculator.TotalValue(inventory)} зол.");
Console.WriteLine($"Поиск «Кошель»: {InventoryCalculator.FindByName(inventory, "Кошель")}");

// TODO этап 1: общий интерфейс, рекурсия внутри узла, у клиента нет проверок типа
// TODO этап 2: два варианта — прозрачный и безопасный
// TODO этап 3: поиск, foreach по дереву, ссылка на родителя, защита от циклов
