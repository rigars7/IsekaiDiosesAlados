using HarmonyLib;
using Verse;

namespace IsekaiDiosesAlados;

/// <summary>
/// Game.FillComponents() only runs when the Game object is constructed. A mod installed
/// (or updated) while a save is already running never gets its GameComponent added.
/// This patch attaches the chain component on FinalizeInit, so it works mid-save and
/// after loading older saves that were created without it.
/// It runs on every peer, not just the host: the component also holds the kill count that the
/// Ascension difficulty is derived from, and that must exist identically for all players.
/// (Only the host creates quests, see GodChainComponent.GameComponentTick.)
/// </summary>
[HarmonyPatch(typeof(Game), "FinalizeInit")]
public static class ChainInstaller
{
    static void Postfix()
    {
        if (Current.Game == null) return;
        if (Current.Game.GetComponent<GodChainComponent>() != null) return;
        Current.Game.components.Add(new GodChainComponent(Current.Game));
        Log.Message("[Isekai Dioses Alados] Cadena instalada en la partida actual.");
    }
}
