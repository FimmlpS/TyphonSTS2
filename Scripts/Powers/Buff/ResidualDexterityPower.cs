using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Cards.Skill;

namespace Typhon.Scripts.Powers;

public class ResidualDexterityPower : TemporaryDexterityPower
{
    public override AbstractModel OriginModel => ModelDb.Card<ResidualShadow>();
}