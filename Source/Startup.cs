using HarmonyLib;
using IsekaiLeveling.MobRanking;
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

    // The loot (weapons, rings, collars and chests) is carried in each god's fixedInventory,
    // so RimWorld drops it on death through vanilla paths that Multiplayer already syncs.
    // This patch only advances the quest chain, on the host only.
    static void OnPawnKilled(Pawn __instance)
    {
        if (__instance?.def == null || !Multiplayer.IsHost || Current.Game == null) return;
        string defName = __instance.def.defName;
        for (int i = 0; i < Count; i++)
        {
            if (defName != KindNames[i]) continue;
            Current.Game.GetComponent<GodChainComponent>()?.NotifyGodKilled(i);
            return;
        }
    }
}

