namespace EnemyStates;

public readonly record struct Point(double X, double Y)
{
    public double DistanceTo(Point o) => Math.Sqrt((X - o.X) * (X - o.X) + (Y - o.Y) * (Y - o.Y));
}

/// <summary>
/// ЭТАП 0. Поведение противника выражено шестью булевыми флагами.
///
/// Задание этапа 0:
///   - сколько флагов, сколько сочетаний даёт 2^n, сколько из них осмысленны;
///   - найти код, приводящий к бессмысленному сочетанию, и воспроизвести тестом;
///   - сосчитать проверки вида if (isAlive &amp;&amp; !isStunned &amp;&amp; ...) и найти две,
///     которые должны совпадать, но различаются;
///   - нарисовать диаграмму состояний «как есть».
/// </summary>
public sealed class Enemy
{
    public string Name { get; }

    public Enemy(string name, Point at)
    {
        Name = name;
        Position = at;
    }

    // --- шесть флагов ---
    public bool IsAlive { get; private set; } = true;
    public bool IsStunned { get; private set; }
    public bool IsAggressive { get; private set; }
    public bool HasTarget { get; private set; }
    public bool IsFleeing { get; private set; }
    public bool IsPatrolling { get; private set; }

    public double Health { get; private set; } = 100;
    public Point Position { get; private set; }
    public Point? Target { get; private set; }
    public int StunTicksLeft { get; private set; }

    public List<string> Journal { get; } = new();

    public string Flags =>
        $"alive={IsAlive} stunned={IsStunned} aggro={IsAggressive} " +
        $"target={HasTarget} fleeing={IsFleeing} patrol={IsPatrolling}";

    public void StartPatrol()
    {
        // проверка №1
        if (!IsAlive || IsStunned) return;

        IsPatrolling = true;
        IsFleeing = false;
        Journal.Add("начал патрулирование");
    }

    public void SpotTarget(Point target)
    {
        // проверка №2 — почти такая же, но без !IsStunned.
        // Сравните её с проверкой №1 и решите, какая из них правильная.
        if (!IsAlive) return;

        Target = target;
        HasTarget = true;
        IsAggressive = true;
        IsPatrolling = false;
        Journal.Add("заметил цель");
    }

    public void LoseTarget()
    {
        if (!IsAlive) return;

        Target = null;
        HasTarget = false;
        IsAggressive = false;
        Journal.Add("потерял цель");
    }

    public void TakeDamage(double amount)
    {
        if (!IsAlive) return;

        Health = Math.Max(0, Health - amount);
        Journal.Add($"получил {amount:0.##}, осталось {Health:0.##}");

        if (Health == 0)
        {
            IsAlive = false;
            // ЛОВУШКА: остальные флаги никто не сбрасывает.
            // Мёртвый противник остаётся агрессивным, с целью и, возможно, оглушённым.
            Journal.Add("погиб");
            return;
        }

        if (Health < 33 && !IsStunned)
        {
            IsFleeing = true;
            IsAggressive = false;
            Journal.Add("обратился в бегство");
        }
    }

    public void Stun(int ticks)
    {
        // проверка №3: про IsAlive забыли вовсе
        IsStunned = true;
        StunTicksLeft = ticks;
        Journal.Add($"оглушён на {ticks}");
    }

    public void Tick()
    {
        if (IsStunned)
        {
            StunTicksLeft--;
            if (StunTicksLeft <= 0)
            {
                IsStunned = false;
                Journal.Add("пришёл в себя");
            }
            return;
        }

        if (!IsAlive) return;

        if (IsFleeing)
        {
            Position = new Point(Position.X - 1, Position.Y);
            if (Target is null || Position.DistanceTo(Target.Value) > 20)
            {
                IsFleeing = false;
                Journal.Add("оторвался");
            }
            return;
        }

        if (IsAggressive && HasTarget && Target is not null)
        {
            var d = Position.DistanceTo(Target.Value);
            if (d <= 1.5)
            {
                Journal.Add("атакует");
            }
            else
            {
                Position = new Point(Position.X + 1, Position.Y);
                Journal.Add("преследует");
            }
            return;
        }

        if (IsPatrolling)
        {
            Position = new Point(Position.X, Position.Y + 1);
            Journal.Add("патрулирует");
            return;
        }

        Journal.Add("ждёт");
    }

    public override string ToString() => $"{Name}: hp={Health:0} {Flags}";
}
