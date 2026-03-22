using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Modifiers;

public class ContinueModifier : LocalCostModifier
{
    public ContinueModifier(): base(-1, LocalCostType.Relative, LocalCostModifierExpiration.EndOfCombat, false)
    {
        
    }
}