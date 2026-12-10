using EnemyTactics.Model;

namespace EnemyTactics;

/// <summary>
/// ЭТАП 0. Решение о движении — один метод на всё.
///
/// Задание этапа 0:
///   - посчитать ветки, глубину вложенности и цикломатическую сложность;
///   - заполнить таблицу «поведение × оружие»: что реализовано, что продублировано,
///     что проваливается в default;
///   - найти ветку, где лук и посох обработаны ДОСЛОВНО одинаково;
///   - прикинуть, сколько мест придётся тронуть ради поведения «трус».
/// </summary>
public static class EnemyAi
{
    public static MoveDecision DecideMove(Enemy self, Point target, Battlefield field)
    {
        var distance = self.Position.DistanceTo(target);

        switch (self.Behaviour)
        {
            case Behaviour.CloseIn:
                if (distance <= self.PreferredRange)
                    return MoveDecision.Stay(self.Position, "уже на дистанции удара");

                switch (self.Weapon)
                {
                    case WeaponKind.Sword:
                        return new MoveDecision(
                            self.Position.Towards(target, self.Speed),
                            "мечник идёт вплотную");

                    case WeaponKind.Bow:
                        // лучник сближается осторожнее
                        return new MoveDecision(
                            self.Position.Towards(target, self.Speed * 0.5),
                            "лучник подходит осторожно");

                    case WeaponKind.Staff:
                        // шаман сближается осторожнее
                        return new MoveDecision(
                            self.Position.Towards(target, self.Speed * 0.5),
                            "шаман подходит осторожно");

                    default:
                        return MoveDecision.Stay(self.Position, "неизвестное оружие");
                }

            case Behaviour.KeepDistance:
                if (self.Weapon == WeaponKind.Sword)
                {
                    // мечнику держать дистанцию незачем, но и обработки нет
                    return MoveDecision.Stay(self.Position, "мечник не умеет держать дистанцию");
                }

                if (distance < self.PreferredRange - 1)
                {
                    var away = new Point(
                        self.Position.X - (target.X - self.Position.X) * 0.2,
                        self.Position.Y - (target.Y - self.Position.Y) * 0.2);
                    return new MoveDecision(away, "отходит на дистанцию выстрела");
                }

                if (distance > self.PreferredRange + 1)
                    return new MoveDecision(
                        self.Position.Towards(target, self.Speed * 0.5),
                        "подтягивается на дистанцию выстрела");

                return MoveDecision.Stay(self.Position, "дистанция подходящая");

            case Behaviour.Flank:
                // обход реализован только для мечника: остальным нужны позиции союзников,
                // а их сюда никто не передал
                if (self.Weapon == WeaponKind.Sword)
                {
                    var cover = field.NearestCover(self.Position);
                    return new MoveDecision(
                        self.Position.Towards(cover, self.Speed),
                        "мечник заходит через укрытие");
                }

                return MoveDecision.Stay(self.Position, "обход не реализован");

            case Behaviour.Retreat:
                if (self.HealthFraction > 0.5)
                    return MoveDecision.Stay(self.Position, "отступать рано");

                var back = new Point(
                    self.Position.X - (target.X - self.Position.X) * 0.5,
                    self.Position.Y - (target.Y - self.Position.Y) * 0.5);
                return new MoveDecision(back, "отступает");

            default:
                return MoveDecision.Stay(self.Position, "поведение не задано");
        }
    }
}
