using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Cards.Skill;

namespace Typhon.Scripts.Powers;

public class ElegiacPrayerPower : AbstractTyphonTemporaryPower
{
    public override AbstractModel OriginModel => ModelDb.Card<ElegiacPrayer>();

    public override PowerModel InternallyAppliedPower => ModelDb.Power<DexterityPower>();

    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc => PowerCmd.Apply<DexterityPower>;
}