using EnemyStates;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: шесть флагов и их сочетания ===\n");

Console.WriteLine("Флагов: 6, значит сочетаний 2^6 = 64.");
Console.WriteLine("Сколько из них осмысленны? Это задание этапа 0.\n");

Console.WriteLine("--- бессмыслица №1: мёртвый, но агрессивный и с целью ---\n");

var goblin = new Enemy("Гоблин", new Point(0, 0));
goblin.SpotTarget(new Point(5, 0));
goblin.TakeDamage(100);
Console.WriteLine($"  {goblin}");
Console.WriteLine("  мёртв — и при этом aggro=True, target=True\n");

Console.WriteLine("--- бессмыслица №2: оглушить труп ---\n");

goblin.Stun(3);
Console.WriteLine($"  {goblin}");
Console.WriteLine("  Stun не спрашивает, жив ли противник\n");

Console.WriteLine("--- бессмыслица №3: бежит и патрулирует ---\n");

var orc = new Enemy("Орк", new Point(0, 0));
orc.SpotTarget(new Point(2, 0));
orc.TakeDamage(80);                 // обратился в бегство
orc.StartPatrol();                  // ...и пошёл патрулировать
Console.WriteLine($"  {orc}");
Console.WriteLine("  fleeing сброшен патрулированием, хотя здоровья меньше трети\n");

Console.WriteLine("--- расхождение проверок ---\n");

var shaman = new Enemy("Шаман", new Point(0, 0));
shaman.Stun(5);
shaman.StartPatrol();
Console.WriteLine($"  оглушён, StartPatrol:  patrol={shaman.IsPatrolling}  (проверка есть)");
shaman.SpotTarget(new Point(9, 9));
Console.WriteLine($"  оглушён, SpotTarget:   target={shaman.HasTarget}  (проверки нет)");
Console.WriteLine("  Две почти одинаковые проверки ведут себя по-разному.\n");

Console.WriteLine("--- как это выглядит в работе ---\n");

var wolf = new Enemy("Волк", new Point(0, 0));
wolf.StartPatrol();
for (var i = 0; i < 2; i++) wolf.Tick();
wolf.SpotTarget(new Point(4, 0));
for (var i = 0; i < 3; i++) wolf.Tick();
wolf.Stun(2);
for (var i = 0; i < 3; i++) wolf.Tick();
wolf.TakeDamage(80);
for (var i = 0; i < 2; i++) wolf.Tick();

foreach (var line in wolf.Journal) Console.WriteLine($"  {line}");
Console.WriteLine($"\n  итог: {wolf}");

Console.WriteLine();
Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Выпишите все осмысленные сочетания флагов. Сколько их из 64?");
Console.WriteLine("  2. Сколько в коде проверок вида if (!IsAlive || IsStunned)?");
Console.WriteLine("     Найдите две, которые должны совпадать, но различаются.");
Console.WriteLine("  3. Нарисуйте диаграмму состояний «как есть» и пометьте");
Console.WriteLine("     переходы, которых не должно быть.");
