using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class EternalHunt : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5,ValueProp.Move),
        new RepeatVar(5),
        new HuntVar(3),
        new CardsVar(1)
    ];

    public EternalHunt() : base(2,CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy){}

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (cardPlay.Target != null)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(DynamicVars.Repeat.IntValue)
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
            .OnlyPlayAnimOnce()
            .Execute(choiceContext);
        }

        List<CardModel> cardsIn = (from c in PileType.Draw.GetPile(base.Owner).Cards
                                   orderby c.Rarity, c.Id
                                   select c).ToList();
        List<CardModel> list = (await CardSelectCmd.FromSimpleGrid(choiceContext, cardsIn, base.Owner, new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, base.DynamicVars.Cards.IntValue))).ToList();
        foreach (CardModel item in list)
        {
            CardPileAddResult? cardPileAddResult = await CardCmd.TransformTo<EternalHunt>(item);
            if (base.IsUpgraded && cardPileAddResult.HasValue)
            {
                CardCmd.Upgrade(cardPileAddResult.Value.cardAdded);
            }
        }
    }

    protected override void OnUpgrade()
    {
        //因为是卡牌自身的升级效果，因此需要
        TyphonHelper.ApplyHuntToCard(this,1);
    }
}