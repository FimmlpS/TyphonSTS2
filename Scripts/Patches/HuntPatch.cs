using System.Reflection;
using System.Reflection.Emit;
using BaseLib.Extensions;
using BaseLib.Utils;
using BaseLib.Utils.Patching;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using Typhon.Scripts.Cards.Attack;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Patches;

public class HuntField
{
    
    public static readonly SpireField<CardModel, int> HuntNumber = new (()=>0);

    public static readonly SpireField<CardModel, bool> SharpAsTooth = new (()=>false);

    public static void SetHuntNumber(CardModel cardModel, int val)
    {
        HuntNumber.Set(cardModel,val);
    }

    public static int GetHuntNumber(CardModel cardModel)
    {
        return HuntNumber.Get(cardModel);
    }
}

public class HuntDescriptionPatch
{
    public static void ApplyPatch(Harmony harmony)
    {
        Type cardModel = typeof(CardModel);
        
        Type descriptionPreviewType = cardModel.GetNestedType("DescriptionPreviewType",BindingFlags.NonPublic);

        if(descriptionPreviewType == null || !descriptionPreviewType.IsEnum)
        {
            return;
        }

        MethodInfo gdfp = cardModel.GetMethod(
            "GetDescriptionForPile",
            BindingFlags.NonPublic | BindingFlags.Instance,
            null,
            new[]{typeof(PileType), descriptionPreviewType, typeof(Creature)},
            null
        );

        if (gdfp != null)
        {
            harmony.Patch(
                original: gdfp,
                postfix: new HarmonyMethod(typeof(HuntDescriptionPatch).GetMethod("Postfix", BindingFlags.Static | BindingFlags.Public))
            );
        }

    }

    public static void Postfix(ref string __result, CardModel __instance)
    {
        int huntNum = HuntField.GetHuntNumber(__instance);

        if (huntNum > 0)
        {
            LocString locString = new LocString("static_hover_tips",TipHelper.HUNT+".extraText");
            locString.Add(HuntVar.HuntDynamicName, huntNum);
            __result = (locString.GetFormattedText() ?? "") + "\n" + __result;
        }
    }
}

[HarmonyPatch(typeof(AbstractModel), "MutableClone")]
public class HuntClonePatch
{
    [HarmonyPostfix]
    public static void Postfix(ref AbstractModel __result, AbstractModel __instance)
    {
        if (__result is CardModel res && __instance is CardModel sor)
        {
            if(sor.DynamicVars.ContainsKey(HuntVar.HuntDynamicName) && sor.GetDynamicVar(HuntVar.HuntDynamicName) is HuntVar huntVar && huntVar.setNumber)
            {
                HuntField.SetHuntNumber(res, HuntField.GetHuntNumber(sor));
            }
        }
    }
}

[HarmonyPatch]
public class HuntTipPatch
{
    [HarmonyTargetMethod]
    public static MethodBase TargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.HoverTips));
    }
    
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        // 替换返回值：合并原有提示和新生成的提示
        __result = TipHelper.JoinTips(__result, TyphonHelper.GenerateHuntTip(__instance));
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDrawn), MethodType.Async)]
public class HuntDrawnPatch
{
    // [HarmonyPostfix]
    // public static void Postfix(ICombatState combatState, PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw, ref Task __result)
    // {
    //     __result = Done(card,choiceContext);
    // }

    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> AfterDrawn(ILGenerator generator, IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        return AsyncMethodCall.Create(generator, instructions, original, AccessTools.Method(typeof(HuntDrawnPatch),nameof(BeforeDrawn)),beforeState:original);
    }

    public static async Task BeforeDrawn(PlayerChoiceContext choiceContext, CardModel card)
    {
        await Done(card, choiceContext);
    }

    public static async Task Done(CardModel __instance, PlayerChoiceContext? context, int triggerAmt = -1)
    {
        try
        {
            int huntNum = HuntField.GetHuntNumber(__instance);
            if (triggerAmt > 0)
            {
                huntNum = triggerAmt;
            }

            if (huntNum > 0 && __instance.Owner != null)
            {
                List<Creature> aimTargets = [];
                if (HuntField.SharpAsTooth.Get(__instance))
                {
                    aimTargets.AddRange(__instance.Owner.Creature.CombatState.HittableEnemies);
                }
                else
                {
                    Creature creature = __instance.Owner.RunState.Rng.CombatTargets.NextItem(__instance.Owner.Creature.CombatState.HittableEnemies);
                    if (creature != null)
                        aimTargets.Add(creature);
                }
                
                foreach (Creature creature in aimTargets)
                {
                    TyphonHelper.Hunt(__instance, huntNum);
                    PowerModel weak = creature.GetPower<WeakPower>();
                    if (context == null)
                    {
                        context = new ThrowingPlayerChoiceContext();   
                    }
                    if (weak == null)
                    {
                        await PowerCmd.Apply<WeakPower>(context, [creature], huntNum, __instance.Owner.Creature, __instance, false);  
                    }
                    else
                    {
                        await PowerCmd.Apply<TraumaPower>(context, [creature], huntNum, __instance.Owner.Creature, __instance, false);  
                    }
                    MortalEyePower mortalEyePower = __instance.Owner.Creature.GetPower<MortalEyePower>();
                    if (mortalEyePower != null)
                    {
                        await mortalEyePower.OnTrigger(creature, context);
                    }
                }
            }
        }
        catch(Exception e)
        {
            //wow! 你再给我不一致试试？
        }
    }
}