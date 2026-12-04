using InputChain.Damage;
using InputChain.Input;
using InputChain.Ui;
using Xunit;

namespace InputChain.Tests;

/// <summary>
/// Два примера. Остальные тесты пишете вы — список в задании.
/// </summary>
public class ChainTests
{
    private static (InputHandler input, ModalDialog dialog, InventoryWindow inventory,
                    PauseMenu pause, CombatState combat) Build()
    {
        var dialog = new ModalDialog();
        var inventory = new InventoryWindow();
        var pause = new PauseMenu();
        var combat = new CombatState();
        return (new InputHandler(dialog, inventory, pause, combat), dialog, inventory, pause, combat);
    }

    [Fact]
    public void Escape_закрывает_верхний_элемент_и_не_трогает_нижний()
    {
        var (input, dialog, inventory, _, _) = Build();
        inventory.Open();
        dialog.Open();

        input.OnEscape();

        Assert.False(dialog.IsOpen);
        Assert.True(inventory.IsOpen);          // инвентарь остался открыт
        Assert.Equal(0, inventory.CloseCount);  // и его никто не закрывал
    }

    [Fact]
    public void Конвейер_урона_учитывает_крит_сопротивление_щит_и_броню()
    {
        var target = new Target { Shield = 20, Armor = 10, Health = 100 };
        target.Resistance[DamageType.Physical] = 0.25;

        var request = new DamageRequest(40, DamageType.Physical, isCritical: true);
        new DamagePipeline().Apply(request, target);

        // 40 * 2 = 80; минус 25% = 60; щит 20 -> 40; броня 10 -> 30
        Assert.Equal(0, target.Shield);
        Assert.Equal(70, target.Health);
    }

    // ЭТАП 2. Этот тест обязан падать до того, как вы решите проблему
    // негарантированного получения. Снимите Skip, когда дойдёте до этапа 2.
    [Fact(Skip = "Этап 2: снимите Skip и доведите до зелёного")]
    public void Необработанный_запрос_не_теряется_молча()
    {
        Assert.Fail("Реализуйте возврат признака обработки или терминальное звено.");
    }
}
