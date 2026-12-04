using InputChain.Ui;

namespace InputChain.Input;

/// <summary>
/// ЭТАП 0. Обработка Escape одной лестницей if.
/// Здесь же — почти такая же лестница для кнопки Back на геймпаде.
/// Найдите дублирование и объясните, почему его нельзя убрать,
/// не вынеся обработку в отдельные объекты.
/// </summary>
public sealed class InputHandler
{
    private readonly ModalDialog _dialog;
    private readonly InventoryWindow _inventory;
    private readonly PauseMenu _pause;
    private readonly CombatState _combat;

    public InputHandler(ModalDialog dialog, InventoryWindow inventory, PauseMenu pause, CombatState combat)
    {
        _dialog = dialog;
        _inventory = inventory;
        _pause = pause;
        _combat = combat;
    }

    public void OnEscape()
    {
        if (_dialog.IsOpen)
        {
            _dialog.Close();
            return;
        }

        if (_inventory.IsOpen)
        {
            _inventory.Close();
            return;
        }

        if (_combat.InCombat)
        {
            if (_combat.IsAiming)
            {
                _combat.CancelAim();
                return;
            }

            Console.WriteLine("  из боя по Escape не выйти");
            return;
        }

        if (_pause.IsOpen)
        {
            _pause.Close();
            return;
        }

        _pause.Open();
    }

    /// <summary>
    /// Кнопка Back на геймпаде. Почти Escape, но меню паузы она НЕ открывает,
    /// а в бою ничего не пишет. Скопировано и поправлено руками.
    /// </summary>
    public void OnGamepadBack()
    {
        if (_dialog.IsOpen)
        {
            _dialog.Close();
            return;
        }

        if (_inventory.IsOpen)
        {
            _inventory.Close();
            return;
        }

        if (_combat.InCombat)
        {
            if (_combat.IsAiming)
            {
                _combat.CancelAim();
                return;
            }

            return;
        }

        if (_pause.IsOpen)
        {
            _pause.Close();
        }
    }
}
