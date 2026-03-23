using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class DequantizationPower : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await OnTriggerOnce();
    }

    private async Task OnTriggerOnce()
    {
        await PowerCmd.Apply<FreeAttackPower>(Owner, 1m, Owner, null);
        await PowerCmd.Apply<FreeSkillPower>(Owner, 1m, Owner, null);
        await PowerCmd.Apply<FreePowerPower>(Owner, 1m, Owner, null);
    }  

    bool _deepered = false;

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        await OnTriggerOnce();
        await OnTriggerOnce();
    }
}