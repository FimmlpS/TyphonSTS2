using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Typhon.Scripts.Cards;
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