using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Typhon.Scripts.Pools;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Potions;

[Pool(typeof(TyphonPotionPool))]
public class DarkSnowPotion : AbstractTyphonPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override TargetType TargetType => TargetType.AnyPlayer;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<CollapsePower>("CollapsePower",16)
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target == null)
        {
            return;
        }
        NCombatRoom.Instance?.PlaySplashVfx(target, new Color(Colors.Black));
        await PowerCmd.Apply<CollapsePower>(choiceContext,target,DynamicVars["CollapsePower"].BaseValue,Owner.Creature,null);
        CollapsePower cp = target.GetPower<CollapsePower>();
        if (cp?.DeeperCurrent()??false)
        {
            await cp.ApplyParadigm(choiceContext,2);
        }
    }
}