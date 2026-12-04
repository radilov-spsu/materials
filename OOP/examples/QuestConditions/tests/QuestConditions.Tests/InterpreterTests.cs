using QuestConditions;
using QuestConditions.Expressions;
using QuestConditions.Model;
using Xunit;

namespace QuestConditions.Tests;

/// <summary>
/// Примеры. Основные тесты пишете вы — список в задании (минимум двадцать).
/// </summary>
public class InterpreterTests
{
    [Fact]
    public void Зашитое_условие_работает_как_эталон()
    {
        // Этот тест описывает поведение, которое ваш интерпретатор
        // обязан воспроизвести один в один для CryptKey.
        var p = new Player { Level = 5 };
        p.Inventory.Add("ключ от склепа");

        Assert.True(HardcodedQuestRules.IsAvailable(QuestId.CryptKey, p));

        p.VisitedPlaces.Add("крипта");
        Assert.False(HardcodedQuestRules.IsAvailable(QuestId.CryptKey, p));
    }

    [Fact]
    public void Контекст_строится_из_игрока_и_отвечает_на_вопросы()
    {
        var p = new Player { Level = 9, Time = "ночь" };
        p.Inventory.Add("отмычка");
        p.VisitedPlaces.Add("крипта");
        p.Reputation["воры"] = 40;

        var ctx = Context.From(p);

        Assert.Equal(9, ctx.Level);
        Assert.Equal("ночь", ctx.Time);
        Assert.True(ctx.Has("отмычка"));
        Assert.False(ctx.Has("лопата"));
        Assert.True(ctx.Visited("крипта"));
        Assert.Equal(40, ctx.Reputation("воры"));
        Assert.Equal(0, ctx.Reputation("жрецы"));   // неизвестная фракция — ноль
    }

    // ЭТАП 3.1. Круговой тест печати. Снимите Skip, когда будет парсер и Print().
    [Theory(Skip = "Этап 3: снимите Skip, когда появятся Parser и Print")]
    [InlineData("level >= 5 and has(\"ключ\")")]
    [InlineData("not visited(\"крипта\") or reputation(\"воры\") > 30")]
    [InlineData("level >= 1 or level >= 99 and level >= 100")]
    public void Печать_и_повторный_разбор_дают_то_же_дерево(string source)
    {
        // var once  = Parser.Parse(source);
        // var twice = Parser.Parse(once.Print());
        // Assert.Equal(once.Print(), twice.Print());
        Assert.Fail($"Реализуйте Parser и Print, затем разберите: {source}");
    }
}
