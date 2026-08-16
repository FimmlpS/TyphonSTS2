using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Pools;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Relics;

[Pool(typeof(TyphonRelicPool))]
public class FireInIce : AbstractTyphonRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<TraumaPower>()
    ];
    
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}