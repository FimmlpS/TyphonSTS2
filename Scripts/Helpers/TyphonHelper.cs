using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Helpers;

public class TyphonHelper
{

    public static void ApplyHuntToCard(CardModel cardModel, int val)
    {
        if (val > 0)
        {
            int huntNumber = HuntField.GetHuntNumber(cardModel)+val;
            HuntField.SetHuntNumber(cardModel,huntNumber);
            // DynamicVar h = cardModel.DynamicVars[HuntVar.HuntDynamicName];
            // h?.UpgradeValueBy(val);
            try{
                NCard.FindOnTable(cardModel)?.UpdateVisuals(cardModel.Pile.Type, CardPreviewMode.Normal);
            }
            catch
            {
                //wow
            }
        }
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
}