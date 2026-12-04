namespace InputChain.Ui;

/// <summary>Элемент интерфейса, который может быть открыт и хочет реагировать на Escape.</summary>
public abstract class UiElement
{
    public bool IsOpen { get; private set; }

    /// <summary>Сколько раз элемент фактически закрыли. Нужно тестам как шпион.</summary>
    public int CloseCount { get; private set; }

    public string Title { get; }

    protected UiElement(string title) => Title = title;

    public void Open()
    {
        IsOpen = true;
        Console.WriteLine($"  открыт: {Title}");
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        CloseCount++;
        Console.WriteLine($"  закрыт: {Title}");
    }
}

/// <summary>Модальный диалог: подтверждение выхода, продажа предмета и прочее.</summary>
public sealed class ModalDialog : UiElement
{
    public ModalDialog() : base("модальный диалог") { }
}

/// <summary>Инвентарь.</summary>
public sealed class InventoryWindow : UiElement
{
    public InventoryWindow() : base("инвентарь") { }
}

/// <summary>Меню паузы.</summary>
public sealed class PauseMenu : UiElement
{
    public PauseMenu() : base("меню паузы") { }
}
