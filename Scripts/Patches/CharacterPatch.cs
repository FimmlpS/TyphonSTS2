using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using Typhon.Scripts.Characters;

namespace Typhon.Scripts.Patches;

[HarmonyPatch(typeof(NRestSiteCharacter),"GetChildSpineNodes")]
public class CancelSpineFindPatch
{
    [HarmonyPrefix]
    public static bool Prefix(NRestSiteCharacter __instance, ref IEnumerable<Node2D> __result)
    {
        if (__instance is TyphonRestSiteCharacter typhon && typhon.cancelRight)
        {
            __result = new List<Node2D>();
            return false;
        }
        return true;
    }
}

// [HarmonyPatch(typeof(NMerchantCharacter),nameof(NMerchantCharacter.PlayAnimation))]
// public class AnimationRename2Patch
// {

//     [HarmonyPrefix]
//     public static bool Prefix(NMerchantCharacter __instance,string anim, bool loop)
//     {
//         if (__instance.GetChild(0).FindChild("IMTYPHON")!=null)
//         {
//             return false;
//         }
//         return true;
//     }

//     [HarmonyPostfix]
//     public static void Postfix(NMerchantCharacter __instance)
//     {
//         if (__instance.GetChild(0).FindChild("IMTYPHON")!=null)
//         {
//             __instance.PlayAnimation("Relax", true);
//         }
//     }
// }