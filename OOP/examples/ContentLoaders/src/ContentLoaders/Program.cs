using ContentLoaders;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: три загрузчика, написанные по отдельности ===\n");

var levelRaw = ContentFormat.Pack(3, "трава;камень;вода");
var saveRaw = ContentFormat.Pack(2, "герой;инвентарь;квесты");
var modRaw = ContentFormat.Pack(5, "оружие;броня");

var level = new LevelLoader();
var save = new SaveLoader();
var mod = new ModPackLoader();

Console.WriteLine("Нормальная загрузка. Сравните последовательности стадий:\n");

Console.WriteLine($"  уровень:    {level.Load(levelRaw).Message}");
Console.WriteLine($"              {level.Log}\n");

Console.WriteLine($"  сохранение: {save.Load(saveRaw).Message}");
Console.WriteLine($"              {save.Log}\n");

Console.WriteLine($"  мод-пакет:  {mod.Load(modRaw).Message}");
Console.WriteLine($"              {mod.Log}\n");

Console.WriteLine("Теперь — файл с неподдерживаемой версией.");
Console.WriteLine("Уровень и мод-пакет отказываются сразу, сохранение — нет:\n");

var futureLevel = new LevelLoader();
var futureSave = new SaveLoader();

Console.WriteLine($"  уровень v99:    {futureLevel.Load(ContentFormat.Pack(99, "a;b")).Message}");
Console.WriteLine($"                  {futureLevel.Log}\n");
Console.WriteLine($"  сохранение v99: {futureSave.Load(ContentFormat.Pack(99, "a;b")).Message}");
Console.WriteLine($"                  {futureSave.Log}\n");

Console.WriteLine("И состояние источника после загрузки:\n");
Console.WriteLine($"  мод-пакет: источник закрыт? {mod.LastSource!.IsClosed}");

Console.WriteLine();
Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Выпишите три метода Load в три колонки. Сколько строк совпадает");
Console.WriteLine("     дословно, сколько с точностью до имени, сколько различается?");
Console.WriteLine("  2. В каком загрузчике порядок шагов разъехался и чем это плохо?");
Console.WriteLine("  3. Какой шаг забыли в третьем загрузчике?");
Console.WriteLine("  4. Нужно замерять время каждой стадии. Сколько мест тронете?");
Console.WriteLine("  5. Сколько шагов из восьми реально различается между загрузчиками?");
