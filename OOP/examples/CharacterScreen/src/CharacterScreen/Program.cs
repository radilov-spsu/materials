using CharacterScreen;
using CharacterScreen.Model;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: девять элементов, связанных напрямую ===\n");

var screen = new Screen();

void Dump(string what)
{
    Console.WriteLine($"-- {what}");
    Console.WriteLine($"   предпросмотр: {screen.Preview.Text}");
    Console.WriteLine($"   классы: {string.Join(", ", screen.Classes.Available)}");
    Console.WriteLine($"   оружие: {(screen.Weapons.Available.Count == 0 ? "—" : string.Join(", ", screen.Weapons.Available))}");
    Console.WriteLine($"   «Создать» доступна: {screen.Create.IsEnabled}");
    Console.WriteLine($"   подсказка: {screen.Hint.Last}");
    Console.WriteLine();
}

Dump("стартовое состояние");

screen.Races.Select(Race.Elf);
Dump("выбрали эльфа");

screen.Classes.Select(CharClass.Scholar);
Dump("выбрали книжника");

screen.Stats.Distribute(2, 3, 5);
Dump("распределили все десять очков");

Console.WriteLine("Теперь включаем хардкор: книжник запрещён, и выбор обязан сброситься.");
screen.Hardcore.Toggle(true);
Dump("хардкор включён");

Console.WriteLine("А теперь — циклическая зависимость в действии.");
Console.WriteLine("Список оружия умеет сам выбирать класс, если оружие доступно");
Console.WriteLine("ровно одному классу. Выбираем кинжал и смотрим, что будет:");
screen.Hardcore.Toggle(false);
screen.Races.Select(Race.Human);
screen.Classes.Select(CharClass.Scholar);
screen.Weapons.Select(Weapon.Dagger);
Dump("книжник с кинжалом");

Console.WriteLine("Теперь пользователь меняет класс на жреца. Кинжал жрецу не подходит,");
Console.WriteLine("список оружия подставляет «удобный дефолт» — и смотрите, чем кончится:");
screen.Classes.Select(CharClass.Priest);
Dump("пользователь выбрал жреца");

Console.WriteLine($"Пользователь выбрал Priest, а в предпросмотре — {screen.Classes.Selected}.");
Console.WriteLine("Это не опечатка в выводе, а следствие цикла.\n");

Console.WriteLine("Сколько раз перестраивался каждый элемент за эту сессию:");
foreach (var w in screen.AllWidgets())
    Console.WriteLine($"   {w.Title,-16} {w.RefreshCount}");

Console.WriteLine();
Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Откройте Screen.Wire и посчитайте стрелки: сколько связей фактически?");
Console.WriteLine("     Сравните с n(n−1)/2 для девяти элементов.");
Console.WriteLine("  2. Найдите циклическую зависимость и флаг-заглушку, которая её гасит.");
Console.WriteLine("  3. Напишите тест на RaceList, не создавая остальные восемь элементов.");
Console.WriteLine("     Запишите, чем именно это кончилось.");
Console.WriteLine("  4. Посмотрите на счётчики выше: нет ли элементов, которые перестраивались");
Console.WriteLine("     явно лишний раз? Это следствие цикла.");
