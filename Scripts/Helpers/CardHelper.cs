using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Modifiers;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Helpers;

public class CardHelper
{
    public static void CostCharged(CardModel card, CardModel lastPlayed)
    {
        if(card.Keywords.Contains(TyphonKeywords.Continue) && lastPlayed.Type == card.Type)
        {
            AddContinueToCard(card);
        }
        else
        {
            RemoveContinueFromCard(card);
        }

        if(card.Keywords.Contains(TyphonKeywords.Alternate) && lastPlayed.Type != card.Type)
        {
            AddAlternateToCard(card);
        }
        else
        {
            RemoveAlternateFromCard(card);
        }
    }

    private static void AddContinueToCard(CardModel card)
    {
        FieldInfo field = AccessTools.Field(typeof(CardEnergyCost), "_localModifiers");

        List<LocalCostModifier> modifiers = (List<LocalCostModifier>)field.GetValue(card.EnergyCost);
        if (modifiers != null)
        {
            if(modifiers.Find(m=>m is ContinueModifier) == null)
            {
                modifiers.Add(new ContinueModifier());
            }
            field.SetValue(card.EnergyCost, modifiers);
        }
    }

    private static void RemoveContinueFromCard(CardModel card)
    {
        FieldInfo field = AccessTools.Field(typeof(CardEnergyCost), "_localModifiers");

        List<LocalCostModifier> modifiers = (List<LocalCostModifier>)field.GetValue(card.EnergyCost);
        if (modifiers != null)
        {
            modifiers.RemoveAll(m=>m is ContinueModifier);
            field.SetValue(card.EnergyCost, modifiers);
        }
    }

        private static void AddAlternateToCard(CardModel card)
    {
        FieldInfo field = AccessTools.Field(typeof(CardEnergyCost), "_localModifiers");

        List<LocalCostModifier> modifiers = (List<LocalCostModifier>)field.GetValue(card.EnergyCost);
        if (modifiers != null)
        {
            if(modifiers.Find(m=>m is AlternateModifier) == null)
            {
                modifiers.Add(new AlternateModifier());
            }
            field.SetValue(card.EnergyCost, modifiers);
        }
    }

    private static void RemoveAlternateFromCard(CardModel card)
    {
        FieldInfo field = AccessTools.Field(typeof(CardEnergyCost), "_localModifiers");

        List<LocalCostModifier> modifiers = (List<LocalCostModifier>)field.GetValue(card.EnergyCost);
        if (modifiers != null)
        {
            modifiers.RemoveAll(m=>m is AlternateModifier);
            field.SetValue(card.EnergyCost, modifiers);
        }
    }

    public static bool CanApplyContinue(CardModel cardModel)
    {
        if(cardModel.Type != CardType.Attack && cardModel.Type != CardType.Skill && cardModel.Type != CardType.Power)
        {
            return false;
        }

        if(cardModel.Keywords.Contains(TyphonKeywords.Continue) || cardModel.Keywords.Contains(TyphonKeywords.Alternate))
        {
            return false;
        }

        if(cardModel.EnergyCost.Canonical < 0)
        {
            return false;
        }

        return true;
    }

    public static void ApplyContinueToCard(CardModel cardModel)
    {
        cardModel.AddKeyword(TyphonKeywords.Continue);
        try
        {
            CardModel lastCard = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == cardModel.Owner)?.CardPlay.Card;
            if (lastCard != null)
            {
                CostCharged(cardModel, lastCard);
            }
        }
        catch
        {
            //wow
        }
    }

    public static bool CanApplyAlternate(CardModel cardModel)
    {
        if(cardModel.Type != CardType.Attack && cardModel.Type != CardType.Skill && cardModel.Type != CardType.Power)
        {
            return false;
        }

        if(cardModel.Keywords.Contains(TyphonKeywords.Continue) || cardModel.Keywords.Contains(TyphonKeywords.Alternate))
        {
            return false;
        }

        if(cardModel.EnergyCost.Canonical < 0)
        {
            return false;
        }

        return true;
    }

    public static void ApplyAlternateToCard(CardModel cardModel)
    {
        cardModel.AddKeyword(TyphonKeywords.Alternate);
        try
        {
            CardModel lastCard = CombatManager.Instance.History.CardPlaysStarted.LastOrDefault((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == cardModel.Owner)?.CardPlay.Card;
            if (lastCard != null)
            {
                CostCharged(cardModel, lastCard);
            }
        }
        catch
        {
            //wow
        }
    }

    //是否正在反射
    public static bool IsAlternating(CardModel card)
    {
        return CardField.isAlternating.Get(card);
    }

    //判断是否可以追逐
    public static bool CanChase(CardModel card)
    {
        if(card.Owner!=null)
        {
            //且此牌正在消耗堆中
            if (PileType.Exhaust.GetPile(card.Owner).Cards.Contains(card))
            {
                return true;
            }
        }
        return false;
    }

    //那追逐罢
    public static async Task Chase(PlayerChoiceContext choiceContext, CardModel card)
    {
        await CardPileCmd.Add(card, PileType.Draw.GetPile(card.Owner), CardPilePosition.Top);
        ICombatState combatState = card.CombatState;
        AccessTools.Method(typeof(CombatHistory), "Add", [typeof(ICombatState),typeof(CombatHistoryEntry)])
        .Invoke(CombatManager.Instance.History,
        [
            combatState,
            new CardChasedEntry(card, combatState.RoundNumber, combatState.CurrentSide, CombatManager.Instance.History, combatState.Players)
        ]);
    }
}