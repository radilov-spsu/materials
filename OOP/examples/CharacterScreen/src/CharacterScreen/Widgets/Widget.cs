namespace CharacterScreen.Widgets;

/// <summary>
/// ЭТАП 0. Базовый элемент. Пока он не знает ни про какого посредника:
/// связи зашиты в наследниках прямыми ссылками друг на друга.
///
/// ЭТАП 1: сюда приходит защищённое поле с интерфейсом посредника,
/// а <see cref="Changed"/> начинает сообщать посреднику «я изменился»
/// вместо того, чтобы наследник сам дёргал соседей.
/// </summary>
public abstract class Widget
{
    protected Widget(string title) => Title = title;

    public string Title { get; }

    /// <summary>Шпион для тестов: сколько раз элемент перестраивался.</summary>
    public int RefreshCount { get; private set; }

    public bool IsEnabled { get; protected set; } = true;

    protected void CountRefresh() => RefreshCount++;

    /// <summary>Вызывается наследником, когда его состояние изменилось.</summary>
    protected abstract void OnChanged();

    public void Changed()
    {
        CountRefresh();
        OnChanged();
    }
}
