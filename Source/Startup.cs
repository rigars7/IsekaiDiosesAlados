using System;
using System.Collections.Generic;
using HarmonyLib;
using IsekaiLeveling.MobRanking;
using RimWorld;
using RimworldMultiplayer.Api;
using Verse;

namespace IsekaiDiosesAlados;

[StaticConstructorOnStartup]
public static class Startup
{
    public const string HarmonyId = "opencode.isekaidiosesalados";
    public const int Count = 10;

    // RimWorld rejects defNames that end in a digit, so numbers are spelled out.
    public static readonly string[] NumberWords =
    {
        "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten"
    };

    // IsekaiGod_Race_One .. IsekaiGod_Race_Ten (ThingDefs) and IsekaiGod_Kind_One .. _Ten (PawnKindDefs).
    public static readonly string[] RaceNames = BuildNames("IsekaiGod_Race_");
    public static readonly string[] KindNames = BuildNames("IsekaiGod_Kind_");

    private static readonly Dictionary<string, int> KindIndex = BuildIndex(KindNames);

    private static string[] BuildNames(string prefix)
    {
        var names = new string[Count];
        for (int i = 0; i < Count; i++) names[i] = prefix + NumberWords[i];
        return names;
    }

    private static Dictionary<string, int> BuildIndex(string[] names)
    {
        var map = new Dictionary<string, int>(names.Length);
        for (int i = 0; i < names.Length; i++) map[names[i]] = i;
        return map;
    }

    /// <summary>0-based position of a god in the chain, or -1 if the kind is not one of ours.</summary>
    public static int IndexOfKind(string kindDefName)
        => kindDefName != null && KindIndex.TryGetValue(kindDefName, out int i) ? i : -1;

    /// <summary>Same, for a pawn. A pawn's .def is its race; the PawnKindDef is .kindDef.</summary>
    public static int IndexOfKind(Pawn pawn)
        => pawn?.kindDef == null ? -1 : IndexOfKind(pawn.kindDef.defName);

    static Startup()
    {
        // Isekai derives a creature's rank from a C# table, not from XML. Register ours
        // so every god is treated as SSS/Nation and gets maximum-level Mana Odyssey magic.
        for (int i = 0; i < Count; i++)
        {
            var tier = i >= 7 ? MobRankTier.Nation : MobRankTier.SSS;
            AuthoredCreatureRanks.Register(RaceNames[i], tier);
        }

        ApplyPatches();
        GodLoot.RegisterIsekaiDrops();

        Log.Message("[Isekai Dioses Alados] " + Count + " dioses registrados; cadena de quests instalada.");
    }

    // The [HarmonyPatch] classes (BossMagic, SpawnGuard, ChainInstaller, Ascension) do nothing until
    // they are applied; without this they were never active. Each class is applied on its own so a
    // single broken target (for example after a Mana Odyssey update) is logged instead of taking
    // every other patch down with it.
    private static void ApplyPatches()
    {
        var harmony = new Harmony(HarmonyId);

        foreach (Type type in typeof(Startup).Assembly.GetTypes())
        {
            if (!type.IsDefined(typeof(HarmonyPatch), false)) continue;
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e) { Log.Error("[Isekai Dioses Alados] Parche " + type.Name + " falló: " + e); }
        }

        try
        {
            harmony.Patch(
                AccessTools.Method(typeof(Pawn), "Kill"),
                prefix: new HarmonyMethod(typeof(Startup), nameof(BeforeKill)),
                postfix: new HarmonyMethod(typeof(Startup), nameof(OnPawnKilled)));
        }
        catch (Exception e) { Log.Error("[Isekai Dioses Alados] Parche de Pawn.Kill falló: " + e); }
    }

    // After Pawn.Kill the pawn has been despawned, so Pawn.Map is null. Remember where the god
    // stood before it dies (the same trick Isekai Creatures uses for its own weapon drops).
    internal readonly struct DeathSite
    {
        public readonly Map Map;
        public readonly IntVec3 Pos;
        public DeathSite(Map map, IntVec3 pos) { Map = map; Pos = pos; }
    }

    static void BeforeKill(Pawn __instance, out DeathSite __state)
    {
        __state = default;
        if (IndexOfKind(__instance) < 0 || !__instance.Spawned) return;
        __state = new DeathSite(__instance.Map, __instance.Position);
    }

    static void OnPawnKilled(Pawn __instance, DeathSite __state)
    {
        if (__instance == null || !__instance.Dead || Current.Game == null) return;
        int index = IndexOfKind(__instance);
        if (index < 0) return;

        // Recording the kill is plain state that every peer computes identically, because the
        // Ascension difficulty is derived from it. Only creating loot/quests is host-only.
        GodChainComponent.Instance?.NotifyGodKilled(index);

        if (!Multiplayer.IsHost) return;
        Map map = __state.Map ?? __instance.MapHeld;
        IntVec3 pos = __state.Map != null ? __state.Pos : __instance.PositionHeld;
        GodLoot.Drop(map, pos, index);
    }
}
