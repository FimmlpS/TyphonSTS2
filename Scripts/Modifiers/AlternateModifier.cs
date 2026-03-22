using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Modifiers;

public class AlternateModifier : LocalCostModifier
{
    public AlternateModifier(): base(1, LocalCostType.Relative, LocalCostModifierExpiration.EndOfCombat, false)
    {
        
    }
}