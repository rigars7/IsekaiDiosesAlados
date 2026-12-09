using System;
using System.Collections.Generic;
using System.Linq;
using IsekaiLeveling.Quests;
using RimWorld;
using RimworldMultiplayer.Api;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// Host-side quest chain. Offers the first winged god from day one with no expiry, so the
/// player can accept it whenever ready. After each god is killed, the next offer appears
/// seven days later with a fortnight to accept. Everything is created through Isekai's
/// own hunt-quest worker: the resulting site and pawns use vanilla paths that MP syncs.
/// </summary>
public class GodChainComponent : GameComponent
{
    private const int DayTicks = 60000;
    private const int RepeatDays = 7;
    private const int AcceptDays = 14;

    private bool started;
    private int nextIndex;
    private int nextTick = -1;
    private string currentQuestName;
    private List<bool> killed = Enumerable.Repeat(false, Startup.Count).ToList();

    public GodChainComponent(Game game) : base() { }

    public override void GameComponentTick()
    {
        if (!Multiplayer.IsHost || Current.Game == null) return;
        int now = Find.TickManager.TicksGame;
        if (!started)
        {
            started = true;
            nextTick = now;                       // first offer on day one
        }
        // A save created with an older build can have "started" but no quest and no timer.
        // Offer again instead of leaving the player without any mission.
        if (started && nextTick < 0 && nextIndex < Startup.Count &&
            !killed[nextIndex] && string.IsNullOrEmpty(currentQuestName))
            nextTick = now;
        // If a quest ended on its own (expired, failed, or an empty site auto-completing)
        // without our kill hook ever firing, still move the chain forward.
        if (nextTick < 0 && nextIndex < Startup.Count && !string.IsNullOrEmpty(currentQuestName) && !killed[nextIndex])
        {
            Quest ended = Current.Game.questManager.QuestsListForReading.FirstOrDefault(q => q.name == currentQuestName);
            if (ended != null && ended.State != QuestState.NotYetAccepted && ended.State != QuestState.Ongoing)
            {
                currentQuestName = null;
                int done = nextIndex;
                nextIndex++;
                nextTick = nextIndex < Startup.Count ? now + RepeatDays * DayTicks : -1;
                Messages.Message("[Isekai Dioses Alados] " + Nombre(done) + " cerrado sin muerte confirmada. Siguiente dios en " + RepeatDays + " días.", MessageTypeDefOf.NeutralEvent);
            }
        }
        if (nextTick < 0 || now < nextTick) return;
        if (nextIndex >= Startup.Count) { nextTick = -1; return; }
        var map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome) ?? Find.CurrentMap;
        if (map == null) return;                  // no map yet, try again next tick
        Offer(nextIndex, map);
        nextTick = -1;                            // wait for the kill before offering the next
    }

    private void Offer(int index, Map map)
    {
        try
        {
            var kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(Startup.KindNames[index]);
            if (kind == null) { Log.Warning("[Isekai Dioses Alados] PawnKindDef missing: " + Startup.KindNames[index]); return; }
            var rank = index < 3 ? QuestRank.S : index < 6 ? QuestRank.SS : QuestRank.SSS;
            float xp = 2000f + index * 4000f;
            float silver = 1500f + index * 3500f;

            int before = Current.Game.questManager.QuestsListForReading.Count;
            IncidentWorker_IsekaiHunt.CreateHuntQuest(kind, rank, xp, silver, map, false);

            Quest q = Current.Game.questManager.QuestsListForReading.Skip(before).LastOrDefault();
            if (q == null) { Log.Warning("[Isekai Dioses Alados] Quest was not created for " + kind.defName); return; }

            q.name = index == Startup.Count - 1 ? "El Dios Supremo" : "Dios alado " + (index + 1) + " - " + Nombre(index);
            q.description = index == Startup.Count - 1
                ? "El Dios Supremo guarda las mejores reliquias de los diez y dos cofres de jade. Envía a tus mejores."
                : "Un dios alado de poder creciente ha sido avistado. Sus reliquias y su cofre te esperan.";

            q.acceptanceExpireTick = index == 0 ? -1 : now() + AcceptDays * DayTicks;
            q.SetNotYetAccepted();
            currentQuestName = q.name;
            Log.Message("[Isekai Dioses Alados] Quest ofrecida: " + q.name);
        }
        catch (Exception e)
        {
            Log.Warning("[Isekai Dioses Alados] No se pudo crear la quest: " + e);
        }
    }

    private static int now() => Find.TickManager.TicksGame;

    public static string Nombre(int i)
    {
        string[] n = { "Ángel Caído", "Serafín", "Querubín", "Arcángel", "Dominio", "Virtud", "Potestad", "Principado", "Trono", "Dios Supremo" };
        return n[Math.Min(i, n.Length - 1)];
    }

    public void NotifyGodKilled(int index)
    {
        if (index < 0 || index >= Startup.Count || killed[index]) return;
        killed[index] = true;
        if (index == nextIndex)
        {
            currentQuestName = null;
            nextIndex++;
            nextTick = nextIndex < Startup.Count ? now() + RepeatDays * DayTicks : -1;
            Messages.Message("[Isekai Dioses Alados] " + Nombre(index) + " ha caído. Sus reliquias yacen donde murió.", MessageTypeDefOf.PositiveEvent);
        }
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref started, "godStarted", false);
        Scribe_Values.Look(ref nextIndex, "godNextIndex", 0);
        Scribe_Values.Look(ref nextTick, "godNextTick", -1);
        Scribe_Values.Look(ref currentQuestName, "godCurrentQuest", null);
        Scribe_Collections.Look(ref killed, "godKilled", LookMode.Value);
        if (killed == null || killed.Count != Startup.Count) killed = Enumerable.Repeat(false, Startup.Count).ToList();
    }
}
