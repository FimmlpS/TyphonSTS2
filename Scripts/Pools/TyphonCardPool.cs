using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using Typhon.Scripts.Cards;

namespace Typhon.Scripts.Pools;

public class TyphonCardPool : CustomCardPoolModel
{
    public override string Title => "Typhon";

    public override string EnergyColorName => "ironclad";

    public override Color DeckEntryCardColor => new(0.6f,0.6f,1f);

    public override Color ShaderColor => new(1f,1f,1f);

    public override bool IsColorless => false;

    public override Texture2D? CustomFrame(CustomCardModel card)
    {
        Texture2D t = PreloadManager.Cache.GetAsset<Texture2D>("res://Typhon/images/bg/cardBG.png");
        return t;
    }
}