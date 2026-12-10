using CombatEvents.Subsystems;

namespace CombatEvents;

/// <summary>
/// ЭТАП 0. Противник вызывает шесть подсистем напрямую — и, чтобы вызвать,
/// держит на них ссылки и знает их типы.
///
/// Задание этапа 0: посчитать подсистемы, поля и using-директивы; найти
/// подсистему, нужную только в отладке; найти пару, у которой ВАЖЕН порядок.
/// </summary>
public sealed class Enemy
{
    private readonly HealthBar _healthBar;
    private readonly CombatLog _log;
    private readonly AchievementTracker _achievements;
    private readonly SoundSystem _sound;
    private readonly Analytics? _analytics;
    private readonly AllyAi _allies;

    public Enemy(string name,
                 HealthBar healthBar,
                 CombatLog log,
                 AchievementTracker achievements,
                 SoundSystem sound,
                 AllyAi allies,
                 Analytics? analytics = null)
    {
        Name = name;
        _healthBar = healthBar;
        _log = log;
        _achievements = achievements;
        _sound = sound;
        _allies = allies;
        _analytics = analytics;   // null в релизной сборке — отсюда проверки ниже
    }

    public string Name { get; }
    public double Health { get; private set; } = 100;
    public double MaxHealth { get; } = 100;
    public bool IsAlive => Health > 0;

    public void TakeDamage(double amount)
    {
        if (!IsAlive) return;

        Health = Math.Max(0, Health - amount);

        // шесть вызовов подряд, порядок зашит здесь и больше нигде не описан
        _healthBar.Show(Health / MaxHealth);
        _log.Write($"{Name} получает {amount:0.##} урона, остаётся {Health:0.##}");
        _sound.Play(amount > 30 ? "heavy_hit" : "hit");
        _analytics?.Track("damage", amount);

        if (!IsAlive)
        {
            // ВАЖНО: звук смерти должен прозвучать ПОСЛЕ звука попадания,
            // а полоса здоровья спрятаться ПОСЛЕ того, как показала ноль.
            // Нигде, кроме этого метода, об этом не сказано.
            _sound.Play("death");
            _healthBar.Hide();
            _log.Write($"{Name} повержен");
            _achievements.OnKill();
            _allies.Retarget();
            _analytics?.Track("kill", 1);
        }
    }

    public void Heal(double amount)
    {
        if (!IsAlive) return;
        Health = Math.Min(MaxHealth, Health + amount);

        // то же самое, скопировано
        _healthBar.Show(Health / MaxHealth);
        _log.Write($"{Name} восстанавливает {amount:0.##}");
        _analytics?.Track("heal", amount);
    }
}
