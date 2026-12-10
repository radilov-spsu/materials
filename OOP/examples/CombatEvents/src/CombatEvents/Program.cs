using CombatEvents;
using CombatEvents.Subsystems;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: противник знает шесть подсистем ===\n");

var sound = new SoundSystem();
var log = new CombatLog();
var bar = new HealthBar();
var achievements = new AchievementTracker(sound, log);
var allies = new AllyAi();
var analytics = new Analytics();

var enemy = new Enemy("Гоблин", bar, log, achievements, sound, allies, analytics);

Console.WriteLine("Бьём до смерти:\n");
enemy.TakeDamage(30);
enemy.TakeDamage(30);
enemy.TakeDamage(50);

Console.WriteLine("Журнал боя:");
foreach (var line in log.Lines) Console.WriteLine($"  {line}");

Console.WriteLine($"\nЗвуки:       {string.Join(", ", sound.Played)}");
Console.WriteLine($"Полоса:      обновлений {bar.UpdateCount}");
Console.WriteLine($"Достижения:  {string.Join(", ", achievements.Unlocked)}");
Console.WriteLine($"Союзники:    перенацеливаний {allies.RetargetCount}");
Console.WriteLine($"Аналитика:   {string.Join(", ", analytics.Events)}");

Console.WriteLine("\n--- каскад ---");
Console.WriteLine("Посчитайте по выводу выше: сколько вызовов подсистем произошло");
Console.WriteLine("на ОДИН последний TakeDamage? Учтите, что AchievementTracker");
Console.WriteLine("при разблокировке сам дёргает звук и журнал.\n");

Console.WriteLine("--- пустое событие ---");
var bar2 = new HealthBar();
var log2 = new CombatLog();
var sound2 = new SoundSystem();
var enemy2 = new Enemy("Крыса", bar2, log2,
    new AchievementTracker(sound2, log2), sound2, new AllyAi());

enemy2.TakeDamage(0);
Console.WriteLine($"TakeDamage(0): обновлений полосы {bar2.UpdateCount}, " +
                  $"строк в журнале {log2.Lines.Count}, звуков {sound2.Played.Count}");
Console.WriteLine("Ничего не изменилось, а подсистемы отработали все.\n");

Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Сколько подсистем вызывает Enemy и сколько полей на них держит?");
Console.WriteLine("  2. Какая подсистема нужна только в отладке и как это сейчас решено?");
Console.WriteLine("  3. Добавьте седьмую подсистему — сколько файлов тронете?");
Console.WriteLine("  4. Напишите тест на TakeDamage, не создавая шесть подсистем.");
Console.WriteLine("  5. Найдите в TakeDamage пару вызовов, у которых ВАЖЕН порядок.");
