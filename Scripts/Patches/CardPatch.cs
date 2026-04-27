using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Patches;

public class CardField
{
    public static SpireField<CardModel, bool> isAlternating = new (()=>false);
}

//追逐初始消耗
[HarmonyPatch(typeof(Player),nameof(Player.PopulateCombatState))]
public class ChaseExhaustPatch
{
    [HarmonyPostfix]
    public static void Postfix(Player __instance, Rng rng, CombatState state)
    {
        CardPile pile = PileType.Draw.GetPile(__instance);
        CardPile exhaustPile = PileType.Exhaust.GetPile(__instance);
        List<CardModel> list = pile.Cards.Where((CardModel c) => c.Keywords.Contains(TyphonKeywords.Chase)).ToList();
        foreach (CardModel item in list)
        {
            pile.RemoveInternal(item);
            exhaustPile.AddInternal(item);
        }
    }
}

//等BaseLib.Hook.Modifier更新后remake
//连射&反射（耗能）
[HarmonyPatch(typeof(CombatHistory),nameof(CombatHistory.CardPlayStarted))]
public class CardPlayedPatch
{

    [HarmonyPostfix]
    public static void Postfix(CombatHistory __instance, CombatState combatState, CardPlay cardPlay)
    {
        if(__instance == CombatManager.Instance.History)
        {
            foreach(AbstractModel abstractModel in combatState.IterateHookListeners())
            {
                if(abstractModel is CardModel)
                {
                    CardModel card = (CardModel)abstractModel;
                    if(card.Owner == cardPlay.Card.Owner)
                    {
                        CardHelper.CostCharged(card, cardPlay.Card);
                    }
                }
            }
        }
    }
}

// [HarmonyPatch(typeof(Hook),nameof(Hook.ModifyEnergyCostInCombat))]
// public class CostModifyPatch
// {
//     [HarmonyPostfix]
//     public static void Postfix(ref decimal __result, CombatState combatState, CardModel card, decimal originalCost)
//     {
//         if (card.Owner!=null)
//         {
//             if (card.Keywords.Contains(TyphonKeywords.Continue))
//             {
//                 CardPlayStartedEntry cardPlayStartedEntry = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card != card);
//                 if(cardPlayStartedEntry!=null && cardPlayStartedEntry.CardPlay.Card.Type == card.Type)
//                 {
//                     __result--;
//                 }
//             }
//             else if (card.Keywords.Contains(TyphonKeywords.Alternate))
//             {
//                 CardPlayStartedEntry cardPlayStartedEntry = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card != card);
//                 if(cardPlayStartedEntry!=null && cardPlayStartedEntry.CardPlay.Card.Type != card.Type)
//                 {
//                     __result++;
//                 }
//             }
//         }
//     }
// }

//连射（消耗）
[HarmonyPatch(typeof(Hook),nameof(Hook.ModifyCardPlayResultPileTypeAndPosition))]
public class PileResultModifyPatch
{
    [HarmonyPrefix]
    public static bool Prefix(out IEnumerable<AbstractModel> modifiers, ref IEnumerable<AbstractModel> __state)
    {
        modifiers = null;
        __state = modifiers;
        return true;
    }

    [HarmonyPostfix]
    public static void Postfix(ref (PileType,CardPilePosition) __result, CombatState combatState, CardModel card, bool isAutoPlay, ResourceInfo resources, PileType pileType, CardPilePosition position, out IEnumerable<AbstractModel> modifiers,  ref IEnumerable<AbstractModel> __state)
    {
        modifiers = __state ?? Enumerable.Empty<AbstractModel>();

        if (card.Owner!=null&&card.Keywords.Contains(TyphonKeywords.Continue))
        {
            CardPlayStartedEntry cardPlayStartedEntry = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card != card);
            if(cardPlayStartedEntry!=null && cardPlayStartedEntry.CardPlay.Card.Type == card.Type)
            {
                __result.Item1 = PileType.Exhaust;
            }
        }
    }
}

//反射（额外打出）
[HarmonyPatch(typeof(Hook),nameof(Hook.ModifyCardPlayCount))]
public class PlayCountModifyPatch
{
    [HarmonyPrefix]
    public static bool Prefix(out List<AbstractModel> modifyingModels, ref List<AbstractModel> __state)
    {
        modifyingModels = null;
        __state = modifyingModels;
        return true;
    }

    [HarmonyPostfix]
    public static void Postfix(ref int __result, CombatState combatState, CardModel card, int playCount, Creature? target, out List<AbstractModel> modifyingModels, ref List<AbstractModel> __state)
    {
        modifyingModels = __state ?? new List<AbstractModel>();
        CardField.isAlternating.Set(card,false);
        if (card.Owner != null)
        {
            bool extra = false;
            //todo
            if(card.Keywords.Contains(TyphonKeywords.Continue) && card.Owner.Creature.HasPower<IntangiblePower>())
            {
                CardPlayStartedEntry cardPlayStartedEntry = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card != card);
                if(cardPlayStartedEntry!=null && cardPlayStartedEntry.CardPlay.Card.Type == card.Type)
                {
                    extra = true;
                }
            }
            else if (card.Keywords.Contains(TyphonKeywords.Alternate))
            {
                CardPlayStartedEntry cardPlayStartedEntry = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card != card);
                if(cardPlayStartedEntry!=null && cardPlayStartedEntry.CardPlay.Card.Type != card.Type)
                {
                    extra = true;
                }
            }
            if (extra)
            {
                int extraAmount = 1;
                AlternateMorePower power = card.Owner.Creature.GetPower<AlternateMorePower>();
                if(power != null)
                {
                    int amount = power.Amount;
                    if (amount > 0)
                    {
                        power.ReadyToReduce(amount);
                        extraAmount += amount;
                        modifyingModels.Add(power);
                    }
                }

                CardField.isAlternating.Set(card,true);
                __result+=extraAmount;
            }
        }
    }
}