using StorageDecorators;
using StorageDecorators.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var payload = Payload.Generate(4096);
Console.WriteLine($"Исходный размер сохранения: {payload.Length} байт");
Console.WriteLine();

// Три конфигурации — и все собираются одним классом с флагами
var debug = new MemoryStorage();
new FlaggedStorage(debug, compress: true, log: true).Save("quicksave", payload);
Console.WriteLine($"Отладочная (сжатие + журнал): {debug.SizeOf("quicksave")} байт");

var release = new MemoryStorage();
new FlaggedStorage(release, compress: true, encrypt: true).Save("quicksave", payload);
Console.WriteLine($"Релизная (сжатие + шифрование): {release.SizeOf("quicksave")} байт");

var cloud = new MemoryStorage();
new FlaggedStorage(cloud, compress: true, encrypt: true, retry: true).Save("quicksave", payload);
Console.WriteLine($"Облачная (+ повторы): {cloud.SizeOf("quicksave")} байт");

Console.WriteLine();
Console.WriteLine("А теперь вопрос этапа 0: как этими флагами задать ОБРАТНЫЙ порядок —");
Console.WriteLine("сначала зашифровать, потом сжать? Размер получится другим.");

// TODO этап 1: четыре декоратора вместо флагов
// TODO этап 2: замерить размер при двух порядках сжатия и шифрования
// TODO этап 2: сравнить журнал при Logging(Retry(..)) и Retry(Logging(..))
// TODO этап 3: эксперименты о границах паттерна
