using GameLaunch.Clients;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var session = new MainMenu().Start("crypt", "quicksave", networked: false);
Console.WriteLine($"=> {session}");
Console.WriteLine();

var restarted = new QuickRestart().Restart("crypt", "quicksave");
Console.WriteLine($"=> {restarted}");
Console.WriteLine();

var dev = new DevConsole().LoadLevelOnly("sandbox");
Console.WriteLine($"=> {dev}");
Console.WriteLine();

Console.WriteLine("Задание этапа 0: сравните порядок шагов в трёх сценариях выше.");
Console.WriteLine("Один из них делает не то же самое, что остальные. Найдите, что именно.");

// TODO этап 1: фасад GameLauncher — порядок и откат в одном месте
// TODO этап 2: DevConsole по-прежнему работает напрямую с подсистемами
// TODO этап 3: правило версии сохранения — в подсистеме, не в фасаде; два фасада
