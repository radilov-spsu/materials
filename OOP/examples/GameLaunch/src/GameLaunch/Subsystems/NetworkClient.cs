namespace GameLaunch.Subsystems;

public sealed class NetworkClient : Subsystem
{
    public bool Connected { get; private set; }

    public void Connect()
    {
        Enter("подключение к серверу");
        Connected = true;
        Console.WriteLine("  [net] соединение установлено");
    }

    public override void Shutdown()
    {
        if (Started) Console.WriteLine("  [net] соединение закрыто");
        Connected = false;
        base.Shutdown();
    }
}
