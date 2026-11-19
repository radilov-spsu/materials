using StorageDecorators;
using StorageDecorators.Domain;
using Xunit;

namespace StorageDecorators.Tests;

public class StorageTests
{
    [Fact]
    public void Сохранённое_читается_обратно()
    {
        var inner = new MemoryStorage();
        var storage = new FlaggedStorage(inner, compress: true, encrypt: true);
        var payload = Payload.Generate(1024);

        storage.Save("quicksave", payload);

        Assert.Equal(payload, storage.Load("quicksave"));
    }

    [Fact]
    public void Сжатие_уменьшает_размер()
    {
        var plain = new MemoryStorage();
        var packed = new MemoryStorage();
        var payload = Payload.Generate(4096);

        new FlaggedStorage(plain).Save("s", payload);
        new FlaggedStorage(packed, compress: true).Save("s", payload);

        Assert.True(packed.SizeOf("s") < plain.SizeOf("s"));
    }

    // TODO этап 1: один и тот же тест проходит для цепочки из 0 и из 4 обёрток
    // TODO этап 1: каждый декоратор по отдельности делает своё дело
    // TODO этап 2: ЗАМЕР — размер при Encrypting(Compressing(..)) и Compressing(Encrypting(..))
    // TODO этап 2: журнал при Logging(Retry(..)) против Retry(Logging(..))
    // TODO этап 2: повтор действительно повторяет заданное число раз (FlakyStorage.Attempts)
    // TODO этап 3: кеш отдаёт то же значение, не обращаясь к базовому хранилищу
}
