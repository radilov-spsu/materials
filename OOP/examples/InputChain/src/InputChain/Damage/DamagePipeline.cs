namespace InputChain.Damage;

/// <summary>
/// ЭТАП 0/3. Конвейер урона одним методом. Порядок шагов зашит в код,
/// поменять его можно только правкой этого метода.
/// На этапе 3 это становится цепочкой, где порядок задаётся при сборке.
///
/// Обратите внимание: порядок здесь НЕ случаен. Посчитайте, что получится,
/// если поменять местами щит и сопротивление, — числа в отчёт.
/// </summary>
public sealed class DamagePipeline
{
    public void Apply(DamageRequest request, Target target)
    {
        if (target.IsInvulnerable)
        {
            request.Log("неуязвимость: урона нет");
            request.Blocked = true;
            return;
        }

        if (request.IsCritical)
        {
            request.Amount *= 2;
            request.Log($"крит: урон удвоен до {request.Amount:0.##}");
        }

        var resistance = target.ResistanceFor(request.Type);
        if (resistance > 0)
        {
            request.Amount *= 1 - resistance;
            request.Log($"сопротивление {resistance:P0}: урон до {request.Amount:0.##}");
        }

        if (target.Shield > 0)
        {
            var absorbed = Math.Min(target.Shield, request.Amount);
            target.Shield -= absorbed;
            request.Amount -= absorbed;
            request.Log($"щит поглотил {absorbed:0.##}, осталось урона {request.Amount:0.##}");
        }

        if (target.Armor > 0 && request.Type == DamageType.Physical)
        {
            var reduced = Math.Min(target.Armor, request.Amount);
            request.Amount -= reduced;
            request.Log($"броня сняла {reduced:0.##}, осталось урона {request.Amount:0.##}");
        }

        if (request.Amount <= 0)
        {
            request.Log("до здоровья ничего не дошло");
            return;
        }

        target.Health -= request.Amount;
        request.Log($"здоровье: {target.Health:0.##}");
    }
}
