namespace InputChain.Ui;

/// <summary>Состояние боя. Из боя нельзя выйти по Escape, но можно отменить прицеливание.</summary>
public sealed class CombatState
{
    public bool InCombat { get; set; }
    public bool IsAiming { get; set; }

    /// <summary>Шпион для тестов: сколько раз отменили прицеливание.</summary>
    public int AimCancelCount { get; private set; }

    public void CancelAim()
    {
        if (!IsAiming) return;
        IsAiming = false;
        AimCancelCount++;
        Console.WriteLine("  отменено прицеливание");
    }
}
