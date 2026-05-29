using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Typhon.Scripts.Helpers;

public class TipHelper
{
    public static string MOD_ID = "TYPHON-";
    public static string HUNT = ModdedID("HUNT");

    public static string ENHANCE = ModdedID("ENHANCE");

    public static string ModdedID (string id)
    {
        return MOD_ID + id;
    }

    public static IHoverTip Static(string tipId, params DynamicVar[] vars)
    {
        LocString locString = L10NStatic(tipId + ".title");
        LocString locString2 = L10NStatic(tipId + ".description");
        foreach (DynamicVar dynamicVar in vars)
        {
            locString.Add(dynamicVar);
            locString2.Add(dynamicVar);
        }

        return new HoverTip(locString, locString2);
    }

    public static List<IHoverTip> JoinTips(IEnumerable<IHoverTip> tips, IHoverTip tip)
    {
        var modifiedTips = tips.ToList();
        if (tip == null)
        {
            return modifiedTips;
        }
        modifiedTips.Add(tip);
        return modifiedTips;
    }

    private static LocString L10NStatic(string entry)
    {
        return new LocString("static_hover_tips", entry);
    }
}