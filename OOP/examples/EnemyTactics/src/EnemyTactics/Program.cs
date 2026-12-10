using EnemyTactics;
using EnemyTactics.Model;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: один switch на всё ===\n");

var field = new Battlefield(new[] { new Point(3, 7), new Point(-4, 2) });
var target = new Point(10, 0);

Console.WriteLine("Таблица «поведение × оружие». Смотрите, что происходит в каждой клетке:\n");
Console.WriteLine($"{"поведение",-14}{"оружие",-8}решение");
Console.WriteLine(new string('-', 70));

foreach (var behaviour in Enum.GetValues<Behaviour>())
foreach (var weapon in Enum.GetValues<WeaponKind>())
{
    var enemy = new Enemy("пробный", behaviour, weapon, new Point(0, 0), health: 40);
    var decision = EnemyAi.DecideMove(enemy, target, field);
    Console.WriteLine($"{behaviour,-14}{weapon,-8}{decision.Reason}");
}

Console.WriteLine();
Console.WriteLine("Подмена поведения на ходу — сейчас это запись в поле,");
Console.WriteLine("и весь switch выполняется заново на каждом ходу:\n");

var brute = new Enemy("Громила", Behaviour.CloseIn, WeaponKind.Sword, new Point(0, 0), health: 80);
Console.WriteLine($"  {brute}: {EnemyAi.DecideMove(brute, target, field).Reason}");
brute.Health = 20;
brute.Behaviour = Behaviour.Retreat;
Console.WriteLine($"  {brute}: {EnemyAi.DecideMove(brute, target, field).Reason}");

Console.WriteLine();
Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Сколько веток в DecideMove? Какова цикломатическая сложность?");
Console.WriteLine("  2. Сколько клеток в таблице выше и сколько из них работают осмысленно?");
Console.WriteLine("  3. Найдите две ветки, совпадающие дословно.");
Console.WriteLine("  4. Поведение «трус» (бежит при здоровье меньше трети):");
Console.WriteLine("     сколько мест придётся тронуть?");
Console.WriteLine("  5. Напишите тест на обход с фланга, не создавая поле боя целиком.");
