using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Cards.Power;

namespace Typhon.Scripts.Powers;

public class CadenceItPower : AbstractTyphonTemporaryPower
{
    public override PowerType Type => PowerType.Debuff;

    public override AbstractModel OriginModel => ModelDb.Card<Cadence>();

    public override PowerModel InternallyAppliedPower => ModelDb.Power<StrengthPower>();

    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc => 
        async (context, target, amount, dealer, cardSource, isFromPower) =>
        {
            await PowerCmd.Apply<StrengthPower>(context, target, -amount, dealer, cardSource);
        };
}