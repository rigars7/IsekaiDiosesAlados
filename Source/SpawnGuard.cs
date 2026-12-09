using System.Linq;
using HarmonyLib;
using IsekaiLeveling.Quests;
using RimWorld;
using RimWorld.Planet;
using RimworldMultiplayer.Api;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// Isekai spawns hunt creatures on Map.FinalizeInit through a static registry. If pawn
/// generation fails there, its QuestPart sets creatureSpawned=true anyway and the site
/// stays empty. This second pass calls the same public hook and then guarantees that at
/// least one of OUR gods is physically on the site map, using the same vanilla spawn path.
/// </summary>
[HarmonyPatch(typeof(Map), "FinalizeInit")]
public static class SpawnGuard
{
    static void Postfix(Map __instance)
    {
        if (!Multiplayer.IsHost || Current.Game == null || !(__instance.Parent is Site)) return;

        try { QuestPart_IsekaiWorldHunt.OnMapGenerated(__instance); }
        catch (System.Exception e) { Log.Warning("[Isekai Dioses Alados] Isekai spawn hook: " + e.Message); }

        foreach (Quest q in Current.Game.questManager.QuestsListForReading)
        {
            foreach (QuestPart part in q.PartsListForReading)
            {
                if (part is not QuestPart_IsekaiWorldHunt hunt || hunt.creatureKind == null) continue;
                string name = hunt.creatureKind.defName;
                if (!Startup.KindNames.Contains(name)) continue;

                if (__instance.mapPawns.AllPawnsSpawned.Any(p => p.def == hunt.creatureKind.race)) continue;

                try
                {
                    var req = new PawnGenerationRequest(
                        hunt.creatureKind, null, PawnGenerationContext.NonPlayer, __instance.Tile,
                        forceGenerateNewPawn: true, allowDowned: false, allowDead: false);
                    Pawn pawn = PawnGenerator.GeneratePawn(req);
                    if (pawn != null && GenSpawn.Spawn(pawn, __instance.Center, __instance, Rot4.Random) != null)
                        Log.Message("[Isekai Dioses Alados] Jefe " + name + " spawneado de respaldo en el sitio.");
                }
                catch (System.Exception e)
                {
                    Log.Warning("[Isekai Dioses Alados] No se pudo spawnear " + name + ": " + e);
                }
            }
        }
    }
}
