namespace GameProxies.Services;

public interface IScoreService
{
    int GetBestScore(string player);
    void SubmitScore(string player, int score);
}

/// <summary>Доменное исключение. Сетевые подробности в игровой код попадать не должны.</summary>
public sealed class ScoreUnavailableException : Exception
{
    public ScoreUnavailableException(string message) : base(message) { }
}
