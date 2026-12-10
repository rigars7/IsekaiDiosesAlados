using System;
using System.Collections.Generic;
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
/// Magic *strength* scaling by gods killed lives in Ascension.cs / GodAscension.xml.
/// </summary>
public static class BossMagic
{
    internal static readonly string[] ExtraSpellNames =
    {
        "MO_Spell_Light_PrismaticCage",
        "MO_Spell_Light_Sunburst",
        "MO_Spell_Light_SwordOfHeaven",
        "MO_Spell_Light_Advent",
        "MO_Spell_Light_ManaDomain"
    };

    private static List<SpellDef> extraSpells;

    /// <summary>Resolved once, on first use (defs are loaded by then), instead of a lookup per call.</summary>
    internal static List<SpellDef> ExtraSpells
    {
        get
        {
            if (extraSpells != null) return extraSpells;
            var resolved = new List<SpellDef>();
            foreach (string name in ExtraSpellNames)
            {
                SpellDef def = DefDatabase<SpellDef>.GetNamedSilentFail(name);
                if (def != null) resolved.Add(def);
                else Log.Warning("[Isekai Dioses Alados] Hechizo no encontrado: " + name);
            }
            return extraSpells = resolved;
        }
    }

    /// <summary>1-based tier of a god, or -1 for any other pawn.</summary>
    internal static int TierOf(Pawn p)
    {
        int index = Startup.IndexOfKind(p);
        return index < 0 ? -1 : index + 1;
    }

    /// <summary>The caller's list plus our spells, as a new list. Never mutates the core's own list.</summary>
    internal static List<SpellDef> WithExtras(IEnumerable<SpellDef> original)
    {
        var list = original == null ? new List<SpellDef>() : new List<SpellDef>(original);
        foreach (SpellDef def in ExtraSpells)
            if (!list.Contains(def)) list.Add(def);
        return list;
    }
}

[HarmonyPatch(typeof(CompManaCore), "KnownSpells")]
public static class Patch_GodKnownSpells
{
    static void Postfix(CompManaCore __instance, ref IEnumerable<SpellDef> __result)
    {
        if (BossMagic.TierOf(__instance.parent as Pawn) < 0) return;
        __result = BossMagic.WithExtras(__result);
    }
}

[HarmonyPatch(typeof(CompManaCore), "get_BattleSpells")]
public static class Patch_GodBattleSpells
{
    static void Postfix(CompManaCore __instance, ref List<SpellDef> __result)
    {
        if (BossMagic.TierOf(__instance.parent as Pawn) < 0) return;
        __result = BossMagic.WithExtras(__result);
    }
}

[HarmonyPatch(typeof(SpellContext), "get_Range")]
public static class Patch_GodSpellRange
{
    // Hard ceiling so late gods cannot snipe across a whole 250-cell map.
    private const float MaxRange = 80f;

    static void Postfix(SpellContext __instance, ref float __result)
    {
        int tier = BossMagic.TierOf(__instance.caster);
        if (tier <= 0) return;
        // Long reach so they fight from a distance, growing with the chain tier.
        __result = Math.Min(MaxRange, __result * (1f + 0.25f * tier) + 3f * tier);
    }
}
