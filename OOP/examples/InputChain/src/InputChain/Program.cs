using InputChain.Damage;
using InputChain.Input;
using InputChain.Ui;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0, часть 1: лестница if для Escape ===\n");

var dialog = new ModalDialog();
var inventory = new InventoryWindow();
var pause = new PauseMenu();
var combat = new CombatState();
var input = new InputHandler(dialog, inventory, pause, combat);

Console.WriteLine("Открыт инвентарь, поверх него диалог продажи. Два раза Escape:");
inventory.Open();
dialog.Open();
input.OnEscape();
input.OnEscape();

Console.WriteLine("\nНичего не открыто, бой не идёт. Escape:");
input.OnEscape();

Console.WriteLine("\nЕщё раз Escape (меню паузы уже открыто):");
input.OnEscape();

Console.WriteLine("\nБой, прицеливание. Escape, потом ещё Escape:");
pause.Close();
combat.InCombat = true;
combat.IsAiming = true;
input.OnEscape();
input.OnEscape();

Console.WriteLine("\nТо же самое кнопкой Back на геймпаде — сравните код двух методов:");
combat.IsAiming = true;
input.OnGamepadBack();

Console.WriteLine("\n\n=== ЭТАП 0, часть 2: конвейер урона одним методом ===\n");

var pipeline = new DamagePipeline();

var orc = new Target { Shield = 20, Armor = 10, Health = 100 };
orc.Resistance[DamageType.Fire] = 0.5;

Console.WriteLine($"Цель до удара: {orc}");

var hit = new DamageRequest(60, DamageType.Fire, isCritical: true);
pipeline.Apply(hit, orc);

foreach (var line in hit.Trace)
    Console.WriteLine($"  {line}");

Console.WriteLine($"Цель после удара: {orc}");

Console.WriteLine("\nВопросы этапа 0:");
Console.WriteLine("  1. Сколько условий в OnEscape и сколько из них повторяется в OnGamepadBack?");
Console.WriteLine("  2. Что нужно поменять, чтобы в бою Escape закрывал ещё и мини-карту?");
Console.WriteLine("  3. Порядок шагов в DamagePipeline зашит в метод. Посчитайте вручную,");
Console.WriteLine("     каким стал бы итоговый урон, если сопротивление применять ПОСЛЕ щита.");
