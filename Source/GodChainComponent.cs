using System;
using System.Collections.Generic;
using System.Linq;
using IsekaiLeveling.Quests;
using RimWorld;
using RimworldMultiplayer.Api;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// The quest chain. Offers the first winged god from day one with no expiry, so the player can
/// accept it whenever ready. As soon as a god is killed, the NEXT god's quest is offered on the
/// very next tick (with a fortnight to accept). If an offer ends without the god dying (it expired,
/// the site was lost, the colonists were wiped), the SAME god is offered again after seven days:
/// the chain only moves forward on a kill, because that is what drives the Ascension difficulty.
/// Quests are created through Isekai's own hunt-quest worker, on the host; the resulting site and
/// pawns use vanilla paths that MP syncs. Recording kills (see <see cref="NotifyGodKilled"/>) is plain
/// state that runs on every peer.
/// </summary>
public class GodChainComponent : GameComponent
{
    private const int DayTicks = 60000;
    private const int RepeatDays = 7;
    private const int AcceptDays = 14;
    private const int RetryTicks = 2500;      // ~1 in-game hour, when creating a quest fails

    private static readonly string[] GodNames =
    {
        "Ángel Caído", "Serafín", "Querubín", "Arcángel", "Dominio",
        "Virtud", "Potestad", "Principado", "Trono", "Dios Supremo"
    };

    private bool started;
    private int nextIndex;
    private int nextTick = -1;
    private string currentQuestName;
    private List<bool> killed = Enumerable.Repeat(false, Startup.Count).ToList();

    public GodChainComponent(Game game) : base() { }

    /// <summary>The chain of the running game, or null before it exists.</summary>
    public static GodChainComponent Instance => Current.Game?.GetComponent<GodChainComponent>();

    /// <summary>How many gods have died. Drives the Ascension difficulty.</summary>
    public int KillCount => killed.Count(k => k);

    public static string Nombre(int i) => GodNames[Math.Max(0, Math.Min(i, GodNames.Length - 1))];

    private static int Now => Find.TickManager.TicksGame;

    public override void GameComponentTick()
    {
        if (!Multiplayer.IsHost || Current.Game == null) return;
        int now = Now;

        if (!started)
        {
            started = true;
            nextTick = now;                       // first offer on day one
        }

        SkipKilledGods();
        if (nextIndex >= Startup.Count) { nextTick = -1; return; }

        // A save created with an older build can have "started" but no quest and no timer.
        // Offer again instead of leaving the player without any mission.
        if (nextTick < 0 && string.IsNullOrEmpty(currentQuestName)) nextTick = now;

        // The current offer ended on its own (expired, failed, site lost) without the god dying.
        if (nextTick < 0) CheckOfferEnded(now);

        if (nextTick < 0 || now < nextTick) return;
        Map map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome) ?? Find.CurrentMap;
        if (map == null) return;                  // no map yet, try again next tick

        // On failure, retry in an hour instead of every tick; on success, wait for the kill.
        nextTick = Offer(nextIndex, map, now) ? -1 : now + RetryTicks;
    }

    private void CheckOfferEnded(int now)
    {
        if (string.IsNullOrEmpty(currentQuestName)) return;
        Quest quest = Current.Game.questManager.QuestsListForReading.FirstOrDefault(q => q.name == currentQuestName);
        bool ended = quest == null || (quest.State != QuestState.NotYetAccepted && quest.State != QuestState.Ongoing);
        if (!ended) return;

        currentQuestName = null;
        nextTick = now + RepeatDays * DayTicks;
        Messages.Message("[Isekai Dioses Alados] La misión de " + Nombre(nextIndex) + " terminó sin su muerte. Volverá a ofrecerse en "
            + RepeatDays + " días.", MessageTypeDefOf.NeutralEvent);
    }

    private bool Offer(int index, Map map, int now)
    {
        try
        {
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(Startup.KindNames[index]);
            if (kind == null) { Log.Warning("[Isekai Dioses Alados] PawnKindDef missing: " + Startup.KindNames[index]); return false; }

            QuestRank rank = index < 3 ? QuestRank.S : index < 6 ? QuestRank.SS : QuestRank.SSS;
            float xp = 2000f + index * 4000f;
            float silver = 1500f + index * 3500f;

            int before = Current.Game.questManager.QuestsListForReading.Count;
            IncidentWorker_IsekaiHunt.CreateHuntQuest(kind, rank, xp, silver, map, false);

            Quest q = Current.Game.questManager.QuestsListForReading.Skip(before).LastOrDefault();
            if (q == null) { Log.Warning("[Isekai Dioses Alados] Quest was not created for " + kind.defName); return false; }

            bool last = index == Startup.Count - 1;
            q.name = last ? "El Dios Supremo" : "Dios alado " + (index + 1) + " - " + Nombre(index);
            q.description = last
                ? "El Dios Supremo guarda las mejores reliquias de los diez y dos cofres de jade. Cada dios caído lo ha fortalecido: envía a tus mejores."
                : "Un dios alado de poder creciente ha sido avistado. Sus reliquias y su cofre te esperan."
                  + (KillCount > 0 ? " Ascensión actual: " + KillCount + " (cada dios caído hace más fuertes a los siguientes)." : "");

            q.acceptanceExpireTick = index == 0 ? -1 : now + AcceptDays * DayTicks;
            q.SetNotYetAccepted();
            currentQuestName = q.name;
            Log.Message("[Isekai Dioses Alados] Quest ofrecida: " + q.name);
            return true;
        }
        catch (Exception e)
        {
            Log.Warning("[Isekai Dioses Alados] No se pudo crear la quest: " + e);
            return false;
        }
    }

    /// <summary>Move past any god that is already dead (killed out of order, or by other means).</summary>
    private void SkipKilledGods()
    {
        while (nextIndex < Startup.Count && killed[nextIndex]) nextIndex++;
    }

    /// <summary>
    /// A god died. Runs on every peer: it only updates plain state (the kill list and the next-offer
    /// timer), which is derived from synced ticks, so it stays identical everywhere.
    /// </summary>
    public void NotifyGodKilled(int index)
    {
        if (index < 0 || index >= Startup.Count || killed[index]) return;
        killed[index] = true;

        Messages.Message("[Isekai Dioses Alados] " + Nombre(index) + " ha caído (" + KillCount + "/" + Startup.Count + ")."
            + (KillCount < Startup.Count ? " La siguiente misión ya está disponible. Los dioses restantes se fortalecen."
                                         : " Los diez dioses han muerto."),
            MessageTypeDefOf.PositiveEvent);

        if (index != nextIndex) return;
        currentQuestName = null;
        SkipKilledGods();
        // The next mission is given right away, on the next tick, not seven days later.
        nextTick = nextIndex < Startup.Count ? Now : -1;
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
