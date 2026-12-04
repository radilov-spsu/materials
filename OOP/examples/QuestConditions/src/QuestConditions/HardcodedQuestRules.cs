using QuestConditions.Model;

namespace QuestConditions;

/// <summary>
/// ЭТАП 0. Четырнадцать условий, зашитых в switch.
/// Добавить квест = поправить этот файл, пересобрать игру, выложить патч.
/// Дизайнер этого сделать не может.
///
/// Задание этапа 0: посчитать квесты, посчитать уникальные ВИДЫ проверок
/// (уровень, предмет, посещение, репутация, время) и выписать грамматику в BNF.
/// </summary>
public static class HardcodedQuestRules
{
    public static bool IsAvailable(QuestId id, Player p) => id switch
    {
        QuestId.CryptKey =>
            p.Level >= 5 && p.Has("ключ от склепа") && !p.Visited("крипта"),

        QuestId.ThiefsDeal =>
            (p.ReputationWith("воры") > 30 || p.Has("отмычка")) && p.Time == "ночь",

        QuestId.DrownedChapel =>
            p.Level >= 8 && p.Visited("затопленный берег") && !p.Has("печать воды"),

        QuestId.WolfPack =>
            p.Level >= 3 && p.Time != "день" && p.ReputationWith("охотники") >= 10,

        QuestId.SaltRoad =>
            p.Has("соляная грамота") && p.ReputationWith("купцы") > 0,

        QuestId.BrokenSeal =>
            p.Level >= 12 && p.Has("печать воды") && p.Has("печать огня")
            && !p.Visited("нижний чертог"),

        QuestId.MidnightMarket =>
            p.Time == "ночь" && (p.ReputationWith("воры") > 50 || p.ReputationWith("купцы") > 50),

        QuestId.OldDebt =>
            p.ReputationWith("купцы") < 0 && p.Level >= 4,

        QuestId.GravediggersFavour =>
            p.Visited("крипта") && p.Has("лопата") && p.Time != "утро",

        QuestId.LostCaravan =>
            p.Level >= 6 && p.Visited("соляная дорога") && !p.Has("карта каравана"),

        QuestId.BurningField =>
            p.Has("печать огня") && p.ReputationWith("охотники") >= 20 && p.Level >= 9,

        QuestId.SilentBell =>
            p.Visited("затопленный берег") && p.Visited("крипта") && p.Time == "вечер",

        QuestId.HollowTree =>
            p.Level >= 2 && !p.Visited("дуплистое дерево"),

        QuestId.LastRites =>
            p.Level >= 15 && p.Has("печать воды") && p.Has("печать огня")
            && p.Visited("нижний чертог") && p.ReputationWith("жрецы") > 40,

        _ => false
    };
}
