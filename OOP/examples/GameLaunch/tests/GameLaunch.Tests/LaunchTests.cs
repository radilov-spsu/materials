using GameLaunch.Clients;
using GameLaunch.Subsystems;
using Xunit;

namespace GameLaunch.Tests;

public class LaunchTests
{
    [Fact]
    public void Главное_меню_запускает_сессию()
    {
        var session = new MainMenu().Start("crypt", "quicksave", networked: false);

        Assert.Equal("crypt", session.Level);
    }

    [Fact]
    public void Консоль_разработчика_грузит_уровень_без_сохранения()
    {
        var console = new DevConsole();

        var session = console.LoadLevelOnly("sandbox");

        Assert.Equal("sandbox", console.Assets.LoadedLevel);
        Assert.Equal("(нет)", session.SaveName);
    }

    // TODO этап 1: сбой на третьем шаге из шести — первые два свёрнуты
    // TODO этап 1: при сбое оставшиеся шаги не запускаются (проверять по Calls)
    // TODO этап 1: клиенты не упоминают классы подсистем (рефлексия или арх-тест)
    // TODO этап 2: сценарий в обход фасада по-прежнему работает
    // TODO этап 3: подмена подсистемы меняет поведение, а фасад не тронут
}
