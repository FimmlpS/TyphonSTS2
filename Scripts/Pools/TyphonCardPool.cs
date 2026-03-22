using BaseLib.Abstracts;
using Godot;

namespace Typhon.Scripts.Pools;

public class TyphonCardPool : CustomCardPoolModel
{
    public override string Title => "Typhon";

    public override string EnergyColorName => "ironclad";

    public override Color DeckEntryCardColor => new(0.6f,0.6f,1f);

    public override bool IsColorless => false;
}