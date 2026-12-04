using QuestConditions;
using QuestConditions.Model;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: условия, зашитые в switch ===\n");

var novice = new Player { Level = 2, Time = "день" };

var thief = new Player { Level = 7, Time = "ночь" };
thief.Inventory.Add("отмычка");
thief.Reputation["воры"] = 45;

var veteran = new Player { Level = 16, Time = "вечер" };
veteran.Inventory.Add("печать воды");
veteran.Inventory.Add("печать огня");
veteran.VisitedPlaces.Add("нижний чертог");
veteran.VisitedPlaces.Add("крипта");
veteran.VisitedPlaces.Add("затопленный берег");
veteran.Reputation["жрецы"] = 60;

var players = new (string Name, Player P)[]
{
    ("новичок", novice),
    ("вор", thief),
    ("ветеран", veteran)
};

foreach (var (name, player) in players)
{
    Console.WriteLine($"{name}: {player}");
    var available = Enum.GetValues<QuestId>()
        .Where(id => HardcodedQuestRules.IsAvailable(id, player))
        .ToList();

    Console.WriteLine(available.Count == 0
        ? "  доступных квестов нет"
        : "  доступны: " + string.Join(", ", available));
    Console.WriteLine();
}

Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Сколько квестов в HardcodedQuestRules и сколько в нём уникальных");
Console.WriteLine("     ВИДОВ проверок? Второе число — это будущее число классов-проверок.");
Console.WriteLine("  2. Дизайнер просит добавить квест. Опишите по шагам, что делает команда.");
Console.WriteLine("  3. Выпишите грамматику условий в BNF — она определит классы этапа 1.");
Console.WriteLine();
Console.WriteLine("Как условия должны выглядеть к концу работы — см. conditions.txt");
Console.WriteLine("в каталоге проекта: там же примеры на приоритет и плохие строки.");
