using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using Typhon.Scripts.Cards;

namespace Typhon.Scripts.Pools;

public class TyphonCardPool : CustomCardPoolModel
{
    public override string Title => "Typhon";

    public override string? BigEnergyIconPath => "res://Typhon/images/icon/energybg_typhon.png";

    public override string? TextEnergyIconPath => "res://Typhon/images/icon/energy_icon_typhon.png";

    public override Color DeckEntryCardColor => new(0.6f,0.6f,1f);

    public override Color ShaderColor => new(1f,1f,1f);

    public override bool IsColorless => false;

    public override Texture2D? CustomFrame(CustomCardModel card)
    {
        Texture2D t = PreloadManager.Cache.GetAsset<Texture2D>("res://Typhon/images/bg/cardBG.png");
        return t;
    }
}