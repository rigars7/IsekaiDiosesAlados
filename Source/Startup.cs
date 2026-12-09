using HarmonyLib;
using IsekaiLeveling.MobRanking;
using RimWorld;
using RimworldMultiplayer.Api;
using Verse;

namespace IsekaiDiosesAlados;

[StaticConstructorOnStartup]
public static class Startup
{
    public const int Count = 10;
    public static readonly string[] KindNames =
    {
        "IsekaiGod_Kind_1", "IsekaiGod_Kind_2", "IsekaiGod_Kind_3", "IsekaiGod_Kind_4", "IsekaiGod_Kind_5",
        "IsekaiGod_Kind_6", "IsekaiGod_Kind_7", "IsekaiGod_Kind_8", "IsekaiGod_Kind_9", "IsekaiGod_Kind_10"
    };

    static Startup()
    {
        // Isekai derives a creature's rank from a C# table, not from XML. Register ours
        // so every god is treated as SSS/Nation and gets maximum-level Mana Odyssey magic.
        for (int i = 0; i < Count; i++)
        {
            var tier = i >= 7 ? MobRankTier.Nation : MobRankTier.SSS;
            AuthoredCreatureRanks.Register("IsekaiGod_Race_" + (i + 1), tier);
        }

        new Harmony("opencode.isekaidiosesalados").Patch(
            AccessTools.Method(typeof(Pawn), "Kill"),
            postfix: new HarmonyMethod(typeof(Startup), nameof(OnPawnKilled)));

        Log.Message("[Isekai Dioses Alados] 10 dioses registrados; cadena de quests instalada.");
    }

    // Loot is NOT put in fixedInventory: a big inventory can make PawnGenerator fail on a
    // quest site (the site ends up empty and the quest completes instantly). Instead the
    // host places the items next to the corpse with vanilla GenPlace, which MP syncs.
    static void OnPawnKilled(Pawn __instance)
    {
        if (__instance?.kindDef == null || !Multiplayer.IsHost || Current.Game == null) return;
        // A pawn's .def is its race ThingDef; the PawnKindDef is .kindDef. Comparing the
        // former against our kind names was why the chain never advanced.
        string defName = __instance.kindDef.defName;
        for (int i = 0; i < Count; i++)
        {
            if (defName != KindNames[i]) continue;
            Current.Game.GetComponent<GodChainComponent>()?.NotifyGodKilled(i);
            DropLoot(__instance, i);
            return;
        }
    }

    private static void DropLoot(Pawn pawn, int index)
    {
        Map map = pawn.Map;
        if (map == null || !pawn.Position.IsValid) return;
        int tier = index + 1;
        string[] items =
        {
            "IsekaiGodRelic_Melee_T" + tier,
            "IsekaiGodRelic_Ranged_T" + tier,
            "IsekaiGodRelic_Mage_T" + tier,
            "IsekaiGodRelic_Amulet_T" + tier
        };
        foreach (string defName in items)
        {
            var def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), pawn.Position, map, ThingPlaceMode.Near);
        }

        string chest = tier <= 3 ? "IsekaiDungeons_TreasureChestPlain"
                     : tier <= 6 ? "IsekaiDungeons_TreasureChestFine"
                     : tier <= 9 ? "IsekaiDungeons_TreasureChestGrand"
                                 : "IsekaiDungeons_TreasureChestMythic";
        var chestDef = DefDatabase<ThingDef>.GetNamedSilentFail(chest);
        if (chestDef != null)
        {
            int count = tier == Count ? 2 : 1;
            for (int n = 0; n < count; n++)
                GenPlace.TryPlaceThing(ThingMaker.MakeThing(chestDef), pawn.Position, map, ThingPlaceMode.Near);
        }
        Messages.Message("[Isekai Dioses Alados] " + GodChainComponent.Nombre(index) + " ha caído. Sus reliquias y cofres yacen junto al cadáver.", MessageTypeDefOf.PositiveEvent);
    }
}

