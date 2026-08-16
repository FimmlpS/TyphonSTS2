using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class EternalHunt : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5,ValueProp.Move),
        new RepeatVar(5),
        new HuntVar(2),
        new CardsVar(1)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Chase,
        CardKeyword.Exhaust
    ];

    public EternalHunt() : base(2,CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy){}

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null)
        {
            await CreatureCmd.TriggerAnim(Owner.Creature,"Attack",0.1f);

            Func<Creature, Node2D?> hitVfx = ((Creature t) =>
            {
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(Owner.Creature);
                if (nCreature == null)
                {
                    return null;
                }
                NCreature nCreature2 = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
                if (nCreature2 == null)
                {
                    return null;
                }
                float randomX = (float)Random.Shared.NextDouble() * 20F - 10F;
                return NShivThrowVfx.Create(nCreature.VfxSpawnPosition, nCreature2.VfxSpawnPosition + new Vector2(randomX,-800f), Colors.Purple);
            });
            
            for(int i = 0; i < 5; i++)
            {
                cardPlay.Target.GetVfxContainer()?.AddChildSafely(hitVfx(cardPlay.Target));
                await Cmd.Wait(0.07f);
            }
            
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(DynamicVars.Repeat.IntValue)
            .WithHitVfxNode((Creature t) =>
            {
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(Owner.Creature);
                if (nCreature == null)
                {
                    return null;
                }
                NCreature nCreature2 = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
                if (nCreature2 == null)
                {
                    return null;
                }
                float randomX = (float)Random.Shared.NextDouble() * 20F - 10F;
                return NShivThrowVfx.Create(nCreature2.VfxSpawnPosition + new Vector2(randomX,-800f), nCreature2.VfxSpawnPosition, Colors.Purple);
            })
            .WithNoAttackerAnim()
            .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        //因为是卡牌自身的升级效果，因此需要
        TyphonHelper.ApplyHuntToCard(this,1);
    }



    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature))
        {
            return;
        }
        if (!CardHelper.CanChase(this))
        {
            return;
        }
        await CardHelper.Chase(choiceContext, this);
    }
}

//永恒狩猎卡图配置
[HarmonyPatch(typeof(NCard),"UpdatePortrait")]
public static class EHUpdatePortraitPatch
{
    [HarmonyPrefix]
    public static bool Prefix(NCard __instance)
    {
        if(__instance.Model is EternalHunt)
        {
            Texture2D portrait = __instance.Model.Portrait;
            string AncientTextBgPath = ImageHelper.GetImagePath("atlases/compressed_atlas.sprites/ancient_text_bg_" + CardType.Attack.ToString().ToLowerInvariant() + ".png.tres");
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientBorder").GetValue(__instance)).Texture = __instance.Model.AncientBorder;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientTextBg").GetValue(__instance)).Texture = ResourceLoader.Load<Texture2D>(AncientTextBgPath, null, ResourceLoader.CacheMode.Reuse);
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientPortrait").GetValue(__instance)).Texture = portrait;

            Material _canvasGroupMaskMaterial = (Material)AccessTools.Field(typeof(NCard),"_canvasGroupMaskMaterial").GetValue(__instance);
            if (_canvasGroupMaskMaterial == null)
            {
                _canvasGroupMaskMaterial = PreloadManager.Cache.GetMaterial("res://scenes/cards/card_canvas_group_mask_material.tres");
                AccessTools.Field(typeof(NCard),"_canvasGroupMaskMaterial").SetValue(__instance,_canvasGroupMaskMaterial);
            }
            ((CanvasGroup)AccessTools.Field(typeof(NCard),"_portraitCanvasGroup").GetValue(__instance)).Material = _canvasGroupMaskMaterial;
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(NCard),"ReloadOverlay")]
public static class EHReloadOverlayPatch
{
    private static readonly string EHBannerPath = "res://Typhon/images/bg/typhon_ancient_border2.png";

    [HarmonyPrefix]
    public static void Postfix(NCard __instance)
    {
        if(__instance.Model is EternalHunt)
        {
            ((TextureRect)AccessTools.Field(typeof(NCard),"_portraitBorder").GetValue(__instance)).Visible = false;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_portrait").GetValue(__instance)).Visible = false;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_frame").GetValue(__instance)).Visible = false;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_banner").GetValue(__instance)).Texture = ResourceLoader.Load<Texture2D>(EHBannerPath, null, ResourceLoader.CacheMode.Reuse);
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientBorderGlassOverlay").GetValue(__instance)).Visible = true;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientBorder").GetValue(__instance)).Visible = true;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientTextBg").GetValue(__instance)).Visible = true;
            ((TextureRect)AccessTools.Field(typeof(NCard),"_ancientPortrait").GetValue(__instance)).Visible = true;
            //((Control)AccessTools.Field(typeof(NCard),"_ancientBanner").GetValue(__instance)).Visible = true;
        }
    }
}

