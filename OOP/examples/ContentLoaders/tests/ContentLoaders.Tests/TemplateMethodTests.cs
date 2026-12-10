using ContentLoaders;
using Xunit;

namespace ContentLoaders.Tests;

/// <summary>
/// Примеры и два теста, фиксирующих баги этапа 0.
/// Остальное пишете вы — список в задании.
/// </summary>
public class TemplateMethodTests
{
    [Fact]
    public void Все_три_загрузчика_грузят_корректный_файл()
    {
        Assert.True(new LevelLoader().Load(ContentFormat.Pack(3, "a;b")).Ok);
        Assert.True(new SaveLoader().Load(ContentFormat.Pack(2, "a;b")).Ok);
        Assert.True(new ModPackLoader().Load(ContentFormat.Pack(5, "a;b")).Ok);
    }

    [Fact]
    public void Сохранение_разбирает_тело_до_проверки_версии()
    {
        // ЭТАП 0, пункт 2. Тест фиксирует БАГ: версия проверяется слишком поздно,
        // и тело неподдерживаемого файла уже разобрано.
        // После этапа 1 порядок станет общим, и этот тест должен начать падать —
        // тогда инвертируйте его.
        var loader = new SaveLoader();
        loader.Load(ContentFormat.Pack(99, "a;b"));

        var stages = loader.Log.Stages;
        var bodyAt = stages.ToList().IndexOf("прочитать тело");
        var versionAt = stages.ToList().IndexOf("проверить версию");

        Assert.True(bodyAt < versionAt, "тело читается раньше проверки версии");
    }

    [Fact]
    public void Мод_пакет_не_закрывает_источник()
    {
        // ЭТАП 0, пункт 3. Тест фиксирует утечку: шаг «закрыть источник» потерян.
        // После этапа 1 закрытие окажется в шаблонном методе, и этот тест
        // должен начать падать.
        var loader = new ModPackLoader();
        loader.Load(ContentFormat.Pack(5, "a;b"));

        Assert.False(loader.LastSource!.IsClosed);
    }

    // ЭТАП 1. Общая последовательность стадий у всех наследников.
    [Fact(Skip = "Этап 1: снимите Skip, когда появится ContentLoader с шаблонным методом")]
    public void Последовательность_стадий_одинакова_у_всех_загрузчиков()
    {
        Assert.Fail("Вынесите каркас в базовый класс и сравните Log.Stages.");
    }

    // ЭТАП 3. Принцип Голливуда.
    [Fact(Skip = "Этап 3: снимите Skip и докажите, что базовый класс вызывает наследника")]
    public void Базовый_класс_вызывает_наследника_а_не_наоборот()
    {
        Assert.Fail("Проверьте по журналу, что первая запись принадлежит базовому классу.");
    }
}
