using System.Reflection;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Patches;

public class NHealthBarField
{
    public static SpireField<NHealthBar, NCreatureCollapseBar> collapseBar = new (()=>null);
}

public class NCreatureCollapseBar
{
    public const string NameOnly = "TyphonCollapseForeground";

    public Creature _creature;

    public Control _hpForeground;

    public Control _collapseForeground;

    public bool IsCollapseLethal(int num)
    {
        if (_creature == null)
        {
            return false;
        }
        if(num<=0 || !_creature.HasPower<CollapsePower>())
        {
            return false;
        }
        return num >= _creature.CurrentHp;
    }
}

[HarmonyPatch(typeof(NHealthBar), nameof(NHealthBar._Ready))]
public static class BarReadyPatch
{
    [HarmonyPostfix]
    public static void Postfix(NHealthBar __instance)
    {
        try
        {
            Control doom = __instance.GetNode<Control>("%DoomForeground");
            Control hp = __instance.GetNode<Control>("%HpForeground");
            if (doom != null && hp!=null)
            {
                Node parentNode = doom.GetParent();
                if(parentNode == null)
                {
                    return;
                }
                NCreatureCollapseBar bar = new NCreatureCollapseBar();
                bar._hpForeground = hp;

                Control collapseForeground = (Control)doom.Duplicate();
                collapseForeground.Name = NCreatureCollapseBar.NameOnly;
                bar._collapseForeground = collapseForeground;
                parentNode.AddChild(collapseForeground);

                collapseForeground.Position = doom.Position;
                collapseForeground.Size = doom.Size;
                collapseForeground.Visible = doom.Visible;
                collapseForeground.Modulate = doom.Modulate;

                NHealthBarField.collapseBar.Set(__instance, bar);
            }
        }
        catch(Exception e)
        {
            //wow
        }
    }
}

//生物设置
[HarmonyPatch(typeof(NHealthBar), "SetCreature")]
public static class BarCreaturePatch
{
    [HarmonyPrefix]
    public static void Postfix(NHealthBar __instance, Creature creature)
    {
        NCreatureCollapseBar bar = NHealthBarField.collapseBar.Get(__instance);
        if (bar == null)
        {
            return;
        }
        bar._creature = creature;
    }
}

//隐藏
[HarmonyPatch(typeof(NHealthBar), "RefreshForeground")]
public static class BarRefreshPatch
{
    public static float GetFgWidth(NCreatureCollapseBar bar, int amount, float maxFgWidth)
    {
        if(bar._creature.MaxHp <= 0)
        {
            return 0f;
        }
        float val = (float)amount / (float)bar._creature.MaxHp * maxFgWidth;
        return Math.Max(val, (bar._creature.CurrentHp>0)?12f:0f);
    }

    [HarmonyPrefix]
    public static void Prefix(NHealthBar __instance)
    {
        NCreatureCollapseBar bar = NHealthBarField.collapseBar.Get(__instance);
        if (bar == null || bar._creature==null)
        {
            return;
        }
        if (bar._creature.CurrentHp <= 0)
        {
            bar._collapseForeground.Visible = false;
        }
    }

    [HarmonyPostfix]
    public static void Postfix(NHealthBar __instance)
    {
        NCreatureCollapseBar bar = NHealthBarField.collapseBar.Get(__instance);
        if (bar == null || bar._creature==null)
        {
            return;
        }
        if (bar._creature.HasPower<CollapsePower>())
        {
            int powerAmount = bar._creature.GetPowerAmount<CollapsePower>();
            if (powerAmount > 0)
            {
                bar._collapseForeground.Visible = true;
                if (bar.IsCollapseLethal(powerAmount))
                {
                    bar._collapseForeground.OffsetLeft = 0F;
                    bar._collapseForeground.OffsetRight = bar._hpForeground.OffsetRight;
                    bar._hpForeground.Visible = false;
                }
                else
                {
                    PropertyInfo field = AccessTools.Property(typeof(NHealthBar), "MaxFgWidth");
                    if (field == null)
                    {
                        return;
                    }
                    float maxFgWidth = (float)field.GetValue(__instance);
                    float num2 = GetFgWidth(bar, powerAmount, maxFgWidth) - maxFgWidth;
                    int patchMarginRight = ((NinePatchRect)bar._collapseForeground).PatchMarginRight;
                    bar._collapseForeground.OffsetRight = Math.Min(0f, num2 + (float)patchMarginRight);
                    bar._hpForeground.Visible = true;
                }
            }
            else
            {
                bar._collapseForeground.Visible = false;
            }
        }
        else
        {
            bar._collapseForeground.Visible = false;
        }
    }
}

