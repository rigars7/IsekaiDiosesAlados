using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using IsekaiCreatures;
using IsekaiCreatures.Quests;
using RimWorld;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// What a fallen god leaves behind. Three layers, all anchored to Isekai Creatures:
///   1. The god's own relics (melee, ranged, ring, amulet) for its tier.
///   2. A bundle from Isekai Creatures' own quest loot table (<see cref="IsekaiQuestNarrative.GenerateLoot"/>):
///      mana cores, reinforcement cores, star fragments, spacer components... The rank string grows
///      with the chain (S, SS, SSS, Nation), so later gods pay out like higher-rank Isekai bosses.
///   3. Isekai Dungeons treasure chests, bigger with the tier.
/// On top of that the gods are registered in Isekai Creatures' weapon-drop table (see
/// <see cref="RegisterIsekaiDrops"/>), so they can also drop its legendary weapon with its own letter.
/// </summary>
public static class GodLoot
{
    // Isekai Creatures' legendary Archangel weapon, the drop that matches these gods' race.
    private const string LegendaryWeapon = "IsekaiWeapon_ArchangelsWrath";

    // Isekai Creatures' loot table is keyed by quest rank. Gods 1-3 pay as S, 4-6 as SS,
    // 7-9 as SSS and the Supreme God as Nation (twice).
    private static string RankFor(int index)
        => index < 3 ? "S" : index < 6 ? "SS" : index < 9 ? "SSS" : "Nation";

    private static string ChestFor(int index)
        => index < 3 ? "IsekaiDungeons_TreasureChestPlain"
         : index < 6 ? "IsekaiDungeons_TreasureChestFine"
         : index < 9 ? "IsekaiDungeons_TreasureChestGrand"
                     : "IsekaiDungeons_TreasureChestMythic";

    /// <summary>Host only. Loot is placed with vanilla GenPlace, which MP already syncs.</summary>
    public static void Drop(Map map, IntVec3 pos, int index)
    {
        if (map == null || !pos.IsValid)
        {
            Log.Warning("[Isekai Dioses Alados] " + GodChainComponent.Nombre(index) + " murió sin posición válida: no se pudo soltar el botín.");
            return;
        }

        DropRelics(map, pos, index);
        DropIsekaiBundle(map, pos, index);
        DropChests(map, pos, index);

        Messages.Message("[Isekai Dioses Alados] Reliquias, botín de Isekai y cofres de " + GodChainComponent.Nombre(index)
            + " yacen donde cayó.", new TargetInfo(pos, map), MessageTypeDefOf.PositiveEvent);
    }

    private static void DropRelics(Map map, IntVec3 pos, int index)
    {
        string word = Startup.NumberWords[index];
        string[] relics =
        {
            "IsekaiGodRelic_Melee_Tier" + word,
            "IsekaiGodRelic_Ranged_Tier" + word,
            "IsekaiGodRelic_Mage_Tier" + word,
            "IsekaiGodRelic_Amulet_Tier" + word
        };
        foreach (string defName in relics) Place(defName, 1, map, pos);
    }

    private static void DropIsekaiBundle(Map map, IntVec3 pos, int index)
    {
        int bundles = index == Startup.Count - 1 ? 2 : 1;
        for (int n = 0; n < bundles; n++)
        {
            List<Thing> loot = null;
            try { loot = IsekaiQuestNarrative.GenerateLoot(RankFor(index)); }
            catch (Exception e) { Log.Warning("[Isekai Dioses Alados] GenerateLoot(" + RankFor(index) + ") falló: " + e.Message); }
            if (loot == null) continue;

            foreach (Thing thing in loot)
                if (thing != null && !GenPlace.TryPlaceThing(thing, pos, map, ThingPlaceMode.Near))
                    thing.Destroy();   // nowhere to put it: do not leak an unspawned Thing
        }
    }

    private static void DropChests(Map map, IntVec3 pos, int index)
        => Place(ChestFor(index), index == Startup.Count - 1 ? 2 : 1, map, pos);

    private static void Place(string defName, int copies, Map map, IntVec3 pos)
    {
        ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
        if (def == null)
        {
            Log.Warning("[Isekai Dioses Alados] ThingDef no encontrado: " + defName);
            return;
        }
        for (int i = 0; i < copies; i++)
        {
            Thing thing = ThingMaker.MakeThing(def);
            if (!GenPlace.TryPlaceThing(thing, pos, map, ThingPlaceMode.Near)) thing.Destroy();
        }
    }

    /// <summary>
    /// Isekai Creatures rolls a legendary weapon on kill from <c>IsekaiWeaponDrops.Table</c>, keyed by
    /// the creature's race defName. Our races are new, so they are not in it. Add them: a rising chance
    /// per god, guaranteed for the Supreme God. Reflection keeps this independent of the entry type's
    /// visibility and fails soft (just a log line) if a future Isekai Creatures changes the table.
    /// </summary>
    internal static void RegisterIsekaiDrops()
    {
        try
        {
            FieldInfo field = typeof(IsekaiWeaponDrops).GetField("Table", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            IDictionary table = field?.GetValue(null) as IDictionary;
            if (table == null)
            {
                Log.Warning("[Isekai Dioses Alados] IsekaiWeaponDrops.Table no disponible; los dioses no soltarán el arma legendaria de Isekai.");
                return;
            }

            Type entryType = field.FieldType.GetGenericArguments()[1];
            for (int i = 0; i < Startup.Count; i++)
            {
                float chance = i == Startup.Count - 1 ? 1f : 0.15f + 0.07f * i;   // 15% ... 71%, then 100%
                table[Startup.RaceNames[i]] = Activator.CreateInstance(entryType, LegendaryWeapon, chance);
            }
        }
        catch (Exception e)
        {
            Log.Warning("[Isekai Dioses Alados] No se pudo registrar el drop legendario en Isekai Creatures: " + e.Message);
        }
    }
}
