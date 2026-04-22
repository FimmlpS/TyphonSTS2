using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Patches;

public class NPowerField
{
    public static SpireField<NPower, NExtraAmountLabel> extraLabel = new (()=>null);
}

public class NExtraAmountLabel
{
    public const string NameOnly = "TyphonExtraAmountLabel";

    public MegaLabel _extraAmountLabel;
}

[HarmonyPatch(typeof(NPower), nameof(NPower._Ready))]
public static class PowerReadyPatch
{
    [HarmonyPostfix]
    public static void Postfix(NPower __instance)
    {
        try
        {
            MegaLabel amountLabel = __instance.GetNode<MegaLabel>("%AmountLabel");
            if (amountLabel != null)
            {
                Node parentNode = amountLabel.GetParent();
                if(parentNode == null)
                {
                    return;
                }
                NExtraAmountLabel label = new NExtraAmountLabel();

                MegaLabel extraAmountLabel = (MegaLabel)amountLabel.Duplicate();
                extraAmountLabel.Name = NExtraAmountLabel.NameOnly;
                parentNode.AddChild(extraAmountLabel);
                extraAmountLabel.SetPosition(amountLabel.GetPosition() + new Vector2(0, -20));
                extraAmountLabel.SetTextAutoSize(string.Empty);
                extraAmountLabel.Visible = true;

                label._extraAmountLabel = extraAmountLabel;
                NPowerField.extraLabel.Set(__instance, label);
            }
        }
        catch (Exception e)
        {
            //wow
        }
    }
}

[HarmonyPatch(typeof(NPower), "RefreshAmount")]
public static class PowerRefreshPatch
{
    [HarmonyPostfix]
    public static void Postfix(NPower __instance)
    {
        NExtraAmountLabel label = NPowerField.extraLabel.Get(__instance);
        if (label != null)
        {
            if (__instance.Model != null)
            {
                if(__instance.Model is IExtraAmountSubscriber)
                {
                    label._extraAmountLabel.AddThemeColorOverride(ThemeConstants.Label.FontColor,((IExtraAmountSubscriber)__instance.Model).GetExtraAmountColor());
                    label._extraAmountLabel.SetTextAutoSize(((IExtraAmountSubscriber)__instance.Model).GetExtraAmountText());
                }
                else
                {
                    label._extraAmountLabel.SetTextAutoSize(string.Empty);
                }
            }
            else
            {
                label._extraAmountLabel.SetTextAutoSize(string.Empty);
            }
        }

    }
}