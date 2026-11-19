namespace GameLaunch.Subsystems;

public sealed class AudioMixer : Subsystem
{
    public int Volume { get; private set; }

    public void Start(int volume)
    {
        Enter("запуск микшера");
        Volume = volume;
        Console.WriteLine($"  [audio] микшер запущен, громкость {volume}");
    }

    public override void Shutdown()
    {
        if (Started) Console.WriteLine("  [audio] микшер остановлен");
        base.Shutdown();
    }
}
