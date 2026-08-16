using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Typhon.Scripts.Cards;
using Typhon.Scripts.Modifiers;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Patches;

[HarmonyPatch(typeof(NCard),"Reload")]
public static class NCardFramePatch
{
    public static float TyphonScale = 1.68f;

    [HarmonyPostfix]
    public static void Postfix(NCard __instance)
    {
        TextureRect frame = (TextureRect)AccessTools.Field(typeof(NCard),"_frame").GetValue(__instance);
        if (frame != null)
        {
            Vector2 scale = frame.Scale;
            if(__instance.Model is AbstractTyphonCard && __instance.Model.Pool is TyphonCardPool)
            {
                frame.Scale = new(TyphonScale,TyphonScale);
                frame.Material = null;
            }
            else if(scale.X==TyphonScale && scale.Y==TyphonScale)
            {
                frame.Scale = new(1,1);
            }
        }
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.ShouldGlowGold), MethodType.Getter)]
public static class CardModelShouldGlowGoldPatch
{
    [HarmonyPrefix]
    public static bool Prefix(CardModel __instance, ref bool __result)
    {
        FieldInfo field = AccessTools.Field(typeof(CardEnergyCost), "_localModifiers");
        List<LocalCostModifier> modifiers = (List<LocalCostModifier>)field.GetValue(__instance.EnergyCost);
        if (modifiers != null)
        {
            if(modifiers.Find(m=>m is ContinueModifier||m is AlternateModifier) != null)
            {
                __result = true;
                return false;
            }
        }
        return true;
    }
}
