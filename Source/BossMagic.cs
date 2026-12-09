using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using ManaOdyssey;
using ManaOdyssey.Core;
using RimWorld;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// Gives the winged gods the full Light repertoire (including Prismatic Cage, Sunburst,
/// Sword of Heaven, Advent and the Elysium domain) and a much longer casting range.
/// All changes are keyed on Pawn.kindDef, so nothing else in the game is affected.
/// </summary>
public static class BossMagic
{
    internal static readonly string[] ExtraSpells =
    {
        "MO_Spell_Light_PrismaticCage",
        "MO_Spell_Light_Sunburst",
        "MO_Spell_Light_SwordOfHeaven",
        "MO_Spell_Light_Advent",
        "MO_Spell_Light_ManaDomain"
    };

    internal static int TierOf(Pawn p)
    {
        if (p?.kindDef == null) return -1;
        for (int i = 0; i < Startup.Count; i++)
            if (p.kindDef.defName == Startup.KindNames[i]) return i + 1;
        return -1;
    }
}

[HarmonyPatch(typeof(CompManaCore), "KnownSpells")]
public static class Patch_GodKnownSpells
{
    static void Postfix(CompManaCore __instance, ref IEnumerable<SpellDef> __result)
    {
        if (BossMagic.TierOf(__instance.parent as Pawn) < 0) return;
        var list = __result?.ToList() ?? new List<SpellDef>();
        foreach (string name in BossMagic.ExtraSpells)
        {
            var def = DefDatabase<SpellDef>.GetNamedSilentFail(name);
            if (def != null && !list.Contains(def)) list.Add(def);
        }
        __result = list;
    }
}

[HarmonyPatch(typeof(CompManaCore), "get_BattleSpells")]
public static class Patch_GodBattleSpells
{
    static void Postfix(CompManaCore __instance, ref List<SpellDef> __result)
    {
        if (BossMagic.TierOf(__instance.parent as Pawn) < 0) return;
        var list = __result ?? new List<SpellDef>();
        foreach (string name in BossMagic.ExtraSpells)
        {
            var def = DefDatabase<SpellDef>.GetNamedSilentFail(name);
            if (def != null && !list.Contains(def)) list.Add(def);
        }
        __result = list;
    }
}

[HarmonyPatch(typeof(SpellContext), "get_Range")]
public static class Patch_GodSpellRange
{
    static void Postfix(SpellContext __instance, ref float __result)
    {
        int tier = BossMagic.TierOf(__instance.caster);
        if (tier <= 0) return;
        // Long reach so they fight from a distance, growing with the chain tier.
        __result = __result * (1f + 0.5f * tier) + 6f * tier;
    }
}
