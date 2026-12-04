using GameProxies.Assets;
using GameProxies.DevConsole;
using GameProxies.Services;
using Xunit;

namespace GameProxies.Tests;

public class ProxyTests
{
    [Fact]
    public void Библиотека_грузит_все_ресурсы_сразу()
    {
        Texture.ResetCounters();

        _ = new AssetLibrary();

        // Вот она, проблема этапа 0: загружено всё, хотя не нужно ничего
        Assert.Equal(AssetLibrary.Catalog.Length, Texture.LoadCount);
    }

    [Fact]
    public void Консоль_выполняет_команды_без_проверки_прав()
    {
        var cheats = new CheatCommands();

        cheats.WipeSaves();

        Assert.Contains("WipeSaves()", cheats.Executed);
    }

    // ── Этап 1: виртуальный заместитель ─────────────────────────────────
    // TODO: пока Draw не вызван — Texture.LoadCount не увеличился
    // TODO: после двух Draw подряд загрузка произошла ровно один раз
    // TODO: GetSize() отвечает без загрузки

    // ── Этап 2: защищающий заместитель ──────────────────────────────────
    // TODO: [Theory] таблица истинности: роль × команда → разрешено или AccessDeniedException
    // TODO: при отказе настоящий объект не тронут (CheatCommands.Executed пуст)

    // ── Этап 3: удалённый заместитель ───────────────────────────────────
    // TODO: успешный вызов возвращает значение сервера
    // TODO: сбой канала превращается в ScoreUnavailableException, а не IOException
    // TODO: отмена по CancellationToken срабатывает

    // ── Этап 4: «умная» ссылка ──────────────────────────────────────────
    // TODO: три клиента взяли, двое отпустили — ресурс жив
    // TODO: отпустил третий — ресурс выгружен
    // TODO: повторный Acquire после выгрузки грузит заново
}
