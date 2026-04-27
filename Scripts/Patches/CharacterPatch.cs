using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Random;

namespace Typhon.Scripts.Patches;

[HarmonyPatch(typeof(NRestSiteCharacter),nameof(NRestSiteCharacter._Ready))]
public class AnimationRenamePatch
{
    public static bool cancelRightNow = false;

    [HarmonyPrefix]
    public static void Prefix(NRestSiteCharacter __instance)
    {
        if (__instance.Player?.Character is Characters.Typhon)
        {
            cancelRightNow = true;
        }
    }

    [HarmonyPostfix]
    public static void Postfix(NRestSiteCharacter __instance)
    {
        cancelRightNow = false;
        if (__instance.Player?.Character is Characters.Typhon)
        {
            Node2D childSpineNode = __instance.GetChildren().OfType<Node2D>().FirstOrDefault(node => node.GetClass() == "SpineSprite");
            if(childSpineNode == null)
            {
                return;
            }
            MegaTrackEntry megaTrackEntry = new MegaSprite(childSpineNode).GetAnimationState().SetAnimation("Sit");
            megaTrackEntry?.SetTrackTime(megaTrackEntry.GetAnimationEnd() * Rng.Chaotic.NextFloat());
        }
    }
}


[HarmonyPatch(typeof(NRestSiteCharacter),"GetChildSpineNodes")]
public class CancelSpineFindPatch
{
    [HarmonyPrefix]
    public static bool Prefix(NRestSiteCharacter __instance, ref IEnumerable<Node2D> __result)
    {
        if (AnimationRenamePatch.cancelRightNow)
        {
            __result = new List<Node2D>();
            return false;
        }
        return true;
    }
}