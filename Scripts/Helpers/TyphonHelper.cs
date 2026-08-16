using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Typhon.Scripts.Patches;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Helpers;

public class TyphonHelper
{
    private static List<PowerModel> paradigms = [
        ModelDb.Power<DequantizationPower>(),
        ModelDb.Power<SubstantialCollapsePower>(),
        ModelDb.Power<NonlinearMovementPower>(),
        ModelDb.Power<EmotionalEntityPower>(),
        ModelDb.Power<PansocialParadoxPower>(),
        ModelDb.Power<AbnormalAirpressurePower>(),
        ModelDb.Power<TriggeringInjuryPower>(),
        ModelDb.Power<ConvergentConsumptionPower>()
    ];

    public static List<PowerModel> GetUnappliedParadigms(Creature creature)
    {
        List<PowerModel> result = new List<PowerModel>();
        foreach (PowerModel paradigm in paradigms)
        {
            if (!creature.HasPower(paradigm.Id))
            {
                //paradigm.AssertMutable();
                result.Add(paradigm.ToMutable());
            }
        }
        return result;
    }

    public static void ApplyHuntToCard(CardModel cardModel, int val)
    {
        if (val > 0)
        {
            int huntNumber = HuntField.GetHuntNumber(cardModel)+val;
            HuntField.SetHuntNumber(cardModel,huntNumber);
            // if (cardModel.DynamicVars.ContainsKey(HuntVar.HuntDynamicName))
            // {
            //     cardModel.DynamicVars[HuntVar.HuntDynamicName].BaseValue += val;
            // }

            try{
                NCard.FindOnTable(cardModel)?.UpdateVisuals(cardModel.Pile.Type, CardPreviewMode.Normal);
            }
            catch
            {
                //wow
            }
        }
    }

    public static bool IsHuntCard(CardModel cardModel)
    {
        return HuntField.GetHuntNumber(cardModel)>0;
    }

    public static IHoverTip GenerateHuntTip(CardModel model)
    {
        int huntNum = HuntField.GetHuntNumber(model);
        if (huntNum > 0)
        {
            return TipHelper.Static(TipHelper.HUNT, new DynamicVar("Typhon_Hunt",huntNum));
        }
        return null;
    }

    //狩猎记录
    public static async Task Hunt(CardModel card, int huntCount)
    {
        ICombatState combatState = card.CombatState;
        AccessTools.Method(typeof(CombatHistory), "Add", [typeof(ICombatState),typeof(CombatHistoryEntry)])
        .Invoke(CombatManager.Instance.History,
        [
            combatState,
            new HuntEntry(card, huntCount, combatState.RoundNumber, combatState.CurrentSide, CombatManager.Instance.History, combatState.Players)
        ]);
    }
}