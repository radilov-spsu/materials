namespace EnemyTactics.Model;

public readonly record struct Point(double X, double Y)
{
    public double DistanceTo(Point other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public Point Towards(Point target, double step)
    {
        var d = DistanceTo(target);
        if (d < 1e-9) return this;
        return new Point(X + (target.X - X) / d * step, Y + (target.Y - Y) / d * step);
    }
}

public enum Behaviour { CloseIn, KeepDistance, Flank, Retreat }

public enum WeaponKind { Sword, Bow, Staff }

/// <summary>Что противник решил сделать на этом ходу.</summary>
public readonly record struct MoveDecision(Point Target, string Reason)
{
    public static MoveDecision Stay(Point at, string reason) => new(at, reason);
}

/// <summary>Укрытия на поле. Нужны «обходу с фланга».</summary>
public sealed class Battlefield
{
    public Battlefield(IReadOnlyList<Point> covers) => Covers = covers;

    public IReadOnlyList<Point> Covers { get; }

    public Point NearestCover(Point from) =>
        Covers.Count == 0 ? from : Covers.OrderBy(c => c.DistanceTo(from)).First();
}
