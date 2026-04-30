using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Random;

namespace Typhon.Scripts.Characters;

public partial class TyphonRestSiteCharacter : NRestSiteCharacter
{
    public bool cancelRight = false;

    public override void _Ready()
    {
        cancelRight = true;
        Node selectionReticle = GetNode("%SelectionReticle");
        if (selectionReticle != null)
        {
            NSelectionReticle script = Activator.CreateInstance<NSelectionReticle>();
            selectionReticle.SetScript(script.GetScript());
            //selectionReticle.AddChildSafely(script);
        }
        base._Ready();
        cancelRight = false;
        Node2D childSpineNode = GetChildren().OfType<Node2D>().FirstOrDefault(node => node.GetClass() == "SpineSprite");
        if(childSpineNode == null)
        {
            return;
        }
        MegaTrackEntry megaTrackEntry = new MegaSprite(childSpineNode).GetAnimationState().SetAnimation("Sit");
        megaTrackEntry?.SetTrackTime(megaTrackEntry.GetAnimationEnd() * Rng.Chaotic.NextFloat());

    }
}