using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Modifiers;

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
}