using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class WineAndSixHoursPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<SlumberingEssence>();

    private class Data
    {
        public int hpLost;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        GetInternalData<Data>().hpLost = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner || !Owner.IsPlayer || delta>=0)
        {
            return;
        }
        int change = (int)Math.Abs(delta);
        GetInternalData<Data>().hpLost+=change;
        while (GetInternalData<Data>().hpLost >= 6)
        {
            GetInternalData<Data>().hpLost-=6;
            for(int i = 0; i < Amount; i++)
            {
                CardModel drawn = await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), Owner.Player);
                if(drawn!=null && ModelDb.Enchantment<SlumberingEssence>().CanEnchant(drawn))
                {
                    CardCmd.Enchant<SlumberingEssence>(drawn,1);
                }
            }
        }

        InvokeDisplayAmountChanged();
    }

    public string GetExtraAmountText()
    {
        return GetInternalData<Data>().hpLost.ToString();
    }

    public Color GetExtraAmountColor()
    {
        return new Color(255, 255, 255);
    }
    
}