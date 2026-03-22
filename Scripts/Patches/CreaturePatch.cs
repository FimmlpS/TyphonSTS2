using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Typhon.Scripts.Patches;

public class CreatureField
{
    public static SpireField<Creature,int> BlockTotalGained = new(()=>0);

    public static void SetBlockNumber(Creature creature, int val)
    {
        BlockTotalGained.Set(creature,val);
    }

    public static int GetBlockNumber(Creature creature)
    {
        return BlockTotalGained.Get(creature);
    }

    public static void AddBlockNumber(Creature creature, int val)
    {
        BlockTotalGained.Set(creature,BlockTotalGained.Get(creature)+val);
    }
}

[HarmonyPatch(typeof(Creature),nameof(Creature.GainBlockInternal))]
public class CreatureGainBlockPatch
{
    [HarmonyPostfix]
    public static void Postfix(Creature __instance, decimal amount)
    {
        CreatureField.AddBlockNumber(__instance,(int)amount);
    }
}