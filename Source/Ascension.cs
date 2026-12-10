using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// Difficulty that grows with every god you kill. Each god spawns carrying the
/// <c>IsekaiGod_Ascension</c> hediff at severity <c>1 + gods already killed</c>. Its stages
/// (Defs/Hediffs/GodAscension.xml) scale Mana Odyssey's own stats: spell potency, magic damage,
/// mana pool and regeneration, cast speed, cooldowns, mana cost and summon power.
///
/// Why a hediff: Mana Odyssey reads those stats through the normal RimWorld stat pipeline, so this
/// needs no patches on its spell code, survives its updates, and is visible on the god's health
/// tab. The kill count is plain state recorded on every peer (<see cref="GodChainComponent.KillCount"/>),
/// so the value is identical for all players in multiplayer.
/// </summary>
public static class Ascension
{
    public const string HediffName = "IsekaiGod_Ascension";

    /// <summary>Gods killed so far (0 to 10).</summary>
    public static int Kills => GodChainComponent.Instance?.KillCount ?? 0;

    /// <summary>Hediff severity for the current kill count. Never 0: RimWorld removes a hediff at 0.</summary>
    public static float CurrentSeverity => Math.Max(1, Math.Min(Startup.Count, 1 + Kills));

    public static void Apply(Pawn god)
    {
        HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName);
        if (def == null)
        {
            Log.WarningOnce("[Isekai Dioses Alados] HediffDef " + HediffName + " no encontrado; sin escalado de dificultad.", 91833021);
            return;
        }
        HediffSet set = god?.health?.hediffSet;
        if (set == null || set.HasHediff(def)) return;

        Hediff hediff = HediffMaker.MakeHediff(def, god);
        hediff.Severity = CurrentSeverity;
        god.health.AddHediff(hediff);
    }
}

/// <summary>Stamps the Ascension hediff on each god the first time it enters a map.</summary>
[HarmonyPatch(typeof(Pawn), nameof(Pawn.SpawnSetup))]
public static class Patch_GodAscensionOnSpawn
{
    static void Postfix(Pawn __instance, bool respawningAfterLoad)
    {
        if (respawningAfterLoad || Startup.IndexOfKind(__instance) < 0) return;
        Ascension.Apply(__instance);
    }
}
