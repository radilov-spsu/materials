using Checkpoints;
using Checkpoints.Model;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ЭТАП 0: сохранение, которое вскрыло партию ===\n");

var party = new Party { Name = "Отряд" };
party.Pick("меч");
party.Pick("верёвка");
party.CompleteQuest("крипта");
party.OpenDoor("южные ворота");
party.MoveTo(new Point(4, 9));
party.TakeDamage(30);

var service = new CheckpointService();
service.Save(party, "перед склепом");

Console.WriteLine($"Сохранили:   {party.Snapshot()}\n");

Console.WriteLine("Партия идёт дальше и теряет здоровье:");
party.TakeDamage(50);
party.Pick("факел");
party.MoveTo(new Point(12, 1));
Console.WriteLine($"Сейчас:      {party.Snapshot()}\n");

Console.WriteLine("Восстанавливаем чекпойнт:");
service.Restore(party, "перед склепом");
Console.WriteLine($"После:       {party.Snapshot()}\n");

Console.WriteLine("Инвентарь восстановился? Сравните со строкой «Сохранили».");
Console.WriteLine("Если нет — найдите причину в CheckpointService.Save и Restore.\n");

Console.WriteLine("Теперь — инвариант. Партия обещает 0 ≤ Health ≤ 100,");
Console.WriteLine("и TakeDamage это соблюдает. А сеттер?\n");

party.Health = -500;
Console.WriteLine($"  party.Health = -500;  →  Health = {party.Health}, IsAlive = {party.IsAlive}");
party.Health = 9999;
Console.WriteLine($"  party.Health = 9999;  →  Health = {party.Health}");

Console.WriteLine();
Console.WriteLine("И лимит инвентаря. Pick его соблюдает:");
try
{
    for (var i = 0; i < 20; i++) party.Pick("камень " + i);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"  Pick бросил: {e.Message}");
}

Console.WriteLine($"  а теперь мимо Pick: party.Inventory.Add(...) ×5");
for (var i = 0; i < 5; i++) party.Inventory.Add("контрабанда " + i);
Console.WriteLine($"  предметов в инвентаре: {party.Inventory.Count} при лимите {Party.InventoryLimit}");

Console.WriteLine();
Console.WriteLine("Вопросы этапа 0:");
Console.WriteLine("  1. Какие свойства Party открыты только ради CheckpointService?");
Console.WriteLine("  2. Какой инвариант обходит сохранение и как это показать тестом?");
Console.WriteLine("  3. Сколько классов знают внутреннее устройство партии?");
Console.WriteLine("  4. Добавьте в партию новое поле — сколько мест придётся тронуть?");
