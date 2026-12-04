using System.Diagnostics;
using GameProxies.Assets;
using GameProxies.DevConsole;
using GameProxies.Services;

System.Console.OutputEncoding = System.Text.Encoding.UTF8;

// ── Проблема 1: грузим всё при старте ───────────────────────────────────
var watch = Stopwatch.StartNew();
var library = new AssetLibrary();
watch.Stop();

System.Console.WriteLine($"Запуск: {watch.ElapsedMilliseconds} мс");
System.Console.WriteLine($"Загружено ресурсов: {Texture.LoadCount} из {AssetLibrary.Catalog.Length}");
System.Console.WriteLine($"В памяти: {library.BytesInMemory / 1024 / 1024.0:F1} МБ");
System.Console.WriteLine();

// Сценарий короткой сессии: игрок дошёл до первой комнаты и вышел
System.Console.WriteLine("Сценарий сессии:");
library.Get("hero").Draw(0, 0);
library.Get("crypt-wall").Draw(0, 0);
library.Get("skeleton").Draw(5, 3);
System.Console.WriteLine($"=> использовано 3 ресурса из {AssetLibrary.Catalog.Length}");
System.Console.WriteLine();

// ── Проблема 2: консоль разработчика доступна всем ──────────────────────
System.Console.WriteLine("Консоль разработчика без проверки прав:");
ICheatCommands cheats = new CheatCommands();
cheats.GiveItem("Легендарный меч", 1);
cheats.WipeSaves();
System.Console.WriteLine();

// ── Проблема 3: игровой код знает про сеть ──────────────────────────────
System.Console.WriteLine("Сервис рекордов — игровой код сам разбирается с каналом:");
var channel = new Channel(latencyMs: 50, failEvery: 2);
var server = new ScoreServer();

for (var attempt = 1; attempt <= 3; attempt++)
{
    try
    {
        var best = channel.Send(() => server.GetBestScore("Аня"));
        System.Console.WriteLine($"  попытка {attempt}: рекорд {best}");
        break;
    }
    catch (IOException ex)                      // сетевое исключение прямо в игровом коде
    {
        System.Console.WriteLine($"  попытка {attempt}: {ex.Message}");
    }
}

// TODO этап 1: виртуальный заместитель — замерить запуск и память снова
// TODO этап 2: защищающий заместитель — роли и отказы
// TODO этап 3: удалённый заместитель — доменные исключения вместо IOException
// TODO этап 4: «умная» ссылка — подсчёт ссылок и выгрузка по нулю
// TODO этап 5: сравнить с декоратором из лабораторной 8
