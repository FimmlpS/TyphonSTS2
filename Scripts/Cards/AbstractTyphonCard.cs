
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Typhon.Scripts.Cards;

public abstract class AbstractTyphonCard : CustomCardModel
{
    public override string PortraitPath => $"res://Typhon/images/cards/{replaceID(Id.Entry.ToLowerInvariant())}.png";

    public string replaceID(string path)
    {
        return path.Replace("typhon-","");
    }

    public AbstractTyphonCard(int baseCost, CardType type, CardRarity rarity, TargetType target) 
    : base(baseCost,type,rarity,target,true,true)
    {
        
    }

    public AbstractTyphonCard(int baseCost, CardType type, CardRarity rarity, TargetType target, bool showInCardLibrary, bool autoAdd) 
    : base(baseCost,type,rarity,target,showInCardLibrary,autoAdd)
    {
        
    }
}