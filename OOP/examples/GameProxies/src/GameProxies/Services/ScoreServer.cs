namespace GameProxies.Services;

/// <summary>«Серверная» реализация: живёт по ту сторону канала.</summary>
public sealed class ScoreServer : IScoreService
{
    private readonly Dictionary<string, int> _scores = new() { ["Аня"] = 900 };

    public int GetBestScore(string player) => _scores.GetValueOrDefault(player);

    public void SubmitScore(string player, int score)
    {
        if (score > _scores.GetValueOrDefault(player)) _scores[player] = score;
    }
}
