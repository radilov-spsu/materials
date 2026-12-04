namespace GameProxies.DevConsole;

public interface ICheatCommands
{
    void GiveItem(string item, int count);
    void Teleport(string level);
    void SetHealth(int value);
    void WipeSaves();
}
