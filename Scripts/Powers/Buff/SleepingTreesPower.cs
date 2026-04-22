using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class SleepingTreesPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    CardModel lastPlayedCard = null;

    public LocString LastAttack
    {
        get
        {
            return new LocString("powers", base.Id.Entry + ".lastAttack");
        }
    }

    public LocString LastSkill
    {
        get
        {
            return new LocString("powers", base.Id.Entry + ".lastSkill");
        }
    }

    public LocString LastNull
    {
        get
        {
            return new LocString("powers", base.Id.Entry + ".lastNull");
        }
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if(cardPlay.Card.Owner.Creature == Owner && (cardPlay.Card.Type == CardType.Attack || cardPlay.Card.Type == CardType.Skill))
        {
            if(lastPlayedCard == null)
            {
                lastPlayedCard = cardPlay.Card;
            }
            else
            {
                if(lastPlayedCard.Type != cardPlay.Card.Type)
                {
                    Flash();
                    await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
                    lastPlayedCard = null;
                }
                else
                {
                    lastPlayedCard = cardPlay.Card;
                }
            }
            InvokeDisplayAmountChanged();
        }
    }

    public string GetExtraAmountText()
    {
        if(lastPlayedCard == null)
        {
            return LastNull.GetFormattedText();
        }
        else
        {
            if(lastPlayedCard.Type == CardType.Attack)
            {
                return LastAttack.GetFormattedText();
            }
            else if(lastPlayedCard.Type == CardType.Skill)
            {
                return LastSkill.GetFormattedText();
            }
            else
            {
                return LastNull.GetFormattedText();
            }
        }
    }

    public Color GetExtraAmountColor()
    {
        if(lastPlayedCard == null)
        {
            return new Color(255, 255, 255);
        }
        else
        {
            if(lastPlayedCard.Type == CardType.Attack)
            {
                return new Color(255, 99, 71);
            }
            else if(lastPlayedCard.Type == CardType.Skill)
            {
                return new Color(135, 206, 250);
            }
            else
            {
                return new Color(255, 255, 255);
            }
        }
    }
}